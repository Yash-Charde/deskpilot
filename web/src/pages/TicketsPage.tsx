import { useAuth } from "../auth/authContext";

export function TicketsPage() {
  const { session } = useAuth();

  return (
    <>
      <h1 className="text-2xl font-semibold">Tickets</h1>
      <p className="mt-2 text-slate-600">
        Welcome, {session?.user.fullName}. Your tickets will appear here.
      </p>
    </>
  );
}
