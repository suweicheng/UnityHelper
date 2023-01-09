mergeInto(LibraryManager.library, {

 Scene_JS: function (topice) {
    Scene_JS_(topice);
  },

  Connect_JS: function (ip,port,cilentID) {
    Connect_JS_(Pointer_stringify(ip),Pointer_stringify(port),Pointer_stringify(cilentID));
  },
  Publish_JS: function (topice,msgData) {
    Publish_JS_(Pointer_stringify(topice),Pointer_stringify(msgData));
  },
  Subscribe_JS: function (topice,qos) {
    Subscribe_JS_(Pointer_stringify(topice),qos);
  },
  Unsubscribe_JS: function (topice) {
    Unsubscribe_JS_(Pointer_stringify(topice));
  }
});