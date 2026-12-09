export function isApiRequest(url: string, apiBaseUrl: string): boolean {
  if (url.startsWith('/api')) {
    return true;
  }

  if (apiBaseUrl.length > 0 && url.startsWith(apiBaseUrl)) {
    return true;
  }

  return false;
}
