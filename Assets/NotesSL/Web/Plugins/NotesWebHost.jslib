// NSWeb.cs's side of the page (WebGLTemplates/NotesSL/index.html, window.NotesSLHost).
mergeInto(LibraryManager.library, {
  $NSHText: function (text) {
    if (text === null || text === undefined) return 0;
    text = String(text);
    var size = lengthBytesUTF8(text) + 1, ptr = _malloc(size);
    stringToUTF8(text, ptr, size);
    return ptr;
  },

  // Asked every frame, so that nothing the page sent before the game was up is lost.
  NotesSLHost_Poll__deps: ['$NSHText'],
  NotesSLHost_Poll: function () {
    var host = window.NotesSLHost;
    return NSHText(host && host.inbox.length ? host.inbox.shift() : null);
  },

  NotesSLHost_Post: function (json) {
    if (window.NotesSLHost) window.NotesSLHost.post(JSON.parse(UTF8ToString(json)));
  },

  NotesSLHost_Config__deps: ['$NSHText'],
  NotesSLHost_Config: function (name) {
    var host = window.NotesSLHost;
    return NSHText(host && host.config[UTF8ToString(name)]);
  }
});
