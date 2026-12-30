import { useState, useCallback, useEffect } from "react";
import { Link, NavLink } from "react-router";
import { MenuIcon, TicketIcon, SettingsIcon } from "./icons";
import { MenuLabel } from "./MenuLabel";
import { ProfileMenu } from "./ProfileMenu";

const storageKey = "deskpilot.smallMenu";

const isMac = navigator.userAgent.includes("Mac");

function menuItemStyle({ isActive }: { isActive: boolean }) {
  return `group relative flex items-center gap-3 rounded-lg p-2.5 ${isActive ? "bg-accent-soft font-medium text-accent-ink" : "text-muted hover:bg-subtle"}`;
}

export function SideMenu() {
  const [small, setSmall] = useState(
    () => localStorage.getItem(storageKey) === "true",
  );

  const toggle = useCallback(() => setSmall((current) => !current), []);

  useEffect(() => {
    localStorage.setItem(storageKey, String(small));
  }, [small]);

  useEffect(() => {
    function handleKey(event: KeyboardEvent) {
      const mainKey = isMac ? event.metaKey : event.ctrlKey;
      if (mainKey && event.shiftKey && event.key.toLowerCase() === "s") {
        event.preventDefault();
        toggle();
      }
    }

    window.addEventListener("keydown", handleKey);

    return () => window.removeEventListener("keydown", handleKey);
  }, [toggle]);

  return (
    <aside
      className={`z-10 flex shrink-0 items-center gap-2 border-b border-line bg-surface p-3 md:flex-col md:items-stretch md:border-r md:border-b-0 ${small ? "md:w-16" : "md:w-56"}`}
    >
      <div className="flex items-center justify-between gap-2">
        <Link
          to="/tickets"
          className={`flex items-center gap-3 rounded-lg p-1 text-lg font-semibold text-accent-ink ${small ? "md:hidden" : ""}`}
        >
          <img src="/favicon.svg" alt="" className="size-8" />
          DeskPilot
        </Link>
        <button
          onClick={toggle}
          aria-expanded={!small}
          className="group relative hidden size-10 items-center justify-center rounded-lg text-muted hover:bg-subtle md:flex"
        >
          {small && (
            <img
              src="/favicon.svg"
              alt=""
              className="size-8 group-hover:hidden group-focus-visible:hidden"
            />
          )}
          <span
            className={
              small ? "hidden group-hover:block group-focus-visible:block" : ""
            }
          >
            <MenuIcon />
          </span>
          <MenuLabel small>
            Toggle sidebar
            <kbd className="ml-2 font-sans opacity-70">
              {isMac ? "Cmd+Shift+S" : "Ctrl+Shift+S"}
            </kbd>
          </MenuLabel>
        </button>
      </div>

      <nav className="md:mt-2">
        <NavLink to="/tickets" className={menuItemStyle}>
          <TicketIcon />
          <MenuLabel small={small}>Tickets</MenuLabel>
        </NavLink>
      </nav>

      <div className="ml-auto space-y-1 md:mt-auto md:ml-0">
        <NavLink
          to="/settings"
          className={(state) => `max-md:hidden ${menuItemStyle(state)}`}
        >
          <SettingsIcon />
          <MenuLabel small={small}>Settings</MenuLabel>
        </NavLink>
        <ProfileMenu small={small} />
      </div>
    </aside>
  );
}
