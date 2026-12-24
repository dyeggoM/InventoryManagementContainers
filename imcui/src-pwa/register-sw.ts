const workerFile =
  (import.meta.env.QUASAR_SERVICE_WORKER_FILE as string | undefined) ?? 'service-worker.js';

export function registerServiceWorker(): void {
  if (typeof navigator === 'undefined' || !('serviceWorker' in navigator)) return;

  navigator.serviceWorker
    .register(workerFile)
    .then((registration) => {
      registration.addEventListener('updatefound', () => {
        const installing = registration.installing;
        if (!installing) return;

        installing.addEventListener('statechange', () => {
          if (installing.state === 'installed' && navigator.serviceWorker.controller) {
            window.dispatchEvent(new CustomEvent('sw-updated'));
          }
        });
      });
    })
    .catch((error: unknown) => {
      console.error('Service worker registration failed:', error);
    });
}

registerServiceWorker();
