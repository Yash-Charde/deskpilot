import { ChoiceGroup } from "../components/ChoiceGroup";
import {
  themeLabels,
  pageSizeLabels,
  useSettings,
} from "../settings/settingsContext";

export function SettingsPage() {
  const { theme, setTheme, pageSize, setPageSize } = useSettings();

  return (
    <div className="max-w-2xl space-y-4">
      <h1 className="text-2xl font-semibold">Settings</h1>
      <ChoiceGroup
        title="Theme"
        hint="System follows the setting of your computer or phone."
        labels={themeLabels}
        value={theme}
        onChange={setTheme}
      />
      <ChoiceGroup
        title="Tickets per page"
        hint="How many tickets the list shows at once."
        labels={pageSizeLabels}
        value={pageSize}
        onChange={setPageSize}
      />
    </div>
  );
}
