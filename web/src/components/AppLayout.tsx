import { Outlet } from "react-router";
import { SideMenu } from "./SideMenu";

export function AppLayout() {
  return (
    <div className="flex h-dvh flex-col md:flex-row">
      <SideMenu />
      <main className="min-h-0 min-w-0 flex-1 overflow-y-auto p-6">
        <Outlet />
      </main>
    </div>
  );
}
