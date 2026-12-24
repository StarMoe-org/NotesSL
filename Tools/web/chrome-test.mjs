// Plays a song of the browser build in Chrome and measures it. Node 22, nothing to install.
//   node chrome-test.mjs <build folder> <result folder> [name=value ...]
//     music=100001 difficulty=expert auto=1    what to play
//     page=phone.html  through the phone's page, as a phone's screen (844 x 390, touch); its reports go to reports.jsonl
//     host=<address>  asks a server that is running already, there, instead of starting one (as a phone does)
//     seconds=75      longest run;  play=30    seconds of play to watch, then leave (0 = to the end)
//     tap=1           with auto=0: touches the lanes and times each touch to its sound
//     net=1           lists every download with its size, in net.json (a first visit needs a new profile: a result folder in a new folder)
//     shots=0         no pictures while a song plays: each one stops the page for up to half a second, and the game drops notes then
//     gl=1            counts the WebGL calls of each frame, and the time in those that wait for the GPU (slows the page a little)
//     cache=<folder>  serve.py's cache;  port=8893;  chrome=<path>
//     gpu="<flags>"   Chrome's graphics flags. Started over ssh on Windows, Chrome cannot show Direct3D frames and reads every
//                     one back to compose it in software: a third fewer frames and twice the touch delay. With Vulkan it does
//                     not; "compositing" in the result says which it was (enabled is right).
// Starts serve.py and a headless Chrome with its own profile and stops only these two. Writes result.json, console.log and
// PNGs. The page's frames, sounds and memory are counted by a few hooks put in before its own scripts.
import { execFile, spawn } from "node:child_process";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const [build, out, ...rest] = process.argv.slice(2);
const opt = { page: "", host: "127.0.0.1", music: "100001", difficulty: "expert", auto: "1", seconds: "75", play: "30", tap: "0", net: "0", shots: "1", gl: "0", port: "8893", cache: "",
  gpu: process.platform === "win32" ? "--use-angle=vulkan --enable-features=Vulkan,DefaultANGLEVulkan,VulkanFromANGLE" : "",
  chrome: process.platform === "win32" ? "C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe" : "google-chrome", python: process.platform === "win32" ? "python" : "python3",
  ...Object.fromEntries(rest.map((a) => [a.slice(0, a.indexOf("=")), a.slice(a.indexOf("=") + 1)])) };
const here = path.dirname(fileURLToPath(import.meta.url)), t0 = Date.now(), at = () => +((Date.now() - t0) / 1000).toFixed(1);
const sleep = (ms) => new Promise((r) => setTimeout(r, ms));
fs.mkdirSync(out, { recursive: true });
const log = fs.createWriteStream(path.join(out, "console.log")), problems = [], result = { options: opt, timeline: [], samples: [], shots: [] };
const note = (kind, text) => { log.write(`${String(at()).padStart(6)} [${kind}] ${text}\n`); if (/error|exception|crash|warning/.test(kind)) problems.push(`${at()} [${kind}] ${text.slice(0, 700)}`); };

function glHooks() {
  // frames, draws, all calls, and per waiting call [times, ms]
  const g = window.__gl = { calls: 0, draws: 0, waits: {}, uploads: 0 }, proto = WebGL2RenderingContext.prototype;
  const waits = /^(getError|readPixels|finish|getParameter|checkFramebufferStatus|clientWaitSync|getSyncParameter|getQueryParameter|getBufferSubData|getProgramParameter|getShaderParameter|getUniformLocation|getActiveUniform|getProgramInfoLog|getShaderInfoLog|linkProgram|compileShader|texImage2D|texSubImage2D|compressedTexSubImage2D)$/;
  for (const name of Object.getOwnPropertyNames(proto)) {
    const d = Object.getOwnPropertyDescriptor(proto, name);
    if (typeof d.value !== "function" || name === "constructor") continue;
    const real = d.value, draw = /^draw(Arrays|Elements|RangeElements)/.test(name), upload = /^(bufferData|bufferSubData)$/.test(name);
    proto[name] = waits.test(name) ? function (...a) { g.calls++; const t = performance.now(), v = real.apply(this, a), w = g.waits[name] ||= [0, 0]; w[0]++; w[1] += performance.now() - t; return v; }
      : draw ? function (...a) { g.calls++; g.draws++; return real.apply(this, a); }
      : upload ? function (...a) { g.calls++; g.uploads++; return real.apply(this, a); }
      : function (...a) { g.calls++; return real.apply(this, a); };
  }
}

