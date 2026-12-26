import { useState } from 'react';
import { NavLink } from 'react-router';
import iconUrl from '../../../assets/icon.svg';
import { useMsal } from '@azure/msal-react';
import { FiChevronLeft, FiChevronRight, FiLogOut } from 'react-icons/fi';
import { ThemeToggle } from '../../ui/ThemeToggle';
import { navItems } from './Navbar.routes';

export const Navbar = () => {
  const { instance } = useMsal();
  const [collapsed, setCollapsed] = useState(false);

  const handleSignOut = () => {
    instance.logoutRedirect({ postLogoutRedirectUri: '/' });
  };

  return (
    <nav
      className={`flex h-full flex-col border-r border-border bg-background p-2 transition-[width] duration-200 ${collapsed ? 'w-16' : 'w-60'
        }`}
    >
      <div className={`${collapsed ? 'mb-2' : 'mb-5'} flex items-center gap-2`}>
        <NavLink
          to="/"
          aria-label="IncidentIQ home"
          className="flex flex-1 items-center gap-3 overflow-hidden rounded-md px-3 py-2 hover:bg-muted"
        >
          <img src={iconUrl} alt="" className="shrink-0" />
          {
            !collapsed && (
              <span className="whitespace-nowrap text-lg font-bold text-foreground">
                IncidentIQ
              </span>
            )
          }
        </NavLink>
        {
          !collapsed && (
            <button
              type="button"
              onClick={() => setCollapsed(true)}
              aria-label="Collapse sidebar"
              className="flex shrink-0 items-center justify-center rounded-md p-2 text-foreground hover:bg-muted"
            >
              <FiChevronLeft size={18} />
            </button>
          )
        }
      </div>

      {
        collapsed && (
          <button
            type="button"
            onClick={() => setCollapsed(false)}
            aria-label="Expand sidebar"
            className="mb-2 flex items-center justify-center rounded-md p-2 text-foreground hover:bg-muted"
          >
            <FiChevronRight size={18} />
          </button>
        )
      }

      <div className="flex flex-1 flex-col gap-6">
        {
          navItems.map(({ section, links }, index) => (
            <section key={section} className="flex flex-col gap-1">
              {
                collapsed
                  ? index > 0 && <div className="-mt-3 mx-3 mb-1 border-t border-border"></div>
                  : <p className="px-3 text-xs font-bold uppercase tracking-wide text-muted-foreground">
                    {section}
                  </p>
              }
              <ul className="flex flex-col gap-1 pt-1">
                {
                  links.map(({ to, label, icon: Icon }) => (
                    <li key={to}>
                      <NavLink
                        to={to}
                        end={to === '/'}
                        title={collapsed ? label : undefined}
                        className={({ isActive }) =>
                          `flex items-center gap-3 rounded-md px-3 py-2 text-sm font-normal ${collapsed ? 'justify-center' : ''
                          } ${isActive
                            ? 'bg-primary text-primary-foreground'
                            : 'text-foreground hover:bg-muted'
                          }`
                        }
                      >
                        <Icon className="h-4 w-4 shrink-0" />
                        {!collapsed && label}
                      </NavLink>
                    </li>
                  ))
                }
              </ul>
            </section>
          ))
        }
      </div>

      <div
        className={`flex items-center gap-2 ${collapsed ? 'flex-col' : 'justify-between'
          }`}
      >
        <button
          type="button"
          onClick={handleSignOut}
          title={collapsed ? 'Sign out' : undefined}
          className={`flex items-center gap-3 rounded-md px-3 py-2 text-sm font-medium text-foreground hover:bg-muted ${collapsed ? 'justify-center' : 'flex-1 text-left'
            }`}
        >
          {collapsed ? <FiLogOut size={16} /> : 'Sign out'}
        </button>
        <ThemeToggle />
      </div>
    </nav>
  );
};