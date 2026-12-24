// The game's CRI Atom players on WebAudio. The C side (NotesWebNative.c) hands the calls over; the game's own sound code
// (Fwk.Sound) stays as it is. The sounds are not the game's ACB files but decoded copies the page serves: a table
// (live-audio.json, made by moenotes-assets) says for each cue which files it plays, how loud, and in which categories.
//
// Not reproduced: the reverb sends, pitch commands inside a cue, and time stretching without a change of pitch.
var NotesWebAudio = {
  $NSA: {
    ctx: null,
    table: null,          // the loaded live-audio.json
    cues: {},             // cue name -> entry of table.sounds
    buffers: {},          // file -> AudioBuffer
    volumes: {},          // category -> volume the game set
    buses: {},            // "A+B" -> GainNode of cues in these categories
    ducks: [],            // the table's REACT rules with their state
    players: {},
    playbacks: {},
    nextId: 1,
    resumedAt: 0,
    stallMs: 45000,       // starting Unity can stop the page for seconds at a time
    loading: null,        // {done, total, error, finished}
    unknown: {},
    out: null,
    muted: false,
    held: false,          // suspended on purpose, a touch does not wake it
    wasHidden: false,

    context: function () {
      if (!NSA.ctx) {
        var Context = window.AudioContext || window.webkitAudioContext;
        NSA.ctx = new Context({ latencyHint: 'interactive' });
        // Browsers keep a page silent until it is touched.
        var wake = function () { NSA.wake(); };
        ['pointerdown', 'pointerup', 'touchend', 'keydown'].forEach(function (e) { window.addEventListener(e, wake, true); });
        // The song waits for its sound: the page around has to say that a touch is missing.
        var tell = function () { if (window.NotesSLHost) window.NotesSLHost.post({ type: 'notes-sl:audio', v: 1, running: NSA.ctx.state === 'running' }); };
        NSA.ctx.onstatechange = tell;
        tell();
        // A hidden page gets no frames but its sounds would go on: they wait, and with them the music's clock.
        document.addEventListener('visibilitychange', function () {
          if (document.hidden) { NSA.wasHidden = NSA.held = true; NSA.ctx.suspend(); }
        });
        NSA.out = NSA.ctx.createGain();
        NSA.out.gain.value = NSA.muted ? 0 : 1;
        NSA.out.connect(NSA.ctx.destination);
      }
      return NSA.ctx;
    },

    wake: function () {
      var ctx = NSA.context();
      if (ctx.state === 'running' || NSA.held) return Promise.resolve();
      return ctx.resume().then(function () { NSA.resumedAt = performance.now(); }, function () { });
    },

    // The position of the audio clock that is heard now. Smoother than currentTime, which moves in steps, and without the
    // output's delay. A timestamp from before a resume is not carried forward.
    heard: function () {
      var ctx = NSA.ctx;
      if (ctx.getOutputTimestamp) {
        var ts = ctx.getOutputTimestamp();
        if (ts.performanceTime > 0) {
          var ahead = ctx.state === 'running' && ts.performanceTime >= NSA.resumedAt ? Math.max(0, performance.now() - ts.performanceTime) / 1000 : 0;
          return Math.min(ts.contextTime + ahead, ctx.currentTime);
        }
      }
      return ctx.currentTime - (ctx.outputLatency || ctx.baseLatency || 0);
    },

    volumeOf: function (category) {
      var v = NSA.volumes[category];
      if (v === undefined) v = NSA.table && NSA.table.categories[category];
      if (v === undefined) v = 1;
      for (var i = 0; i < NSA.ducks.length; i++) if (NSA.ducks[i].dest === category) v *= NSA.ducks[i].now;
      return v;
    },

    gainOf: function (categories) {
      return categories.reduce(function (g, c) { return g * NSA.volumeOf(c); }, 1);
    },

    bus: function (categories) {
      var key = categories.join('+'), bus = NSA.buses[key];
      if (!bus) {
        bus = NSA.buses[key] = NSA.context().createGain();
        bus.categories = categories;
        bus.gain.value = NSA.gainOf(categories);
        bus.connect(NSA.out);
      }
      return bus;
    },

    setBuses: function (category, ramp) {
      var now = NSA.ctx.currentTime;
      for (var key in NSA.buses) {
        var bus = NSA.buses[key];
        if (bus.categories.indexOf(category) < 0) continue;
        bus.gain.cancelScheduledValues(now);
        bus.gain.setValueAtTime(bus.gain.value, now);
        if (ramp > 0) bus.gain.linearRampToValueAtTime(NSA.gainOf(bus.categories), now + ramp);
        else bus.gain.setValueAtTime(NSA.gainOf(bus.categories), now);
      }
    },

    // REACT: while a cue of one category plays, another is turned down.
    react: function () {
      NSA.ducks.forEach(function (d) {
        var active = false;
        for (var id in NSA.playbacks) {
          var p = NSA.playbacks[id];
          if (!p.over && !p.paused && p.cue.categories.indexOf(d.src) >= 0) { active = true; break; }
        }
        if (active === d.active) return;
        d.active = active;
        clearTimeout(d.timer);
        if (active) { d.now = d.level; NSA.setBuses(d.dest, d.decrementMs / 1000); }
        else d.timer = setTimeout(function () { d.now = 1; NSA.setBuses(d.dest, d.incrementMs / 1000); }, d.holdMs);
      });
    },

    // ---------------------------------------------------------------- loading

    decode: function (layer, bytes) {
      var ctx = NSA.context();
      return new Promise(function (ok, no) { ctx.decodeAudioData(bytes, ok, no); }).then(function (buffer) {
        // AAC: some decoders leave the encoder's lead-in at the start, which would make the music late.
        var rate = buffer.sampleRate / layer.sampleRate, lead = layer.encoderDelay || 0;
        if (lead > 0 && buffer.length >= Math.floor((layer.samples + lead) * rate)) {
          var skip = Math.round(lead * rate), keep = Math.min(Math.round(layer.samples * rate), buffer.length - skip);
          var cut = ctx.createBuffer(buffer.numberOfChannels, keep, buffer.sampleRate);
          for (var c = 0; c < buffer.numberOfChannels; c++) cut.copyToChannel(buffer.getChannelData(c).subarray(skip, skip + keep), c);
          buffer = cut;
        }
        return buffer;
      });
    },

    // A file's bytes. A connection that brings nothing for a while is dropped and tried again, twice at most.
    fetchBytes: function (url, path, retries) {
      var abort = new AbortController(), timer = 0, stalled = false;
      var alive = function () {
        clearTimeout(timer);
        timer = setTimeout(function () { stalled = true; abort.abort(); }, NSA.stallMs);
      };
      alive();
      return fetch(url, { signal: abort.signal }).then(function (r) {
        if (!r.ok) {
          var refused = new Error('HTTP ' + r.status + ' ' + path);
          refused.final = r.status < 500 && r.status !== 408 && r.status !== 429;
          throw refused;
        }
        var reader = r.body.getReader(), parts = [], size = 0;
        var next = function () {
          return reader.read().then(function (part) {
            alive();
            if (!part.done) { parts.push(part.value); size += part.value.length; return next(); }
            var bytes = new Uint8Array(size), at = 0;
            parts.forEach(function (p) { bytes.set(p, at); at += p.length; });
            return bytes;
          });
        };
        return next();
      }).then(function (bytes) { clearTimeout(timer); return bytes; }, function (e) {
        clearTimeout(timer);
        if (retries > 0 && !e.final) return NSA.fetchBytes(url, path, retries - 1);
        throw stalled ? new Error('timeout ' + path) : e;
      });
    },

    // files: {path of the table: address}. What the last song had and this one does not is dropped.
    load: function (files) {
      var state = NSA.loading = { done: 0, total: 1, error: null, finished: false };
      var get = function (path) {
        var url = files[path];
        if (!url) return Promise.reject(new Error('no address for ' + path));
        return NSA.fetchBytes(url, path, 2);
      };
      get('audio/live-audio.json').then(function (bytes) {
        var table = JSON.parse(new TextDecoder().decode(bytes));
        var layers = {}, cues = {};
        Object.keys(table.sounds).forEach(function (id) {
          var s = table.sounds[id];
          cues[s.cue] = s;
          s.layers.forEach(function (l) { layers[l.file] = l; });
        });
        var names = Object.keys(layers), buffers = {};
        state.total = names.length;
        return Promise.all(names.map(function (name) {
          if (NSA.buffers[name]) { buffers[name] = NSA.buffers[name]; state.done++; return null; }
          return get(name).then(function (bytes) { return NSA.decode(layers[name], bytes.buffer); })
            .then(function (buffer) { buffers[name] = buffer; state.done++; });
        })).then(function () {
          if (NSA.loading !== state) return;
          NSA.table = table;
          NSA.cues = cues;
          NSA.buffers = buffers;
          NSA.unknown = {};
          NSA.ducks.forEach(function (d) { clearTimeout(d.timer); });
          NSA.ducks = (table.react || []).map(function (r) {
            return { src: r.src, dest: r.dest, level: r.level, decrementMs: r.decrementMs, incrementMs: r.incrementMs, holdMs: r.holdMs, now: 1, active: false, timer: 0 };
          });
          for (var key in NSA.buses) NSA.buses[key].gain.setValueAtTime(NSA.gainOf(NSA.buses[key].categories), NSA.ctx.currentTime);
          state.finished = true;
        });
      }).catch(function (e) { state.error = String(e && e.message || e); });
    },

    // ---------------------------------------------------------------- playing

    rateOf: function (player) { return Math.pow(2, player.pitch / 1200) / player.stretch; },

    // Starts the sources of a playback at p.offset (seconds into the sound).
    begin: function (p) {
      var ctx = NSA.ctx, left = p.cue.layers.length;
      p.sources = [];
      p.at = ctx.currentTime;
      p.cue.layers.forEach(function (l) {
        var source = ctx.createBufferSource(), gain = ctx.createGain();
        source.buffer = NSA.buffers[l.file];
        source.playbackRate.value = p.rate;
        if (p.loop || (l.loopFlag === 2 && l.loopStart != null)) {
          source.loop = true;
          if (l.loopStart != null) { source.loopStart = l.loopStart / l.sampleRate; source.loopEnd = l.loopEnd / l.sampleRate; }
        }
        gain.gain.value = p.cue.volume * l.volume;
        source.connect(gain);
        gain.connect(p.gain);
        source.onended = function () { gain.disconnect(); if (--left === 0) NSA.finish(p, true); };
        source.start(p.at, p.offset);
        p.sources.push(source);
      });
    },

    silence: function (p) {
      p.sources.forEach(function (s) { s.onended = null; try { s.stop(); } catch (e) { } s.disconnect(); });
      p.sources = [];
    },

    finish: function (p, ended) {
      if (p.over) return;
      p.last = NSA.position(p);
      p.over = true;
      p.ended = ended;
      NSA.silence(p);
      p.gain.disconnect();
      delete NSA.playbacks[p.id];
      NSA.react();
    },

    position: function (p) {
      if (p.over) return p.last;
      if (p.paused) return p.offset;
      return p.offset + (NSA.heard() - p.at) * p.rate;
    },

    each: function (player, action) {
      player.playbacks = player.playbacks.filter(function (p) { return !p.over; });
      player.playbacks.slice().forEach(action);
    }
  },

  NSA_Init: function () { NSA.context(); },

  NSA_Create: function () {
    var id = NSA.nextId++;
    NSA.players[id] = { cue: null, name: null, volume: 1, pitch: 0, stretch: 1, start: 0, loop: false, paused: false, playbacks: [], last: null };
    return id;
  },

  NSA_Destroy: function (id) {
    var player = NSA.players[id];
    if (!player) return;
    NSA.each(player, function (p) { NSA.finish(p, false); });
    delete NSA.players[id];
  },

  NSA_SetCue: function (id, name) { if (NSA.players[id]) NSA.players[id].name = UTF8ToString(name); },

  NSA_Start: function (id) {
    var player = NSA.players[id], playback = NSA.nextId++;
    if (!player) return playback;
    var cue = NSA.cues[player.name];
    if (!cue) {
      // A sound the page has no file for: silent, and over at once.
      if (player.name && !NSA.unknown[player.name]) { NSA.unknown[player.name] = 1; console.log('[NotesWebAudio] no sound: ' + player.name); }
      player.last = null;
      return playback;
    }
    NSA.wake();
    var p = { id: playback, cue: cue, rate: NSA.rateOf(player), loop: player.loop, offset: player.start / 1000, paused: player.paused, over: false, ended: false, last: 0, at: 0, sources: [], gain: NSA.ctx.createGain() };
    p.gain.gain.value = player.volume;
    p.gain.connect(NSA.bus(cue.categories));
    NSA.playbacks[playback] = p;
    player.playbacks.push(p);
    player.last = p;
    if (!p.paused) NSA.begin(p);
    NSA.react();
    return playback;
  },

  NSA_Stop: function (id) {
    var player = NSA.players[id];
    if (!player) return;
    NSA.each(player, function (p) { NSA.finish(p, false); });
    player.last = null;
    player.paused = false;
  },

  NSA_Pause: function (id, on) {
    var player = NSA.players[id];
    if (!player || player.paused === !!on) return;
    player.paused = !!on;
    NSA.each(player, function (p) {
      if (on) { p.offset = Math.max(0, NSA.position(p)); p.paused = true; NSA.silence(p); }
      else { p.paused = false; NSA.begin(p); }
    });
    NSA.react();
  },

  NSA_IsPaused: function (id) { return NSA.players[id] && NSA.players[id].paused ? 1 : 0; },

  // CriAtomExPlayer.Status: 0 stopped, 2 playing, 3 played to the end
  NSA_Status: function (id) {
    var player = NSA.players[id], p = player && player.last;
    if (!p) return 0;
    return !p.over ? 2 : p.ended ? 3 : 0;
  },

  NSA_SetVolume: function (id, volume) {
    var player = NSA.players[id];
    if (!player) return;
    player.volume = volume;
    NSA.each(player, function (p) { p.gain.gain.setValueAtTime(volume, NSA.ctx.currentTime); });
  },

  NSA_SetPitch: function (id, cents) { if (NSA.players[id]) NSA.players[id].pitch = cents; },
  NSA_SetStretch: function (id, ratio) { if (NSA.players[id] && ratio > 0) NSA.players[id].stretch = ratio; },
  NSA_SetStartTime: function (id, ms) { if (NSA.players[id]) NSA.players[id].start = Math.max(0, ms); },
  NSA_SetLoop: function (id, on) { if (NSA.players[id]) NSA.players[id].loop = !!on; },

  NSA_StopPlayback: function (id) { if (NSA.playbacks[id]) NSA.finish(NSA.playbacks[id], false); },

  // CriAtomExPlayback.Status: 2 playing, 3 removed
  NSA_PlaybackStatus: function (id) { return NSA.playbacks[id] ? 2 : 3; },

  // Milliseconds; negative until the first sample is heard, as with CRI's audio-synced timer.
  NSA_Time: function (id) { return NSA.playbacks[id] ? Math.floor(NSA.position(NSA.playbacks[id]) * 1000) : -1; },

  NSA_SetCategory: function (name, volume) {
    var category = UTF8ToString(name);
    if (NSA.volumes[category] === volume) return;
    NSA.volumes[category] = volume;
    if (NSA.ctx) NSA.setBuses(category, 0);
  },

  // Milliseconds; -1 for a sound the page does not have.
  NSA_CueLength: function (name) {
    var cue = NSA.cues[UTF8ToString(name)];
    return cue && cue.layers.length ? Math.floor(cue.layers[0].samples * 1000 / cue.layers[0].sampleRate) : -1;
  },

  // ------------------------------------------------------------------ called from C# (NSWebAudio)

  NSA_Load: function (files) { NSA.load(JSON.parse(UTF8ToString(files))); },

  // 0..1 while loading, 2 when everything is there, -1 when it failed (NSA_LoadError says why).
  NSA_LoadProgress: function () {
    var s = NSA.loading;
    if (!s) return 2;
    return s.error ? -1 : s.finished ? 2 : Math.min(0.999, s.done / Math.max(1, s.total));
  },

  NSA_LoadError: function () {
    var text = (NSA.loading && NSA.loading.error) || '', size = lengthBytesUTF8(text) + 1, ptr = _malloc(size);
    stringToUTF8(text, ptr, size);
    return ptr;
  },

  // The whole output held (the page is hidden, the host paused): every sound and the music's clock stop together.
  NSA_Hold: function (on) {
    NSA.held = !!on;
    if (!NSA.ctx) return;
    if (on) NSA.ctx.suspend(); else NSA.wake();
  },

  NSA_Mute: function (on) {
    NSA.muted = !!on;
    if (NSA.out) NSA.out.gain.setValueAtTime(on ? 0 : 1, NSA.ctx.currentTime);
  },

  NSA_TakeHidden: function () {
    if (!NSA.wasHidden || document.hidden) return 0;
    NSA.wasHidden = false;
    return 1;
  },

  // Milliseconds from a sound's start to when it is heard, as the browser reports it.
  NSA_Latency: function () { return NSA.ctx ? ((NSA.ctx.baseLatency || 0) + (NSA.ctx.outputLatency || 0)) * 1000 : 0; }
};

autoAddDeps(NotesWebAudio, '$NSA');
mergeInto(LibraryManager.library, NotesWebAudio);
