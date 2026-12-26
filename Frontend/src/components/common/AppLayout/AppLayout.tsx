import { Outlet } from 'react-router';
import { Navbar } from '../Navbar';

export const AppLayout = () => {
  return (
    <div className="flex h-screen">
      <Navbar />
      <main className="flex-1 overflow-auto">
        <Outlet />
      </main>
    </div>
  );
};