function hooks() {
  const m = window.__m = { frames: [], sounds: [], downs: [], contexts: [], memories: [] };
  const raf = window.requestAnimationFrame.bind(window);
  let last = 0;
  // One entry per displayed frame, however many callbacks ask for it; "work" is the time the page's own callbacks took.
  window.requestAnimationFrame = (f) => raf((t) => {
    const a = performance.now(); f(t); const b = performance.now();
    if (t !== last) { m.frames.push([t, b - a]); last = t; if (m.frames.length > 60000) m.frames.splice(0, 30000); } else m.frames[m.frames.length - 1][1] += b - a;
  });
  const Audio = window.AudioContext;
  window.AudioContext = class extends Audio { constructor(o) { super(o); m.contexts.push(this); } };
  const start = AudioBufferSourceNode.prototype.start;
  AudioBufferSourceNode.prototype.start = function (...a) { m.sounds.push([performance.now(), this.buffer ? +this.buffer.duration.toFixed(3) : 0]); return start.apply(this, a); };
  addEventListener("pointerdown", (e) => m.downs.push([performance.now(), e.timeStamp]), true);
  for (const name of ["instantiate", "instantiateStreaming"]) {
    const real = WebAssembly[name];
    WebAssembly[name] = async (...a) => { const r = await real.apply(WebAssembly, a); for (const x of Object.values((r.instance || r).exports || {})) if (x instanceof WebAssembly.Memory) m.memories.push(x); return r; };
  }
}

// Private memory of this run's Chrome, in MB: [the page's process, all of them]. Windows only.
const processes = () => new Promise((ok) => {
  if (process.platform !== "win32") return ok(null);
  const command = `Get-CimInstance Win32_Process -Filter "Name='chrome.exe'" | Where-Object { $_.CommandLine -like '*${path.resolve(out, "..", "profile")}*' } | ForEach-Object { "$([int]((Get-Process -Id $_.ProcessId).PrivateMemorySize64/1MB)) $($_.CommandLine -match 'type=renderer')" }`;
  execFile("pwsh", ["-NoProfile", "-Command", command], { timeout: 20000 }, (e, text) => {
    const list = String(text || "").trim().split(/\r?\n/).filter(Boolean).map((l) => l.split(" "));
    ok(e || !list.length ? null : [Math.max(0, ...list.filter((l) => l[1] === "True").map((l) => +l[0])), list.reduce((a, l) => a + +l[0], 0)]);
  });
});

