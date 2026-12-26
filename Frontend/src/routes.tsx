import { createBrowserRouter } from 'react-router';
import { RequireAuth } from './components/common/RequireAuth';
import { AppLayout } from './components/common/AppLayout';
import { loginRoute } from './pages/Login/Login.route';
import { dashboardRoutes } from './pages/Dashboard/Dashboard.route';

export const router = createBrowserRouter([
  loginRoute,
  {
    element: <RequireAuth />,
    children: [
      {
        element: <AppLayout />,
        children: [...dashboardRoutes],
      },
    ],
  },
]);
