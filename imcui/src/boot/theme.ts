import { applyThemeMode, readStoredThemeMode } from '../stores/theme-store';

export default function () {
  applyThemeMode(readStoredThemeMode());
}
