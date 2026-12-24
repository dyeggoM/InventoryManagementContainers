import { defineRouter } from '#q-app';
import { routes, handleHotUpdate } from 'vue-router/auto-routes';
import {
  createMemoryHistory,
  createRouter,
  createWebHashHistory,
  createWebHistory,
} from 'vue-router';
import { setLoginRedirect } from '../services/api';
import { useAuthStore } from '../stores/auth-store';
import { LOGIN_PATH, resolveNavigation } from './guards';

export default defineRouter(({ store }) => {
  const createHistory = import.meta.env.QUASAR_SERVER
    ? createMemoryHistory
    : import.meta.env.QUASAR_VUE_ROUTER_MODE === 'history'
      ? createWebHistory
      : createWebHashHistory;

  const Router = createRouter({
    scrollBehavior: () => ({ left: 0, top: 0 }),
    routes,

    history: createHistory(import.meta.env.QUASAR_VUE_ROUTER_BASE),
  });

  Router.beforeEach(async (to) => {
    const auth = useAuthStore(store);

    if (auth.isAuthenticated && auth.tokenExpired) await auth.refresh();

    const decision = resolveNavigation({
      path: to.path,
      isAuthenticated: auth.isAuthenticated,
      roles: auth.roles,
    });

    return decision.allowed ? true : decision.redirect;
  });

  setLoginRedirect((returnTo) => {
    const query = returnTo ? { redirect: returnTo } : {};
    void Router.replace({ path: LOGIN_PATH, query });
  });

  if (import.meta.hot) {
    handleHotUpdate(Router);
  }

  return Router;
});
