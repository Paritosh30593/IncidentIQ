import type { RouteObject } from 'react-router';

const lazy = async () => {
  const { Settings } = await import('./Settings');
  return { Component: Settings };
};

export const settingsRoutes: RouteObject[] = [
  { path: '/settings', lazy, handle: { crumb: 'Settings' } },
];
