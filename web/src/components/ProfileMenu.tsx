import { startTransition } from "react";
import { Link, useNavigate } from "react-router";
import { roleLabels, useAuth } from "../auth/authContext";
import { LogoutIcon, SettingsIcon } from "./icons";
import { initials } from "./initials";
import { MenuLabel } from "./MenuLabel";

export function ProfileMenu({ small }: { small: boolean }) {
  const { session, logout } = useAuth();
  const navigate = useNavigate();

  if (!session) return null;
  const { fullName, email, role } = session.user;

  function handleLogout() {
    navigate("/tickets");
    startTransition(logout);
  }

  return (
    <>
      <button
        popoverTarget="profile-menu"
        className="group relative flex items-center gap-3 rounded-lg p-2 hover:bg-subtle md:w-full"
      >
        <span
          aria-hidden="true"
          className="flex size-8 shrink-0 items-center justify-center rounded-full bg-brand-600 text-xs font-medium text-white"
        >
          {initials(fullName)}
        </span>
        <MenuLabel small={small}>
          <span className="max-md:sr-only">
            <span className="block truncate text-sm font-medium">
              {fullName}
            </span>
            <span className="block text-xs opacity-75">{roleLabels[role]}</span>
          </span>
        </MenuLabel>
      </button>

      <div
        id="profile-menu"
        popover="auto"
        className="fixed inset-auto top-16 right-3 m-0 w-64 rounded-xl border border-line bg-surface p-2 text-ink shadow-lg md:top-auto md:right-auto md:bottom-20 md:left-3"
      >
        <div className="border-b border-line px-3 pt-1 pb-3 text-sm">
          <p className="truncate font-medium">{fullName}</p>
          <p className="text-muted">{roleLabels[role]}</p>
          <p className="truncate text-muted">{email}</p>
        </div>
        <Link
          to="/settings"
          onClick={(event) =>
            event.currentTarget.closest<HTMLElement>("[popover]")?.hidePopover()
          }
          className="mt-2 flex items-center gap-3 rounded-lg px-3 py-2 hover:bg-subtle"
        >
          <SettingsIcon />
          Settings
        </Link>
        <button
          onClick={handleLogout}
          className="flex w-full items-center gap-3 rounded-lg px-3 py-2 hover:bg-subtle"
        >
          <LogoutIcon />
          Log out
        </button>
      </div>
    </>
  );
}
