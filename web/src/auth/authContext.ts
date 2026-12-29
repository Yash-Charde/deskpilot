import { createContext, useContext } from "react";

export type Role = "Customer" | "Agent" | "TeamLead" | "Admin";

export const roleLabels: Record<Role, string> = {
  Customer: "Customer",
  Agent: "Agent",
  TeamLead: "Team Lead",
  Admin: "Admin",
};

export interface User {
  id: string;
  email: string;
  fullName: string;
  role: Role;
}

export interface Session {
  token: string;
  expiresAt: string;
  user: User;
}

export interface AuthContextValue {
  session: Session | null;
  login: (email: string, password: string) => Promise<void>;
  logout: () => void;
}

export const AuthContext = createContext<AuthContextValue | null>(null);

export function useAuth() {
  const value = useContext(AuthContext);
  if (!value) throw new Error("useAuth must be used inside AuthProvider");
  return value;
}
