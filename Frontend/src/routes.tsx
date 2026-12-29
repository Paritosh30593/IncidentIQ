import { createBrowserRouter } from 'react-router';
import { RequireAuth } from './components/common/RequireAuth';
import { AppLayout } from './components/common/AppLayout';
import { loginRoute } from './pages/Login/Login.route';
import { dashboardRoutes } from './pages/Dashboard/Dashboard.route';
import { incidentsRoutes } from './pages/Incidents/Incidents.route';
import { usersRoutes } from './pages/Users/Users.route';
import { settingsRoutes } from './pages/Settings/Settings.route';
import { notFoundRoute } from './pages/NotFound/NotFound.route';

export const router = createBrowserRouter([
  loginRoute,
  {
    element: <RequireAuth />,
    children: [
      {
        element: <AppLayout />,
        children: [
          ...dashboardRoutes,
          ...incidentsRoutes,
          ...usersRoutes,
          ...settingsRoutes,
          notFoundRoute,
        ],
      },
    ],
  },
]);
