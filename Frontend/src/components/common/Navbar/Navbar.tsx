import { useEffect, useRef, useState, type KeyboardEvent as ReactKeyboardEvent } from 'react';
import { NavLink } from 'react-router';
import iconUrl from '../../../assets/icon.svg';
import { useMsal } from '@azure/msal-react';
import { ThemeToggle } from '../../ui/ThemeToggle';
import { navItems } from './Navbar.routes';
import {
  FiChevronDown,
  FiChevronLeft,
  FiChevronRight,
  FiLogOut,
  FiSettings,
  FiUser,
} from 'react-icons/fi';

const getMenuItems = (container: HTMLElement | null) =>
  Array.from(container?.querySelectorAll<HTMLElement>('[role="menuitem"]') ?? []);

export const Navbar = () => {
  const { instance, accounts } = useMsal();
  const [collapsed, setCollapsed] = useState(false);
  const [menuOpen, setMenuOpen] = useState(false);
  const menuRef = useRef<HTMLDivElement>(null);
  const menuTriggerRef = useRef<HTMLButtonElement>(null);

  const account = accounts[0];
  const displayName = account?.name ?? account?.username ?? 'User';
  const initials = displayName
    .split(' ')
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0]?.toUpperCase())
    .join('');

  useEffect(() => {
    if (!menuOpen) return;

    const handlePointerDown = (event: PointerEvent) => {
      if (menuRef.current && !menuRef.current.contains(event.target as Node)) {
        setMenuOpen(false);
      }
    };

    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key !== 'Escape') return;
      setMenuOpen(false);
      menuTriggerRef.current?.focus();
    };

    document.addEventListener('pointerdown', handlePointerDown);
    document.addEventListener('keydown', handleKeyDown);

    getMenuItems(menuRef.current)[0]?.focus();

    return () => {
      document.removeEventListener('pointerdown', handlePointerDown);
      document.removeEventListener('keydown', handleKeyDown);
    };
  }, [menuOpen]);

  const handleMenuKeyDown = (event: ReactKeyboardEvent<HTMLDivElement>) => {
    const keys = ['ArrowDown', 'ArrowUp', 'Home', 'End'];
    if (!keys.includes(event.key)) return;

    const items = getMenuItems(menuRef.current);
    if (items.length === 0) return;

    event.preventDefault();
    const current = items.indexOf(document.activeElement as HTMLElement);
    const next =
      event.key === 'Home' ? 0
        : event.key === 'End' ? items.length - 1
          : event.key === 'ArrowDown' ? (current + 1) % items.length
            : (current - 1 + items.length) % items.length;

    items[next]?.focus();
  };

  const handleSignOut = () => {
    instance.logoutRedirect({ postLogoutRedirectUri: '/' });
  };

  return (
    <nav
      className={`flex h-full flex-col border-r border-border bg-accent p-2 transition-[width] duration-200 ${collapsed ? 'w-16' : 'w-60'
        }`}
    >
      <div
        className={`flex items-center gap-2 ${collapsed ? 'mb-5 mt-2 justify-center' : 'mb-5 justify-between'
          }`}
      >
        {
          !collapsed && (
            <div className="flex flex-1 items-center gap-3 overflow-hidden px-3 py-2">
              <img src={iconUrl} alt="" className="shrink-0" />
              <span className="whitespace-nowrap text-lg font-bold text-foreground">
                IncidentIQ
              </span>
            </div>
          )
        }
        <button
          type="button"
          onClick={() => setCollapsed((prev) => !prev)}
          aria-label={collapsed ? 'Expand sidebar' : 'Collapse sidebar'}
          title={collapsed ? 'Expand sidebar' : 'Collapse sidebar'}
          className={`group flex shrink-0 items-center justify-center text-foreground ${collapsed ? '' : 'rounded-md p-2 hover:bg-muted'
            }`}
        >
          {
            collapsed
              ? (
                <span className="relative flex h-9 w-9 shrink-0 items-center justify-center">
                  <img
                    src={iconUrl}
                    alt=""
                    className="absolute inset-0 h-full w-full opacity-100 group-hover:opacity-0"
                  />
                  <span className="absolute inset-0 flex items-center justify-center opacity-0 group-hover:opacity-100">
                    <span className="rounded-md p-2 group-hover:bg-muted">
                      <FiChevronRight size={18} />
                    </span>
                  </span>
                </span>
              )
              : <FiChevronLeft size={18} />
          }
        </button>
      </div>

      <div className="flex flex-1 flex-col gap-5">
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
                        title={collapsed ? label : undefined}
                        className={({ isActive }) =>
                          `flex items-center gap-3 rounded-md px-3 py-1.5 text-sm font-normal ${collapsed ? 'justify-center' : ''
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
        className={`flex items-center gap-2 ${collapsed ? 'flex-col' : 'justify-between border-t border-border pt-1.5'
          }`}
      >
        <div ref={menuRef} className={`relative ${collapsed ? '' : 'min-w-0 flex-1'}`}>
          <button
            ref={menuTriggerRef}
            type="button"
            onClick={() => setMenuOpen((prev) => !prev)}
            title={collapsed ? displayName : undefined}
            aria-label={`Account menu for ${displayName}`}
            aria-haspopup="menu"
            aria-expanded={menuOpen}
            className={`flex w-full items-center gap-2 rounded-md px-2 py-1.5 text-sm font-medium text-foreground hover:bg-muted ${collapsed ? 'justify-center' : ''}`}
          >
            <span className="flex h-8 w-8 shrink-0 items-center justify-center rounded-full bg-primary text-xs font-semibold text-primary-foreground">
              {initials || <FiUser size={14} />}
            </span>
            {
              !collapsed && (
                <>
                  <span className="min-w-0 flex-1 truncate text-left">{displayName}</span>
                  <FiChevronDown
                    size={14}
                    className={`shrink-0 transition-transform ${menuOpen ? 'rotate-180' : ''}`}
                  />
                </>
              )
            }
          </button>

          {
            menuOpen && (
              <div
                role="menu"
                aria-label="Account"
                onKeyDown={handleMenuKeyDown}
                className="absolute bottom-full left-0 z-10 mb-2 w-48 rounded-md border border-border bg-popover p-1 text-popover-foreground shadow-md"
              >
                <NavLink
                  to="/users"
                  role="menuitem"
                  onClick={() => setMenuOpen(false)}
                  className="flex w-full items-center gap-2 rounded-md px-3 py-2 text-sm text-foreground hover:bg-muted"
                >
                  <FiUser size={14} /> Users
                </NavLink>

                <NavLink
                  to="/settings"
                  role="menuitem"
                  onClick={() => setMenuOpen(false)}
                  className="flex w-full items-center gap-2 rounded-md px-3 py-2 text-sm text-foreground hover:bg-muted"
                >
                  <FiSettings size={14} /> Settings
                </NavLink>

                <hr className="my-1 border-t border-border" />

                <button
                  type="button"
                  role="menuitem"
                  onClick={handleSignOut}
                  className="flex w-full items-center gap-2 rounded-md px-3 py-2 text-sm text-foreground hover:bg-muted"
                >
                  <FiLogOut size={14} /> Sign out
                </button>
              </div>
            )
          }
        </div>
        <ThemeToggle />
      </div>
    </nav>
  );
};