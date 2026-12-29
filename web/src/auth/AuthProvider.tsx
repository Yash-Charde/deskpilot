import {
  useCallback,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from "react";
import { api } from "../api/client";
import { AuthContext, type Session } from "./authContext";

const STORAGE_KEY = "deskpilot.session";

function loadSession(): Session | null {
  try {
    const session = JSON.parse(
      sessionStorage.getItem(STORAGE_KEY) ?? "null",
    ) as Session | null;
    return session && new Date(session.expiresAt) > new Date() ? session : null;
  } catch {
    return null;
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>(loadSession);

  const logout = useCallback(() => {
    sessionStorage.removeItem(STORAGE_KEY);
    setSession(null);
  }, []);

  const login = useCallback(async (email: string, password: string) => {
    const newSession = await api<Session>("auth/login", {
      method: "POST",
      body: { email, password },
    });
    sessionStorage.setItem(STORAGE_KEY, JSON.stringify(newSession));
    setSession(newSession);
  }, []);

  useEffect(() => {
    if (!session) return;
    const timer = setTimeout(
      logout,
      new Date(session.expiresAt).getTime() - Date.now(),
    );
    return () => clearTimeout(timer);
  }, [session, logout]);

  const value = useMemo(
    () => ({ session, login, logout }),
    [session, login, logout],
  );

  return <AuthContext value={value}>{children}</AuthContext>;
}
