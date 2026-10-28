window.brilliant = {
  exchangeToken: async function (token) {
    await fetch('/auth/exchange', {
      method: 'POST',
      headers: { 'content-type': 'application/json' },
      body: JSON.stringify({ accessToken: token })
    });
  },
  logout: async function () {
    try {
      await fetch('/auth/logout', { method: 'POST' });
    } catch (e) { /* ignore */ }
  },
  createBlobUrl: function (bytes, contentType) {
    let data = bytes;
    if (typeof bytes === 'string') {
      const bin = atob(bytes);
      const arr = new Uint8Array(bin.length);
      for (let i = 0; i < bin.length; i++) arr[i] = bin.charCodeAt(i);
      data = arr;
    }
    return URL.createObjectURL(new Blob([data], { type: contentType || 'application/pdf' }));
  },
  revokeBlobUrl: function (url) {
    if (url) URL.revokeObjectURL(url);
  },
  downloadFile: function (fileName, base64, contentType) {
    let data;
    if (typeof base64 === 'string') {
      const bin = atob(base64);
      const arr = new Uint8Array(bin.length);
      for (let i = 0; i < bin.length; i++) arr[i] = bin.charCodeAt(i);
      data = arr;
    } else {
      data = base64;
    }
    const blob = new Blob([data], { type: contentType || 'application/octet-stream' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = fileName;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    setTimeout(() => URL.revokeObjectURL(url), 1000);
  },
  printDocument: function (title) {
    var prev = document.title;
    if (title) document.title = title;

    var done = false;
    var run = function () {
      if (done) return;
      try {
        window.print();
      } finally {
        done = true;
        document.title = prev;
      }
    };

    // The sheet is image and font heavy: printing before the banner/logos and
    // the webfonts are ready can produce a half-empty (or blank) first page.
    var pending = [];
    try {
      if (document.fonts && document.fonts.ready) pending.push(document.fonts.ready);
      var imgs = Array.prototype.slice.call(document.images || []);
      for (var i = 0; i < imgs.length; i++) {
        (function (img) {
          if (img.complete) return;
          pending.push(new Promise(function (res) {
            img.addEventListener('load', res);
            img.addEventListener('error', res);
          }));
        })(imgs[i]);
      }
    } catch (e) { /* ignore — print anyway */ }

    if (!pending.length) { run(); return; }

    var printed = false;
    var once = function () { if (printed) return; printed = true; run(); };
    Promise.all(pending).then(once, once);
    setTimeout(once, 700); // a broken image must never block printing
  },
  getSidebarCollapsed: function () {
    try { return localStorage.getItem('brilliant.sidebarCollapsed') === '1'; }
    catch (e) { return false; }
  },
  setSidebarCollapsed: function (collapsed) {
    try { localStorage.setItem('brilliant.sidebarCollapsed', collapsed ? '1' : '0'); }
    catch (e) { /* ignore */ }
  },
  initSidebarAuto: function (dotNetRef) {
    if (window.__sbAutoBound) { window.__sbAutoRef = dotNetRef; return; }
    window.__sbAutoBound = true;
    window.__sbAutoRef = dotNetRef;
    var handler = function () {
      try { window.__sbAutoRef.invokeMethodAsync('OnWindowWidthChanged', window.innerWidth); }
      catch (e) { }
    };
    window.addEventListener('resize', handler);
    handler();
  },
  // the menu is taller than the viewport, so make sure the page you are on
  // is actually visible in the rail after navigating
  scrollActiveNav: function () {
    var nav = document.querySelector('.nav');
    var active = nav && nav.querySelector('.nav__link.active');
    if (!nav || !active) return;
    var nr = nav.getBoundingClientRect();
    var ar = active.getBoundingClientRect();
    if (ar.top < nr.top || ar.bottom > nr.bottom) {
      nav.scrollTop += (ar.top - nr.top) - (nr.height - ar.height) / 2;
    }
  }
};
