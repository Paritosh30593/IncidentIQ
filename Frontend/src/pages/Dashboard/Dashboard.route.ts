import type { RouteObject } from 'react-router';

const lazy = async () => {
  const { Dashboard } = await import('./Dashboard');
  return { Component: Dashboard };
};

export const dashboardRoutes: RouteObject[] = [
  { path: '/', lazy },
  { path: '/dashboard', lazy },
];
