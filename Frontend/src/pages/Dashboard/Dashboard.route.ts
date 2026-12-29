import { redirect, type RouteObject } from 'react-router';

const lazy = async () => {
  const { Dashboard } = await import('./Dashboard');
  return { Component: Dashboard };
};

export const dashboardRoutes: RouteObject[] = [
  { index: true, loader: () => redirect('/dashboard') },
  { path: '/dashboard', lazy, handle: { crumb: 'Dashboard' } },
];
