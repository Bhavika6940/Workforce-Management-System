import React from 'react';
import { Tabs, Tab, Box } from '@mui/material';

export interface TabItem {
  label: string;
  value: string;
  content: React.ReactNode;
}

export interface CustomTabsProps {
  tabs: TabItem[];
  defaultValue?: string;
}

const CustomTabs: React.FC<CustomTabsProps> = ({ tabs, defaultValue }) => {
  const [selectedTab, setSelectedTab] = React.useState(defaultValue || tabs[0]?.value);

  const handleChange = (_: React.SyntheticEvent, newValue: string) => {
    setSelectedTab(newValue);
  };

  return (
    <Box>
      <Tabs value={selectedTab} onChange={handleChange}>
        {tabs.map((tab) => (
          <Tab key={tab.value} label={tab.label} value={tab.value} />
        ))}
      </Tabs>
      <Box sx={{ mt: 2 }}>
        {tabs.map(
          (tab) =>
            tab.value === selectedTab && (
              <Box key={tab.value} sx={{ p: 2 }}>
                {tab.content}
              </Box>
            )
        )}
      </Box>
    </Box>
  );
};

export default CustomTabs;
