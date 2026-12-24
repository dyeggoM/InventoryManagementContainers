import { Notify } from 'quasar';

export default function () {
  if (typeof window === 'undefined') return;

  window.addEventListener('sw-updated', () => {
    Notify.create({
      message: 'A new version is available.',
      color: 'primary',
      textColor: 'white',
      timeout: 0,
      position: 'top',
      actions: [
        { label: 'Reload', color: 'white', handler: () => window.location.reload() },
        { icon: 'close', color: 'white' },
      ],
    });
  });
}
