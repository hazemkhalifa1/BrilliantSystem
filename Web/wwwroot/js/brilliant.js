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
  }
};
