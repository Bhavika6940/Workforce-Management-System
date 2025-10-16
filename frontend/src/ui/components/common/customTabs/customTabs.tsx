import React from 'react';
import { Tabs, Tab, Box } from '@mui/material';

export interface TabItem {
  label: string;
  value: string;
  content: React.ReactNode;
  disabled?: boolean;
}

export interface CustomTabsProps {
  tabs: TabItem[];
  defaultValue?: string;
  activeTab?: string; // externally controlled tab
  onTabChange?: (value: string) => void; // callback for tab change
}

const CustomTabs: React.FC<CustomTabsProps> = ({
  tabs,
  defaultValue,
  activeTab,
  onTabChange,
}) => {
  const isControlled = activeTab !== undefined;
  const [internalTab, setInternalTab] = React.useState(defaultValue || tabs[0]?.value);

  const selectedTab = isControlled ? activeTab : internalTab;

  const handleChange = (_: React.SyntheticEvent, newValue: string) => {
    if (!isControlled) {
      setInternalTab(newValue);
    }
    onTabChange?.(newValue); // ✅ notify parent
  };

  return (
    <Box>
      <Tabs value={selectedTab} onChange={handleChange}>
        {tabs.map((tab) => (
          <Tab
            key={tab.value}
            label={tab.label}
            value={tab.value}
            disabled={tab.disabled ?? false}
          />
        ))}
      </Tabs>
      <Box sx={{ mt: 2 }}>
        {tabs.map(
          (tab) =>
            tab.value === selectedTab && (
              <Box key={tab.value} sx={{ px: 2 }}>
                {tab.content}
              </Box>
            )
        )}
      </Box>
    </Box>
  );
};

export default CustomTabs;
