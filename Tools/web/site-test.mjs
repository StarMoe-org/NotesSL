// Plays a song on MoeNotes' own page (/tools/live-play) in Chrome, by real clicks and under the browser's usual rules. Node 22.
//   node site-test.mjs <build folder> <result folder> [name=value ...]
//     site=http://localhost:3900   a MoeNotes that runs already, whose PUBLIC_LIVE_PLAYER_SITE is http://127.0.0.1:<port>/app,
//                                  PUBLIC_LIVE_PLAYER_ASSETS http://127.0.0.1:<port>/cdn and PUBLIC_CHART_SITE http://127.0.0.1:<port>/site
//     locale=  path=/tools/live-play  music=100001 difficulty=expert auto=1
//     screen=desktop|phone|portrait  dpr=<pixels per point>  (more than 1 draws the frame of another address too small here; a real phone does not)
//     full=1  the fullscreen button instead of pause and end
//     preview=1  the 3D chart preview instead: loads the chart, then fullscreen, lock, unlock and back
//     play=20   seconds of play, then pause, end, start again, end (0 = to the song's end)
//     master=<folder>  the master data repository's files: answers for its hosts, which this computer may reach slowly
//     cache=<folder>   serve.py's cache;  port=8893;  seconds=80
// Writes result.json, console.log and PNGs. Stops only what it started.
import { spawn } from "node:child_process";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const [build, out, ...rest] = process.argv.slice(2);
const opt = { site: "http://localhost:3900", locale: "", path: "/tools/live-play", music: "100001", difficulty: "expert", auto: "1", screen: "desktop", dpr: "", full: "0", preview: "0", play: "20", seconds: "80", port: "8893", cache: "", master: "",
  chrome: process.platform === "win32" ? "C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe" : "google-chrome", python: process.platform === "win32" ? "python" : "python3",
  ...Object.fromEntries(rest.map((a) => [a.slice(0, a.indexOf("=")), a.slice(a.indexOf("=") + 1)])) };
const SCREENS = { desktop: { width: 1280, height: 860, deviceScaleFactor: 1, mobile: false }, phone: { width: 844, height: 390, deviceScaleFactor: 1, mobile: true }, portrait: { width: 390, height: 844, deviceScaleFactor: 1, mobile: true } };
const t0 = Date.now(), at = () => +((Date.now() - t0) / 1000).toFixed(1), sleep = (ms) => new Promise((r) => setTimeout(r, ms));
fs.mkdirSync(out, { recursive: true });
const log = fs.createWriteStream(path.join(out, "console.log")), note = (kind, text) => log.write(`${at()} [${kind}] ${String(text).slice(0, 600)}\n`);
const result = { options: opt, steps: [], shots: [], failure: null }, children = [];
const step = (name, more) => { result.steps.push([at(), name, ...(more === undefined ? [] : [more])]); console.log(at(), name, more === undefined ? "" : JSON.stringify(more)); };

