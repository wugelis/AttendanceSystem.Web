function getCsrfToken() {
  const meta = document.querySelector('meta[name="csrf-token"]');
  return meta ? meta.getAttribute('content') : '';
}

function getAppBase() {
  const meta = document.querySelector('meta[name="app-base"]');
  const base = meta ? meta.getAttribute('content') : '';
  return base ? base.replace(/\/$/, '') : '';
}

const appBase = getAppBase();

function resolveUrl(url) {
  return `${appBase}${url}`;
}

async function request(method, url, body) {
  const headers = { Accept: 'application/json' };
  if (body !== undefined) {
    headers['Content-Type'] = 'application/json';
  }
  if (method !== 'GET') {
    headers['X-CSRF-TOKEN'] = getCsrfToken();
  }

  const response = await fetch(resolveUrl(url), {
    method,
    headers,
    credentials: 'same-origin',
    body: body !== undefined ? JSON.stringify(body) : undefined,
  });

  if (!response.ok) {
    let message = `發生錯誤（${response.status}）`;
    try {
      const data = await response.json();
      if (data?.message) message = data.message;
    } catch {
      // ignore non-JSON error body
    }
    throw new Error(message);
  }

  if (response.status === 204) {
    return null;
  }

  const text = await response.text();
  return text ? JSON.parse(text) : null;
}

export const api = {
  get: (url) => request('GET', url),
  post: (url, body) => request('POST', url, body ?? {}),
  put: (url, body) => request('PUT', url, body ?? {}),
  del: (url) => request('DELETE', url),
};
