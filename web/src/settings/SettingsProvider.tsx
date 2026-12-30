import { useEffect, useMemo, type ReactNode } from "react";
import {
  SettingsContext,
  themeLabels,
  pageSizeLabels,
  type Theme,
  type PageSize,
} from "./settingsContext";
import { useStoredChoice } from "./useStoredChoice";

export function SettingsProvider({ children }: { children: ReactNode }) {
  const [theme, setTheme] = useStoredChoice<Theme>(
    "deskpilot.theme",
    themeLabels,
    "system",
  );

  const [pageSize, setPageSize] = useStoredChoice<PageSize>(
    "deskpilot.pageSize",
    pageSizeLabels,
    "20",
  );

  useEffect(() => {
    document.documentElement.dataset.theme = theme;
  }, [theme]);

  const value = useMemo(
    () => ({ theme, setTheme, pageSize, setPageSize }),
    [theme, setTheme, pageSize, setPageSize],
  );

  return <SettingsContext value={value}>{children}</SettingsContext>;
}
