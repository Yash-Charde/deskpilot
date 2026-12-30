import { NavLink, Outlet } from "react-router";
import { useAuth, roleLabels } from "../auth/authContext";

export function AppLayout() {
  const { session, logout } = useAuth();

  return (
    <div className="flex min-h-screen flex-col md:flex-row">
      <aside className="flex flex-col gap-4 border-b border-slate-200 bg-white p-4 md:w-56 md:border-r md:border-b-0">
        <p className="px-3 text-lg font-semibold text-brand-900">DeskPilot</p>

        <nav>
          <NavLink
            to="/tickets"
            className={({ isActive }) =>
              `block rounded-lg px-3 py-2 ${isActive ? "bg-brand-50 font-medium text-brand-900" : "text-slate-600 hover:bg-slate-100"}`
            }
          >
            Tickets
          </NavLink>
        </nav>

        <div className="px-3 text-sm md:mt-auto">
          <p className="font-medium">{session?.user.fullName}</p>
          <p className="text-slate-600">
            {session && roleLabels[session.user.role]}
          </p>
          <button
            onClick={logout}
            className="mt-2 text-brand-700 hover:underline"
          >
            Log out
          </button>
        </div>
      </aside>

      <main className="min-w-0 flex-1 p-6">
        <Outlet />
      </main>
    </div>
  );
}
