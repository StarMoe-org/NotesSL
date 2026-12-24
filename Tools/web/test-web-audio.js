// Checks NotesWebAudio.jslib against a stand-in for WebAudio: node Tools/web/test-web-audio.js
const vm = require('vm'), fs = require('fs'), path = require('path'), assert = require('assert');
const file = path.join(__dirname, '../../Assets/NotesSL/Web/Plugins/NotesWebAudio.jslib');
let now = 0;                                   // seconds of the audio clock
const LATENCY = 0.05, sources = [], listeners = {};
const param = (v) => ({ value: v, setValueAtTime(x) { this.value = x; }, linearRampToValueAtTime(x) { this.value = x; }, cancelScheduledValues() { } });
class Context {
  constructor() { this.state = 'running'; this.destination = {}; this.baseLatency = 0.01; this.outputLatency = 0.04; }
  get currentTime() { return now; }
  getOutputTimestamp() { return { contextTime: now - LATENCY, performanceTime: now * 1000 + 1 }; }
  createGain() { return { gain: param(1), to: null, connect(n) { this.to = n; }, disconnect() { this.to = null; } }; }
  createBufferSource() {
    const s = { playbackRate: param(1), loop: false, connect(n) { this.to = n; }, disconnect() { }, start(at, offset) { this.startedAt = at; this.offset = offset; }, stop() { this.stopped = true; } };
    sources.push(s); return s;
  }
  createBuffer(channels, length, rate) { return { numberOfChannels: channels, length, sampleRate: rate, copyToChannel() { } }; }
  decodeAudioData(bytes, ok) { const n = Number(Buffer.from(bytes).toString()); ok({ numberOfChannels: 2, length: n, sampleRate: 48000, getChannelData: () => new Float32Array(n) }); }
  suspend() { this.state = 'suspended'; return Promise.resolve(); }
  resume() { this.state = 'running'; return Promise.resolve(); }
}
const layer = (file, samples, more) => Object.assign({ file, samples, sampleRate: 48000, loopFlag: 1, loopStart: null, loopEnd: null, volume: 1 }, more);
const table = {
  categories: { LiveBgm: 1, LiveBgmConfig: 1, LiveSe: 1, LiveSeConfig: 1, LiveNotesSe: 0.5, LiveNotesSeConfig: 1 },
  react: [{ src: 'LiveSe', dest: 'LiveBgm', level: 0.75, decrementMs: 0, incrementMs: 100, holdMs: 0 }],
  sounds: {
    1: { cue: 'song', categories: ['LiveBgm', 'LiveBgmConfig'], volume: 1, layers: [layer('audio/song.m4a', 480000, { encoderDelay: 2112 })] },
    2: { cue: 'tap', categories: ['LiveNotesSe', 'LiveNotesSeConfig'], volume: 0.8, layers: [layer('audio/tap.flac', 4800, { volume: 0.5 })] },
    3: { cue: 'cheer', categories: ['LiveSe', 'LiveSeConfig'], volume: 1, layers: [layer('audio/cheer.flac', 9600, { loopFlag: 2, loopStart: 960, loopEnd: 9600 })] }
  }
};
const sizes = { 'u/song': 482112, 'u/tap': 4800, 'u/cheer': 9600 };
const lib = {}, asked = {}, faults = {};         // faults: address -> what its next requests do
// Answers in two pieces; a table is its JSON, a sound just its length in samples.
const answer = (url, signal) => {
  const n = asked[url] = (asked[url] || 0) + 1, fault = (faults[url] || [])[n - 1];
  if (fault === 'refuse') return Promise.reject(new Error('network'));
  if (typeof fault === 'number') return Promise.resolve({ ok: false, status: fault });
  const bytes = new Uint8Array(Buffer.from(url === 'u/table' ? JSON.stringify(table) : String(sizes[url])));
  const pieces = [bytes.slice(0, 1), bytes.slice(1)];
  const read = () => {
    if (fault === 'stall' && pieces.length === 1) return new Promise((_, no) => signal.addEventListener('abort', () => no(new Error('aborted'))));
    const value = pieces.shift(); return Promise.resolve(value ? { done: false, value } : { done: true });
  };
  return Promise.resolve({ ok: true, status: 200, body: { getReader: () => ({ read }) } });
};
const sandbox = {
  LibraryManager: { library: lib }, mergeInto: Object.assign, autoAddDeps() { }, console: { log() { } }, setTimeout, clearTimeout, Promise, Math, JSON, Object, Error, String, Uint8Array, TextDecoder, AbortController,
  UTF8ToString: (s) => s, performance: { now: () => now * 1000 }, document: { hidden: false, addEventListener(e, f) { listeners[e] = f; } },
  fetch: (url, options) => answer(url, options.signal)
};
sandbox.window = { AudioContext: Context, addEventListener() { } };
vm.createContext(sandbox);
vm.runInContext(fs.readFileSync(file, 'utf8'), sandbox);
const N = sandbox.NSA = lib.$NSA, call = (name, ...a) => lib['NSA_' + name].apply(null, a);
const settle = async () => { for (let i = 0; i < 20; i++) await new Promise((r) => setImmediate(r)); };
const files = { 'audio/live-audio.json': 'u/table', 'audio/song.m4a': 'u/song', 'audio/tap.flac': 'u/tap', 'audio/cheer.flac': 'u/cheer' };
const near = (a, b, what) => assert(Math.abs(a - b) <= 2, `${what}: ${a}, expected ${b}`);