function hooks() {
  const m = window.__m = { frames: 0, sounds: 0, contexts: [] }, raf = window.requestAnimationFrame.bind(window), Audio = window.AudioContext, start = AudioBufferSourceNode.prototype.start;
  let last = 0; window.requestAnimationFrame = (f) => raf((t) => { if (t !== last) { last = t; m.frames++; } f(t); });
  m.events = []; for (const type of ["touchstart", "touchend", "touchcancel", "pointerdown", "pointercancel", "click"]) addEventListener(type, (e) => m.events.push([Math.round(performance.now()), type, e.target?.tagName + " " + String(e.target?.innerText || e.target?.type || "").slice(0, 20), Math.round(e.clientX ?? e.changedTouches?.[0]?.clientX), Math.round(e.clientY ?? e.changedTouches?.[0]?.clientY)]), true);
  window.AudioContext = class extends Audio { constructor(o) { super(o); m.contexts.push(this); } };
  AudioBufferSourceNode.prototype.start = function (...a) { m.sounds++; return start.apply(this, a); };
}
const MASTER = [[/^https:\/\/metadata\.bdon\.moe\/tw\/master\//, "hk-tw-mo/"], [/^https:\/\/metadata\.bdon\.moe\//, ""], [/^https:\/\/raw\.githubusercontent\.com\/StarMoe-org\/moenotes-masterdata\/main\//, ""], [/^https:\/\/cdn\.jsdelivr\.net\/gh\/StarMoe-org\/moenotes-masterdata@main\//, ""]];

try {
  const server = spawn(opt.python, ["-u", path.join(path.dirname(fileURLToPath(import.meta.url)), "serve.py"), build, "--port", opt.port, ...(opt.cache ? ["--cache", opt.cache] : [])], { stdio: ["ignore", "pipe", "pipe"] });
  children.push(server); server.stderr.on("data", (d) => note("server", String(d).trim()));
  await new Promise((ok, no) => { server.stdout.once("data", ok); server.once("exit", () => no(new Error("serve.py ended"))); setTimeout(() => no(new Error("serve.py does not answer")), 30000).unref(); });
  const browser = spawn(opt.chrome, ["--headless=new", "--remote-debugging-port=0", `--user-data-dir=${path.resolve(out, "..", "site-profile")}`, "--no-first-run", "--no-default-browser-check", "--disable-sync", "--mute-audio", "--ignore-gpu-blocklist", "--force_high_performance_gpu",
    ...(process.platform === "win32" ? ["--use-angle=vulkan", "--enable-features=Vulkan,DefaultANGLEVulkan,VulkanFromANGLE"] : []), "about:blank"], { stdio: ["ignore", "ignore", "pipe"] });
  children.push(browser);
  const address = await new Promise((ok, no) => { let text = ""; browser.stderr.on("data", (d) => { const m = (text += d).match(/DevTools listening on (ws:\S+)/); if (m) ok(m[1]); }); setTimeout(() => no(new Error("Chrome did not start")), 20000).unref(); });
  const socket = new WebSocket(address); await new Promise((ok, no) => { socket.onopen = ok; socket.onerror = no; });
  let id = 0, page = null, player = null; const asked = new Map(), served = {};
  const send = (method, params = {}, sessionId) => new Promise((ok, no) => { const n = ++id, timer = setTimeout(() => no(new Error(method + " timed out")), 20000); asked.set(n, [ok, no, timer]); socket.send(JSON.stringify({ id: n, method, params, sessionId })); });
  const prepare = async (sessionId, frame) => {
    const quiet = (p) => p.catch((e) => note("cdp", e.message));
    await Promise.all(["Runtime.enable", "Page.enable", "Log.enable"].map((d) => quiet(send(d, {}, sessionId))));
    if (opt.master) await quiet(send("Fetch.enable", { patterns: ["https://metadata.bdon.moe/*", "https://raw.githubusercontent.com/*", "https://cdn.jsdelivr.net/*"].map((urlPattern) => ({ urlPattern })) }, sessionId));
    await quiet(send("Page.addScriptToEvaluateOnNewDocument", { source: `(${hooks})()`, runImmediately: true }, sessionId));
    await quiet(send("Target.setAutoAttach", { autoAttach: true, waitForDebuggerOnStart: true, flatten: true }, sessionId));
    if (frame) await quiet(send("Runtime.runIfWaitingForDebugger", {}, sessionId));
  };
  socket.onmessage = (e) => {
    const m = JSON.parse(e.data), p = m.params;
    if (m.id) { const [ok, no, timer] = asked.get(m.id) || []; asked.delete(m.id); clearTimeout(timer); if (ok) m.error ? no(new Error(m.error.message)) : ok(m.result); }
    else if (m.method === "Target.attachedToTarget") { if (p.targetInfo.type === "iframe") { player = p.sessionId; step("player frame", p.targetInfo.url.replace(/^https?:\/\/[^/]+/, "").slice(0, 200)); } prepare(p.sessionId, true); }
    else if (m.method === "Target.detachedFromTarget" && p.sessionId === player) { player = null; step("player gone"); }
    else if (m.method === "Fetch.requestPaused") {
      const [from, to] = MASTER.find(([r]) => r.test(p.request.url)) || [], file = from && path.join(opt.master, to + p.request.url.replace(from, "").split("?")[0]);
      const host = new URL(p.request.url).host; served[host] = (served[host] || 0) + 1;
      if (file && fs.existsSync(file)) { send("Fetch.fulfillRequest", { requestId: p.requestId, responseCode: 200, responseHeaders: [{ name: "Access-Control-Allow-Origin", value: "*" }, { name: "Content-Type", value: "application/json" }], body: fs.readFileSync(file).toString("base64") }, m.sessionId).catch(() => { }); }
      else send("Fetch.continueRequest", { requestId: p.requestId }, m.sessionId).catch(() => { });
    }
    else if (m.method === "Runtime.consoleAPICalled") note(p.type, p.args.map((a) => a.value ?? a.description ?? "").join(" "));
    else if (m.method === "Runtime.exceptionThrown") { note("exception", p.exceptionDetails.exception?.description || p.exceptionDetails.text); result.exceptions = (result.exceptions || 0) + 1; }
    else if (m.method === "Log.entryAdded") note("log-" + p.entry.level, `${p.entry.text} ${p.entry.url || ""}`);
  };
  const { targetInfos } = await send("Target.getTargets");
  page = (await send("Target.attachToTarget", { targetId: targetInfos.find((t) => t.type === "page").targetId, flatten: true })).sessionId;
  await prepare(page, false);
  await send("Emulation.setDeviceMetricsOverride", { ...SCREENS[opt.screen], ...(opt.dpr ? { deviceScaleFactor: +opt.dpr } : {}) }, page);
  const touch = opt.screen !== "desktop"; if (touch) await send("Emulation.setTouchEmulationEnabled", { enabled: true, maxTouchPoints: 5 }, page);
  const run = async (f, args = [], sessionId = page) => { const r = await send("Runtime.evaluate", { expression: `(${f})(${args.map((x) => JSON.stringify(x)).join(",")})`, returnByValue: true, awaitPromise: true }, sessionId); if (r.exceptionDetails) throw new Error(r.exceptionDetails.exception?.description || r.exceptionDetails.text); return r.result.value; };
  const shoot = async (name) => { const { data } = await send("Page.captureScreenshot", { format: "png" }, page), file = `${String(result.shots.length).padStart(2, "0")}-${name}.png`; fs.writeFileSync(path.join(out, file), Buffer.from(data, "base64")); result.shots.push(file); };
  // The stage is the only region with an aspect box; its first primary button starts a live.
  const look = () => run(() => {
    const stage = document.querySelector('main [role="region"]') || document.querySelector('[role="region"]'), over = stage?.querySelector(".bg-black.absolute");
    return { ready: !!stage?.querySelector("button.button-primary"), over: over ? over.innerText.replace(/\s+/g, " ").trim().slice(0, 200) : null, bar: stage?.querySelector('[role="progressbar"]')?.getAttribute("aria-valuenow"), frame: !!stage?.querySelector("iframe"),
      full: document.fullscreenElement ? "browser" : stage && getComputedStyle(stage).position === "fixed" ? "page" : "", hint: stage?.querySelector('p[role="status"]')?.innerText, activated: navigator.userActivation?.hasBeenActive, buttons: [...(stage?.nextElementSibling?.querySelectorAll("button") || [])].map((b) => b.innerText.trim()), disabled: !!document.querySelector("fieldset")?.disabled, size: stage ? [stage.clientWidth, stage.clientHeight] : null, wide: document.documentElement.scrollWidth > innerWidth, focus: document.activeElement?.tagName };
  });
  const click = async (f, ...args) => {
    await run(f, args); await sleep(250); const box = await run(f, args); if (!box) throw new Error("nothing to click: " + args.join(" "));
    if (touch) { await send("Input.dispatchTouchEvent", { type: "touchStart", touchPoints: [{ x: box[0], y: box[1] }] }, page); await sleep(70); await send("Input.dispatchTouchEvent", { type: "touchEnd", touchPoints: [] }, page); await sleep(400); }
    else for (const type of ["mousePressed", "mouseReleased"]) await send("Input.dispatchMouseEvent", { type, x: box[0], y: box[1], button: "left", clickCount: 1 }, page);
  };
  const place = (kind, text) => {
    const stage = document.querySelector('main [role="region"]') || document.querySelector('[role="region"]');
    const e = kind === "start" ? stage.querySelector("button.button-primary") : kind === "auto" ? document.querySelector("fieldset input[type=checkbox]") : [...stage.nextElementSibling.querySelectorAll("button")][+text];
    if (!e) return null; e.scrollIntoView({ block: "center", behavior: "instant" }); const r = e.getBoundingClientRect(); return [r.x + r.width / 2, r.y + r.height / 2];
  };
  const until = async (name, test, limit) => { const from = at(); let s, said; for (;;) { s = await look(); const key = (s.over || "-").replace(/\d+/g, "#"); if (key !== said) { said = key; step("  " + (s.over ?? "(nothing over the player)"), s.bar ?? undefined); } if (test(s)) { step(name, { after: +(at() - from).toFixed(1) }); return s; } if (at() - from > limit || at() > +opt.seconds) throw new Error(`${name}: not within the time; ${JSON.stringify(s)}`); await sleep(250); } };
  const playing = (s) => s.frame && s.over === null;
  const inside = () => run(() => ({ sounds: window.__m.sounds, frames: window.__m.frames, audio: window.__m.contexts.map((c) => c.state), size: [innerWidth, innerHeight], lang: new URLSearchParams(location.search).get("lang") }), [], player);

  await send("Page.navigate", { url: `${opt.site}${opt.locale}${opt.path}?music=${opt.music}&difficulty=${opt.difficulty}` }, page);
  if (opt.preview === "1") {
    const state = () => run(() => {
      const stage = document.querySelector('main [role="region"]'), r = stage?.getBoundingClientRect(), inner = [...(stage?.querySelectorAll("*") || [])].find((e) => e.shadowRoot)?.shadowRoot, named = (n) => !!inner?.querySelector(`button[aria-label="${n}"], button[title="${n}"]`);
      return { canvas: !!inner?.querySelector("canvas"), text: stage?.querySelector('.absolute.inset-0.z-10')?.innerText.replace(/\s+/g, " ").slice(0, 160) ?? null, size: r && [Math.round(r.width), Math.round(r.height)], full: document.fullscreenElement ? "browser" : stage && getComputedStyle(stage).position === "fixed" ? "page" : "",
        onTop: !!stage && [[0.5, 0.03], [0.05, 0.5], [0.5, 0.5]].every(([x, y]) => stage.contains(document.elementFromPoint(r.x + r.width * x, r.y + r.height * y))), locked: !!stage?.querySelector("[inert]"), lock: named("锁定画面"), out: named("退出全屏") };
    }).catch(() => null);
    const press = (...names) => click((list) => { const stage = document.querySelector('main [role="region"]'), inner = [...stage.querySelectorAll("*")].find((e) => e.shadowRoot).shadowRoot, b = [...stage.querySelectorAll("button"), ...inner.querySelectorAll("button")].find((x) => list.some((n) => x.ariaLabel === n || x.title === n || x.innerText.trim() === n)); if (!b) return null; const r = b.getBoundingClientRect(); return [r.x + r.width / 2, r.y + r.height / 2]; }, names);
    for (let s, said; !((s = await state())?.canvas && s.text === null);) { const key = s?.text?.replace(/\d/g, ""); if (key !== said) { said = key; step("  " + s?.text); } if (at() > +opt.seconds) throw new Error("the preview did not start: " + JSON.stringify(s)); await sleep(500); }
    await sleep(1500); step("preview", await state()); await shoot("preview");
    await run(() => { const stage = document.querySelector('main [role="region"]'), r = stage.getBoundingClientRect(); return [r.x + r.width / 2, r.y + r.height / 2]; }).then(([x, y]) => send("Input.dispatchMouseEvent", { type: "mouseMoved", x, y }, page)); await press("全屏"); await sleep(1200); step("fullscreen", await state()); await shoot("fullscreen");
    await press("锁定画面"); await sleep(600); step("locked", await state()); await press("解锁"); await sleep(600); step("unlocked", await state());
    await press("退出全屏"); await sleep(1000); step("left", await state()); await shoot("left");
    result.finished = true;
  }
  if (!result.finished) for (let s; !(s = await look().catch(() => null))?.ready;) { if (at() > 45) throw new Error("no start button: " + JSON.stringify(s)); await sleep(300); }
  if (result.finished) throw null;
  await sleep(800); step("page", await look()); await shoot("page");
  if (opt.auto === "1") await click(place, "auto");
  await click(place, "start"); await sleep(700); await shoot("started");
  if ((await look()).ready) { step("events", await run(() => window.__m.events)); throw new Error("the start button did nothing"); }
  step("playing", await until("playing", playing, 60)); step("master data asked from", served); await sleep(4000); await shoot("playing"); step("inside", await inside());
  if (opt.play === "0") {
    await until("result", (s) => !playing(s), 200); await sleep(500); step("end", await look()); await shoot("result");
    result.panel = await run(() => document.querySelector('section[aria-live]')?.innerText.replace(/\s+/g, " ")); step("panel", result.panel);
  } else {
    await sleep(Math.max(0, +opt.play - 4) * 1000); const a = await inside(); await sleep(2000); const b = await inside(); step("frames a second", (b.frames - a.frames) / 2); step("inside", b); await shoot("play");
    if ((await look()).hint) { await click(() => [innerWidth / 2, innerHeight / 2 + 60]); await sleep(1500); step("after a touch inside", { ...(await inside()), hint: (await look()).hint }); await shoot("touched"); await sleep(5000); const c = await inside(); await sleep(2000); const d = await inside(); step("frames a second", (d.frames - c.frames) / 2); await shoot("later"); }
    if ((await look()).full) {
      await run(() => { document.querySelector("iframe").contentWindow.postMessage({ type: "notes-sl:exit" }, "*"); }); step("ended", await until("ended", (s) => s.ready, 20)); await shoot("ended");
      await click(() => { const b = [...document.querySelectorAll('[role="region"] button')].at(-1); const r = b.getBoundingClientRect(); return [r.x + r.width / 2, r.y + r.height / 2]; }); await sleep(600); step("left", await look()); await shoot("left");
    } else if (opt.full === "1") {
      await click(place, "bar", "2"); await sleep(1500); step("fullscreen", { ...(await look()), inside: (await inside()).size }); await shoot("fullscreen"); await run(() => document.exitFullscreen()); await sleep(800); step("left", await look());
    } else {
      await click(place, "bar", "0"); await sleep(1200); await shoot("paused");
      await click(place, "bar", "1"); step("ended", await until("ended", (s) => s.ready, 20)); await shoot("ended");
      await click(place, "start"); await until("playing again", playing, 40); await shoot("again");
    }
  }
} catch (e) { if (e !== null) { result.failure = e.message; step("FAILED", e.message); } } finally {
  fs.writeFileSync(path.join(out, "result.json"), JSON.stringify(result, null, 1)); children.forEach((c) => { try { c.kill(); } catch { } }); setTimeout(() => process.exit(result.failure ? 1 : 0), 300);
}
