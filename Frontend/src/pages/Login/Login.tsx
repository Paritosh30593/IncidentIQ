import { Navigate, useLocation } from 'react-router';
import { InteractionStatus } from '@azure/msal-browser';
import { useIsAuthenticated, useMsal } from '@azure/msal-react';
import { Button } from 'primereact/button';
import { loginRequest } from '../../config/authConfig';
import { CiLogin } from 'react-icons/ci';
import { ThemeToggle } from '../../components/ui/ThemeToggle';
import iconUrl from '../../assets/icon.svg';

export const Login = () => {
  const { instance, inProgress } = useMsal();
  const isAuthenticated = useIsAuthenticated();
  const location = useLocation();
  const from = (location.state as { from?: { pathname: string } } | null)?.from?.pathname ?? '/';

  if (inProgress !== InteractionStatus.None) {
    return null;
  }

  if (isAuthenticated) {
    return <Navigate to={from} replace />;
  }

  const handleSignIn = () => {
    instance.loginRedirect({ ...loginRequest, redirectStartPage: from });
  };

  return (
    <div className="relative flex h-screen items-center justify-center bg-background px-4">
      <div className="absolute right-4 top-4">
        <ThemeToggle />
      </div>
      <div className="w-full max-w-sm rounded-lg border border-border bg-card p-8 text-card-foreground shadow-sm">
        <div className="flex flex-col items-center text-center">
          <img src={iconUrl} alt="" className="mb-4" />
          <h1 className="text-xl font-bold text-foreground">IncidentIQ</h1>
          <p className="mt-1 text-sm text-muted-foreground">
            Sign in with your organization account to continue
          </p>
        </div>

        <Button
          unstyled
          type="button"
          onClick={handleSignIn}
          className="mt-6 flex w-full items-center justify-center gap-2 rounded-md bg-primary px-4 py-2.5 text-sm font-medium text-primary-foreground transition-opacity hover:opacity-90 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2"
        >
          <CiLogin className="text-base" />
          Sign in
        </Button>

        <p className="mt-6 text-center text-xs text-muted-foreground">
          Protected by your organization&apos;s identity provider
        </p>
      </div>
    </div>
  );
};