(async () => {
  call('Init');
  now = 1;
  call('Load', JSON.stringify(files)); await settle();
  assert.strictEqual(call('LoadProgress'), 2, 'loaded');
  assert.strictEqual(N.buffers['audio/song.m4a'].length, 480000, 'the encoder lead-in is cut off');
  assert.strictEqual(call('CueLength', 'song'), 10000);
  assert.strictEqual(call('CueLength', 'none'), -1);

  const music = call('Create');
  call('SetCue', music, 'song'); call('SetVolume', music, 1);
  assert.strictEqual(call('Status', music), 0, 'stopped before the start');
  const play = call('Start', music);
  assert.strictEqual(call('Status', music), 2);
  near(call('Time', play), -50, 'before the first sample is heard');
  now += 2; near(call('Time', play), 1950, 'follows what is heard');

  call('Pause', music, 1);
  assert.strictEqual(call('IsPaused', music), 1); assert(sources[0].stopped);
  now += 5; near(call('Time', play), 1950, 'stands still while paused');
  assert.strictEqual(call('Status', music), 2, 'a paused player still plays');
  call('Pause', music, 0);
  near(sources[1].offset * 1000, 1950, 'goes on where it stopped');
  now += 1; near(call('Time', play), 2900, 'after going on');

  const tap = call('Create');
  call('SetCue', tap, 'tap'); call('SetVolume', tap, 0.5);
  const hit = call('Start', tap), p = N.playbacks[hit];
  assert.strictEqual(p.gain.gain.value, 0.5); assert.strictEqual(p.sources[0].to.gain.value, 0.4); assert.strictEqual(N.buses['LiveNotesSe+LiveNotesSeConfig'].gain.value, 0.5);
  call('SetCategory', 'LiveNotesSeConfig', 0.4);
  assert.strictEqual(N.buses['LiveNotesSe+LiveNotesSeConfig'].gain.value, 0.2, 'the volume in the settings counts at once');
  p.sources[0].onended();
  assert.strictEqual(call('Status', tap), 3, 'played to its end'); assert.strictEqual(call('PlaybackStatus', hit), 3);
  call('SetLoop', tap, 1);
  const held = call('Start', tap); assert.strictEqual(N.playbacks[held].sources[0].loop, true, 'the held note goes round');
  call('StopPlayback', held); assert.strictEqual(call('Status', tap), 0, 'stopped, not ended');

  const cheer = call('Create');
  call('SetCue', cheer, 'cheer'); const c = call('Start', cheer);
  assert.strictEqual(N.playbacks[c].sources[0].loopStart, 0.02);
  assert.strictEqual(N.buses['LiveBgm+LiveBgmConfig'].gain.value, 0.75, 'the music steps back for the crowd');
  call('Stop', cheer); await new Promise((r) => setTimeout(r, 5));
  assert.strictEqual(N.buses['LiveBgm+LiveBgmConfig'].gain.value, 1, 'and comes back');

  call('SetCue', cheer, 'not there'); const none = call('Start', cheer);
  assert.strictEqual(call('PlaybackStatus', none), 3); assert.strictEqual(call('Status', cheer), 0); assert.strictEqual(call('Time', none), -1);

  sandbox.document.hidden = true; listeners.visibilitychange();
  assert.strictEqual(N.ctx.state, 'suspended'); assert.strictEqual(call('TakeHidden'), 0, 'not while it is hidden');
  await N.wake(); assert.strictEqual(N.ctx.state, 'suspended', 'a touch does not wake a held page');
  sandbox.document.hidden = false;
  assert.strictEqual(call('TakeHidden'), 1); assert.strictEqual(call('TakeHidden'), 0, 'told once');
  call('Hold', 0); await settle(); assert.strictEqual(N.ctx.state, 'running');

  call('Stop', music); assert.strictEqual(call('Status', music), 0);
  const reload = async (fault, wait) => {
    for (const url in asked) delete asked[url];
    N.buffers = {}; faults['u/song'] = fault; N.stallMs = 20;
    call('Load', JSON.stringify(files)); await settle(); await new Promise((r) => setTimeout(r, wait || 0)); await settle();
    return call('LoadProgress');
  };
  assert.strictEqual(await reload(['stall'], 60), 2, 'a connection that stops is tried again'); assert.strictEqual(asked['u/song'], 2);
  assert.strictEqual(await reload(['refuse', 503]), 2, 'so is one that breaks or a busy server'); assert.strictEqual(asked['u/song'], 3);
  assert.strictEqual(await reload(['stall', 'stall', 'stall'], 150), -1, 'but not for ever'); assert.strictEqual(N.loading.error, 'timeout audio/song.m4a');
  assert.strictEqual(await reload([404]), -1, 'a missing file is not asked for again'); assert.strictEqual(asked['u/song'], 1);
  faults['u/bad'] = [404, 404, 404, 404]; faults['u/song'] = [];
  call('Load', JSON.stringify(Object.assign({}, files, { 'audio/song.m4a': 'u/bad' }))); N.buffers = {}; await settle();
  const before = call('LoadProgress');
  call('Load', JSON.stringify(Object.assign({}, files, { 'audio/song.m4a': 'u/bad' }))); await settle();
  assert.strictEqual(call('LoadProgress'), -1, 'a missing file is said (before: ' + before + ')');
  for (const id of [music, tap, cheer]) call('Destroy', id);
  assert.strictEqual(Object.keys(N.playbacks).length, 0);
  console.log('ok');
})().catch((e) => { console.error(e.message || e); process.exit(1); });
