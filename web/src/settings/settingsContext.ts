import { createContext, useContext } from "react";

export const themeLabels = { light: "Light", dark: "Dark", system: "System" };
export type Theme = keyof typeof themeLabels;

export const pageSizeLabels = { "20": "20", "50": "50", "100": "100" };
export type PageSize = keyof typeof pageSizeLabels;

interface Settings {
  theme: Theme;
  setTheme: (theme: Theme) => void;
  pageSize: PageSize;
  setPageSize: (pageSize: PageSize) => void;
}

export const SettingsContext = createContext<Settings | null>(null);

export function useSettings() {
  const settings = useContext(SettingsContext);
  if (!settings) throw new Error("useSettings needs a SettingsProvider");
  return settings;
}
