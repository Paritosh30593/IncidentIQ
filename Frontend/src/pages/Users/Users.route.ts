import type { RouteObject } from 'react-router';

const lazy = async () => {
  const { Users } = await import('./Users');
  return { Component: Users };
};

export const usersRoutes: RouteObject[] = [
  { path: '/users', lazy, handle: { crumb: 'Users' } },
];
