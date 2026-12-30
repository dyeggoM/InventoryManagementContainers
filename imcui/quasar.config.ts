import { defineConfig } from '#q-app';

export default defineConfig((ctx) => {
  return {
    boot: ['theme', 'pwa', 'offline'],

    css: ['app.scss'],

    extras: ['roboto-font', 'material-icons'],

    build: {
      target: {},

      typescript: {
        strict: true,
        vueShim: true,
      },

      filenameBasedRouting: true,

      vueRouterMode: 'hash',

      alias: {
        '@services': ctx.appPaths.resolve.src('services'),
      },

      vitePlugins: [
        [
          'vite-plugin-checker',
          {
            vueTsc: true,
            eslint: {
              lintCommand: 'eslint -c ./eslint.config.js "./src*/**/*.{ts,js,mjs,cjs,vue}"',
              useFlatConfig: true,
            },
          },
          { server: false },
        ],
      ],
    },

    devServer: {
      host: '0.0.0.0',
      port: 9000,
      open: true,
    },

    framework: {
      config: {},

      lang: 'es',

      //

      plugins: ['Dialog', 'Notify', 'Dark'],
    },

    animations: [],

    sourceFiles: {
      pwaRegisterServiceWorker: 'src-pwa/register-sw',
    },

    ssr: {
      prodPort: 3000,
      middlewares: ['render'],
    },

    ssg: {},

    pwa: {
      workboxMode: 'GenerateSW',
    },

    cordova: {},

    capacitor: {
      hideSplashscreen: true,
    },

    electron: {
      preloadScripts: ['electron-preload'],

      inspectPort: 5858,

      bundler: 'packager',

      packager: {},

      builder: {
        appId: 'imcui',
      },
    },

    bex: {
      extraScripts: [],
    },
  };
});
