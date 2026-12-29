import type { RouteObject } from 'react-router';

const lazy = async () => {
  const { Incidents } = await import('./Incidents');
  return { Component: Incidents };
};

export const incidentsRoutes: RouteObject[] = [
  { path: '/incidents', lazy, handle: { crumb: 'Incidents' } },
];
