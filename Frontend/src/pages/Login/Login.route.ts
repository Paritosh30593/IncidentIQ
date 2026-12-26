import type { RouteObject } from 'react-router';

export const loginRoute: RouteObject = {
  path: '/login',
  lazy: async () => {
    const { Login } = await import('./Login');
    return { Component: Login };
  },
};
