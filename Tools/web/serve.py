#!/usr/bin/env python3
"""Local test server of the browser build.

  /          the host page (host.html), which puts the build in an iframe as moenotes would
  /phone.html  the same for a phone: fills the screen, and reports how it runs (--reports)
  /app/...   the build
  /cdn/...   the game's own CDN, relayed: it answers no browser from another site. Only what is asked for is fetched, and
             kept in --cache. For testing on this computer; a public site needs its own copy of the files.
  /site/...  the chart site (charts and sounds), relayed and kept in the same way: later runs do not wait for it. Delete
             the cache's site folder to see a chart published again.
  /master/... the master data (GitHub, or jsDelivr when that does not answer), kept in the same way; phone.html asks here

usage: serve.py <build folder> [--port 8893] [--cache <folder>] [--host <this computer's address, for a phone on the same Wi-Fi>]
                [--reports <file: a line for each report of phone.html>]
"""
import argparse
import http.server
import json
import os
import shutil
import sys
import tempfile
import threading
import urllib.error
import urllib.parse
import urllib.request

MASTER = ["https://raw.githubusercontent.com/StarMoe-org/moenotes-masterdata/main", "https://cdn.jsdelivr.net/gh/StarMoe-org/moenotes-masterdata@main"]
REGION = "hk-tw-mo"
SITE = "https://assets.bdon.moe/chart-site"
HERE = os.path.dirname(os.path.abspath(__file__))


def cdn_root(cache):
    """Asked for at every start; when nobody answers, what it was last time."""
    kept = os.path.join(cache, "cdn-root.txt")
    for url in [m + "/current_version.json" for m in MASTER]:
        try:
            with urllib.request.urlopen(url, timeout=8) as r:
                root = json.load(r)["regions"][REGION]["server"]["cdnRoot"].split("|")[0].strip().rstrip("/")
        except (OSError, ValueError, KeyError) as e:
            print(f"{url}: {e}", file=sys.stderr, flush=True)
            continue
        with open(kept, "w", encoding="utf-8") as f:
            f.write(root)
        return root
    with open(kept, encoding="utf-8") as f:
        return f.read()


class Handler(http.server.SimpleHTTPRequestHandler):
    protocol_version = "HTTP/1.1"
    extensions_map = {**http.server.SimpleHTTPRequestHandler.extensions_map, ".wasm": "application/wasm", ".js": "text/javascript", ".data": "application/octet-stream", ".bundle": "application/octet-stream"}

    def translate_path(self, path):
        path = urllib.parse.unquote(urllib.parse.urlsplit(path).path)
        if path in ("/", "/host.html", "/phone.html"):
            return os.path.join(HERE, path[1:] or "host.html")
        for prefix, root in (("/app/", self.server.build), ("/cdn/", self.server.cache), ("/site/", os.path.join(self.server.cache, "site")), ("/master/", os.path.join(self.server.cache, "master"))):
            if path.startswith(prefix):
                full = os.path.realpath(os.path.join(root, path[len(prefix):]))
                if full == root or full.startswith(root + os.sep):
                    return full
        return os.path.join(HERE, "nothing-here")

    def send_head(self):
        url = urllib.parse.urlsplit(self.path).path
        if not url.startswith(("/cdn/", "/site/", "/master/")):
            # Another build at the same address may be older than what the browser has kept: "not modified" would bring that back.
            del self.headers["If-Modified-Since"]
        sources = []
        if url.startswith("/cdn/asset/"):
            sources = [self.server.cdn + url[len("/cdn"):]]
        elif url.startswith("/site/"):
            sources = [SITE + url[len("/site"):]]
        elif url.startswith("/master/"):
            sources = [m + url[len("/master"):] for m in MASTER]
        if sources:
            target = self.translate_path(self.path)
            if not target.startswith(self.server.cache + os.sep):
                return self.send_error(404)
            for i, source in enumerate(sources):
                if os.path.isfile(target):
                    break
                try:
                    self.fetch(source, target)
                except OSError as e:  # HTTPError too
                    if i == len(sources) - 1:
                        return self.send_error(getattr(e, "code", None) or 502)
        return super().send_head()

    def do_POST(self):
        size = int(self.headers.get("Content-Length") or 0)
        if self.path != "/report" or not self.server.reports or not 0 < size <= 65536:
            self.close_connection = True
            return self.send_error(404)
        try:
            line = json.dumps(json.loads(self.rfile.read(size)), ensure_ascii=False)
        except ValueError:
            return self.send_error(400)
        with self.server.lock, open(self.server.reports, "a", encoding="utf-8") as f:
            f.write(line + "\n")
        self.send_response(204)
        self.end_headers()

    @staticmethod
    def fetch(url, target):
        os.makedirs(os.path.dirname(target), exist_ok=True)
        with urllib.request.urlopen(urllib.request.Request(url, headers={"User-Agent": "Mozilla/5.0"}), timeout=60) as r:
            with tempfile.NamedTemporaryFile(dir=os.path.dirname(target), delete=False) as f:
                try:
                    shutil.copyfileobj(r, f)
                except OSError:
                    f.close()
                    os.unlink(f.name)
                    raise
        os.replace(f.name, target)

    def end_headers(self):
        self.send_header("Cache-Control", "no-cache")
        self.send_header("Access-Control-Allow-Origin", "*")
        super().end_headers()

    def log_message(self, format, *args):
        if len(args) > 1 and str(args[1]) >= "400":
            super().log_message(format, *args)


def main():
    p = argparse.ArgumentParser()
    p.add_argument("build")
    p.add_argument("--port", type=int, default=8893)
    p.add_argument("--cache", default=os.path.join(tempfile.gettempdir(), "notes-web-cdn"))
    p.add_argument("--host", default="127.0.0.1")
    p.add_argument("--reports")
    a = p.parse_args()
    server = http.server.ThreadingHTTPServer((a.host, a.port), Handler)
    server.reports, server.lock = a.reports, threading.Lock()
    server.build, server.cache = os.path.realpath(a.build), os.path.realpath(a.cache)
    os.makedirs(server.cache, exist_ok=True)
    server.cdn = cdn_root(server.cache)
    print(f"http://{a.host}:{a.port}/  build {server.build}  cdn {server.cdn}  cache {server.cache}", flush=True)
    server.serve_forever()


main()
