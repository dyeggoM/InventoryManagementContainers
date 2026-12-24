import { acceptHMRUpdate, defineStore } from 'pinia';
import { computed, ref } from 'vue';
import { Dark } from 'quasar';

export type ThemeMode = 'auto' | 'light' | 'dark';

const THEME_KEY = 'imc_theme';

const THEME_MODES: readonly ThemeMode[] = ['auto', 'light', 'dark'];

export function isThemeMode(value: unknown): value is ThemeMode {
  return typeof value === 'string' && (THEME_MODES as readonly string[]).includes(value);
}

export function readStoredThemeMode(): ThemeMode {
  try {
    const raw = typeof localStorage === 'undefined' ? null : localStorage.getItem(THEME_KEY);
    return isThemeMode(raw) ? raw : 'auto';
  } catch {
    return 'auto';
  }
}

function persistThemeMode(mode: ThemeMode): void {
  try {
    if (typeof localStorage === 'undefined') return;
    localStorage.setItem(THEME_KEY, mode);
  } catch {
    return;
  }
}

export function applyThemeMode(mode: ThemeMode): void {
  Dark.set(mode === 'auto' ? 'auto' : mode === 'dark');
}

export const useThemeStore = defineStore('theme', () => {
  const mode = ref<ThemeMode>(readStoredThemeMode());

  applyThemeMode(mode.value);

  const isDark = computed(() => Dark.isActive);

  function setMode(next: ThemeMode): void {
    mode.value = next;
    persistThemeMode(next);
    applyThemeMode(next);
  }

  return { mode, isDark, setMode };
});

if (import.meta.hot) {
  import.meta.hot.accept(acceptHMRUpdate(useThemeStore, import.meta.hot));
}
