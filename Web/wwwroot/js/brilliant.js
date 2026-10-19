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
  }
};
