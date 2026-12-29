import { Link, useMatches } from 'react-router';
import { FiChevronRight, FiHome } from 'react-icons/fi';

type Crumb = {
  label: string;
  to: string;
};

const toCrumb = (match: { pathname: string; handle: unknown }): Crumb | null => {
  const { crumb } = (match.handle ?? {}) as { crumb?: unknown };
  return typeof crumb === 'string' ? { label: crumb, to: match.pathname } : null;
};

export const Breadcrumbs = () => {
  const crumbs = useMatches()
    .map(toCrumb)
    .filter((crumb): crumb is Crumb => crumb !== null);

  if (crumbs.length === 0) return null;

  return (
    <nav aria-label="Breadcrumb">
      <ol className="flex items-center gap-1.5 text-sm">
        <li className="flex items-center">
          <Link
            to="/dashboard"
            aria-label="Dashboard"
            className="flex items-center rounded-md p-1 text-muted-foreground hover:bg-muted hover:text-foreground"
          >
            <FiHome className="h-4 w-4" />
          </Link>
        </li>
        {
          crumbs.map(({ label, to }, index) => {
            const isLast = index === crumbs.length - 1;

            return (
              <li key={to} className="flex min-w-0 items-center gap-1.5">
                <FiChevronRight className="h-3.5 w-3.5 shrink-0 text-muted-foreground" aria-hidden="true" />
                {
                  isLast
                    ? (
                      <span aria-current="page" className="truncate font-medium text-foreground">
                        {label}
                      </span>
                    )
                    : (
                      <Link
                        to={to}
                        className="truncate rounded-md px-1 py-0.5 text-muted-foreground hover:bg-muted hover:text-foreground"
                      >
                        {label}
                      </Link>
                    )
                }
              </li>
            );
          })
        }
      </ol>
    </nav>
  );
};
