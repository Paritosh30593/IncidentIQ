import { Outlet } from 'react-router';
import { Navbar } from '../Navbar';
import { Breadcrumbs } from '../Breadcrumbs';

export const AppLayout = () => {
  return (
    <div className="flex h-screen bg-background">
      <Navbar />
      <div className="flex min-w-0 flex-1 flex-col">
        <div className="flex h-12 shrink-0 items-center border-b border-border px-6">
          <Breadcrumbs />
        </div>
        <main className="flex-1 overflow-auto p-6">
          <Outlet />
        </main>
      </div>
    </div>
  );
};