const children = [];
const stop = () => children.splice(0).forEach((c) => { try { c.kill(); } catch { } });
let phase = "", failure = null;
try {
  const own = opt.host === "127.0.0.1", server = !own ? null : spawn(opt.python, ["-u", path.join(here, "serve.py"), build, "--port", opt.port, ...(opt.cache ? ["--cache", opt.cache] : []), "--reports", path.join(out, "reports.jsonl")], { stdio: ["ignore", "pipe", "pipe"] });
  if (own) children.push(server);
  if (own) server.stderr.on("data", (d) => note("server", String(d).trim()));
  if (own) await new Promise((ok, no) => { server.stdout.once("data", (d) => { note("server", String(d).trim()); ok(); }); server.once("exit", () => no(new Error("serve.py ended"))); setTimeout(() => no(new Error("serve.py does not answer")), 40000).unref(); });

  const browser = spawn(opt.chrome, ["--headless=new", "--remote-debugging-port=0", `--user-data-dir=${path.resolve(out, "..", "profile")}`, "--window-size=1280,870", "--force-device-scale-factor=1",
    "--no-first-run", "--no-default-browser-check", "--disable-sync", "--hide-scrollbars", "--autoplay-policy=no-user-gesture-required", "--mute-audio", "--ignore-gpu-blocklist", "--enable-precise-memory-info",
    "--force_high_performance_gpu", "--disable-background-timer-throttling", "--disable-renderer-backgrounding", ...opt.gpu.split(/\s+/).filter(Boolean), "about:blank"], { stdio: ["ignore", "ignore", "pipe"] });
  children.push(browser);
  const address = await new Promise((ok, no) => {
    let text = ""; const timer = setTimeout(() => no(new Error("Chrome did not start: " + text.slice(-400))), 20000);
    browser.stderr.on("data", (d) => { text += d; const m = text.match(/DevTools listening on (ws:\S+)/); if (m) { clearTimeout(timer); ok(m[1]); } });
  });
  const socket = new WebSocket(address); await new Promise((ok, no) => { socket.onopen = ok; socket.onerror = no; });
  let id = 0, session; const requests = new Map(), asked = new Map();
  const send = (method, params = {}, limit = 20000, whole = false) => new Promise((ok, no) => {
    const n = ++id, timer = setTimeout(() => { asked.delete(n); no(new Error(method + " timed out")); }, limit);
    asked.set(n, [ok, no, timer]); socket.send(JSON.stringify({ id: n, method, params, sessionId: whole ? undefined : session }));
  });
  socket.onmessage = (e) => {
    const m = JSON.parse(e.data), p = m.params;
    if (m.id) { const [ok, no, timer] = asked.get(m.id) || []; asked.delete(m.id); clearTimeout(timer); if (ok) m.error ? no(new Error(m.error.message)) : ok(m.result); }
    else if (m.method === "Network.requestWillBeSent") requests.set(p.requestId, { url: p.request.url, at: at() });
    else if (m.method === "Network.responseReceived" && requests.has(p.requestId)) Object.assign(requests.get(p.requestId), { status: p.response.status, cached: p.response.fromDiskCache || undefined });
    else if (m.method === "Network.loadingFinished" && requests.has(p.requestId)) requests.get(p.requestId).bytes = p.encodedDataLength;
    else if (m.method === "Runtime.consoleAPICalled") note(p.type, p.args.map((a) => a.value ?? a.description ?? "").join(" "));
    else if (m.method === "Runtime.exceptionThrown") note("exception", p.exceptionDetails.exception?.description || p.exceptionDetails.text);
    else if (m.method === "Log.entryAdded") note("log-" + p.entry.level, `${p.entry.text} ${p.entry.url || ""}`);
    else if (m.method === "Inspector.targetCrashed") { note("crash", "the page crashed"); failure = "the page crashed"; }
  };
  const { targetInfos } = await send("Target.getTargets");
  session = (await send("Target.attachToTarget", { targetId: targetInfos.find((t) => t.type === "page").targetId, flatten: true })).sessionId;
  for (const domain of ["Runtime", "Page", "Log", "Inspector", ...(opt.net === "1" ? ["Network"] : [])]) await send(domain + ".enable");
  // Room for the host page's bar and log: the game itself gets 1280 x 720.
  await send("Emulation.setDeviceMetricsOverride", opt.page === "phone.html" ? { width: 844, height: 390, deviceScaleFactor: 2, mobile: true } : { width: 1280, height: 870, deviceScaleFactor: 1, mobile: false });
  if (opt.tap === "1" || opt.page) await send("Emulation.setTouchEmulationEnabled", { enabled: true, maxTouchPoints: 5 });
  await send("Page.addScriptToEvaluateOnNewDocument", { source: `(${hooks})();${opt.gl === "1" ? `(${glHooks})();` : ""}` });
  // CPU seconds of Chrome's processes so far, by kind: {GPU: .., renderer: ..}
  const cpu = async () => { const { processInfo } = await send("SystemInfo.getProcessInfo", {}, 5000, true); const sum = { at: Date.now() / 1000 }; for (const x of processInfo) sum[x.type] = (sum[x.type] || 0) + x.cpuTime; return sum; };
  let cpuFrom = null;
  result.compositing = await send("SystemInfo.getInfo", {}, 10000, true).then((i) => i.gpu.featureStatus.gpu_compositing, (e) => e.message);
  const run = async (f, ...a) => { const r = await send("Runtime.evaluate", { expression: `(${f})(${a.map((x) => JSON.stringify(x)).join(",")})`, returnByValue: true, awaitPromise: true }); if (r.exceptionDetails) throw new Error(r.exceptionDetails.exception?.description || r.exceptionDetails.text); return r.result.value; };
  const shoot = async (name) => { if (opt.shots === "0" && name === "play") return; try { const { data } = await send("Page.captureScreenshot", { format: "png" }); const file = `${String(result.shots.length).padStart(2, "0")}-${name}.png`; fs.writeFileSync(path.join(out, file), Buffer.from(data, "base64")); result.shots.push([at(), file]); } catch (e) { note("shot", e.message); } };

  await send("Page.navigate", { url: `http://${opt.host}:${opt.port}/${opt.page}?play=1&music=${opt.music}&difficulty=${opt.difficulty}&auto=${opt.auto}` });
  result.gpu = await run(() => { const g = document.createElement("canvas").getContext("webgl2"); if (!g) return "no WebGL 2"; const e = g.getExtension("WEBGL_debug_renderer_info"); return g.getParameter(e ? e.UNMASKED_RENDERER_WEBGL : g.RENDERER) + (g.getExtension("WEBGL_compressed_texture_astc") ? ", ASTC" : ", no ASTC"); }).catch((e) => e.message);
  // A screenshot costs frames: the sample that holds one is marked and left out of the summary.
  let shots = 0, seen = 0, playingSince = 0, lastShot = 0, measured = 0, left = false, touch = 0, finished = false;
  while (at() < +opt.seconds && !failure && !finished) {
    await sleep(playingSince && opt.tap === "1" ? 330 : 500);
    const s = await run((from) => {
      const w = document.getElementById("stage")?.contentWindow, m = w?.__m, list = window.messages || [];
      const frames = m ? m.frames.splice(0) : [], gaps = []; for (let i = 1; i < frames.length; i++) gaps.push(frames[i][0] - frames[i - 1][0]);
      return { messages: list.slice(from).filter((x) => x.type !== "notes-sl:loader"), count: list.length, frames: frames.length, span: frames.length > 1 ? frames.at(-1)[0] - frames[0][0] : 0, worst: Math.max(0, ...gaps),
        work: frames.length ? frames.reduce((a, f) => a + f[1], 0) / frames.length : 0, wasm: m?.memories.length ? Math.round(Math.max(...m.memories.map((x) => x.buffer.byteLength)) / 1048576) : 0, js: Math.round((performance.memory?.usedJSHeapSize || 0) / 1048576) };
    }, seen).catch((e) => { note("probe", e.message); return null; });
    if (!s) continue;
    seen = s.count;
    const shot = result.shots.length !== shots; shots = result.shots.length;
    for (const m of s.messages) {
      const kind = m.type.slice(9);
      if (kind === "state" && m.phase !== phase) { phase = m.phase; await shoot(phase); if (phase === "playing") playingSince = at(); }
      result.timeline.push([at(), kind, kind === "state" ? [m.phase, m.progress, m.text, m.error].filter((x) => x !== undefined).join(" ") : JSON.stringify(m)]);
      if (kind === "result") { result.result = m; finished = true; }
      if (kind === "error" || m.phase === "error") { failure = m.message || m.error; }
    }
    result.samples.push({ at: at(), phase, fps: s.span ? +((s.frames - 1) * 1000 / s.span).toFixed(1) : 0, worst: +s.worst.toFixed(1), work: +s.work.toFixed(2), wasm: s.wasm, js: s.js, ...(shot ? { shot } : {}) });
    if (playingSince && !cpuFrom && at() - playingSince > 20) {
      cpuFrom = await cpu().catch(() => ({}));
      if (opt.gl === "1") result.glFrom = await run(() => { const w = document.getElementById("stage").contentWindow; return [JSON.parse(JSON.stringify(w.__gl)), w.performance.now()]; });
    }
    if (cpuFrom?.at && !result.cpuPercent && at() - playingSince > 32) {
      const now = await cpu(), span = now.at - cpuFrom.at;
      result.cpuPercent = Object.fromEntries(Object.keys(now).filter((k) => k !== "at").map((k) => [k, Math.round((now[k] - (cpuFrom[k] || 0)) * 100 / span)]));
      if (opt.gl === "1") {
        const [b, t] = await run(() => { const w = document.getElementById("stage").contentWindow; return [w.__gl, w.performance.now()]; }), [a, t0] = result.glFrom, secs = (t - t0) / 1000;
        const near = result.samples.filter((x) => x.at > at() - 12 && x.fps).map((x) => x.fps), fps = near.reduce((x, y) => x + y, 0) / near.length;
        result.gl = { fps: +fps.toFixed(1), drawsPerFrame: Math.round((b.draws - a.draws) / secs / fps), callsPerFrame: Math.round((b.calls - a.calls) / secs / fps), bufferUploadsPerFrame: Math.round((b.uploads - a.uploads) / secs / fps),
          waitsPerFrame: Object.fromEntries(Object.entries(b.waits).map(([k, v]) => [k, [+((v[0] - (a.waits[k]?.[0] || 0)) / secs / fps).toFixed(2), +((v[1] - (a.waits[k]?.[1] || 0)) / secs / fps).toFixed(3)]]).filter(([, v]) => v[0] > 0)) };
      }
    }
    if (playingSince && at() - measured > 30) { measured = at(); processes().then((m) => m && (result.processMb ||= []).push([at(), ...m])); }
    if (playingSince && at() - lastShot > 6 && !finished) { lastShot = at(); await shoot("play"); }
    if (playingSince && opt.tap === "1" && at() - playingSince > 6) {
      // on the line the notes are hit on, one lane after the other
      const spot = await run((lane) => { const b = document.getElementById("stage").getBoundingClientRect(); return [b.x + b.width * (0.2 + lane * 0.1), b.y + b.height * 0.795]; }, touch++ % 7), [x, y] = spot.map(Math.round);
      await send("Input.dispatchTouchEvent", { type: "touchStart", touchPoints: [{ x, y }] }); await sleep(60); await send("Input.dispatchTouchEvent", { type: "touchEnd", touchPoints: [] });
    }
    if (playingSince && +opt.play > 0 && !left && at() - playingSince > +opt.play) { left = true; await run(() => { document.querySelector('[data-send="exit"]').click(); }); }
  }
  await shoot("end");
  if (opt.net === "1") {
    const list = [...requests.values()].filter((x) => x.url.startsWith("http")).map((x) => ({ ...x, url: x.url.replace(/^https?:\/\/[^/]+\//, "") })), sum = {};
    for (const x of list) { const kind = x.url.replace(/^(app\/Build|app\/StreamingAssets|cdn|site|master|[^/?]*).*$/, "$1"), k = sum[kind] ||= { files: 0, bytes: 0 }; k.files++; k.bytes += x.bytes || 0; }
    result.net = sum; fs.writeFileSync(path.join(out, "net.json"), JSON.stringify(list, null, 0));
  }
  result.audio = await run(() => {
    const m = document.getElementById("stage").contentWindow.__m, c = m.contexts[0], ms = (x) => Math.round((x || 0) * 10000) / 10;
    const delays = m.downs.map(([seen, event]) => { const s = m.sounds.find((x) => x[0] >= event && x[0] - event < 150); return s ? [Math.round((seen - event) * 10) / 10, Math.round((s[0] - event) * 10) / 10] : null; });
    return { state: c?.state, rate: c?.sampleRate, baseMs: ms(c?.baseLatency), outputMs: ms(c?.outputLatency), sounds: m.sounds.length, touches: m.downs.length, touchToStartMs: delays };
  }).catch((e) => e.message);
  if (!playingSince && !failure) failure = "never got to playing";
  result.page = await run(() => { const w = document.getElementById("stage").contentWindow; return [w.document.title, !!w.unityInstance]; }).catch((e) => [e.message, false]);
  if (!failure && !result.page[1] && !/fake/.test(build)) failure = "the page was not the build: " + result.page[0];
} catch (e) { failure = String(e.stack || e); } finally { stop(); }

const playing = result.samples.filter((s) => s.phase === "playing" && s.fps && !s.shot), middle = (list) => [...list].sort((a, b) => a - b)[list.length >> 1];
result.summary = { failure, last: phase, seconds: at(), playing: playing.length ? { fpsMedian: middle(playing.map((s) => s.fps)), fpsLow: Math.min(...playing.map((s) => s.fps)), workMsMedian: middle(playing.map((s) => s.work)), worstFrameMs: Math.max(...playing.map((s) => s.worst)) } : null,
  memoryMb: { wasm: Math.max(0, ...result.samples.map((s) => s.wasm)), js: Math.max(0, ...result.samples.map((s) => s.js)), page: Math.max(0, ...(result.processMb || []).map((m) => m[1])), chrome: Math.max(0, ...(result.processMb || []).map((m) => m[2])) }, problems: problems.length };
result.problems = problems.slice(0, 200);
fs.writeFileSync(path.join(out, "result.json"), JSON.stringify(result, null, 1));
console.log(JSON.stringify({ gpu: result.gpu, compositing: result.compositing, cpuPercent: result.cpuPercent, gl: result.gl, net: result.net, ...result.summary, audio: result.audio, result: result.result }, null, 1));
console.log(result.timeline.filter((t, i, a) => i === 0 || i === a.length - 1 || t[2] !== a[i - 1][2]).slice(-25).map((t) => t.join(" ")).join("\n"));
console.log(problems.slice(0, 25).join("\n"));
log.end();
setTimeout(() => process.exit(failure ? 1 : 0), 300);
