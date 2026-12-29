import type { RouteObject } from 'react-router';

const lazy = async () => {
  const { NotFound } = await import('./NotFound');
  return { Component: NotFound };
};

export const notFoundRoute: RouteObject = { path: '*', lazy, handle: { crumb: 'Not found' } };
