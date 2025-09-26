import type { Meta, StoryObj } from '@storybook/react-webpack5';
import CustomTabs, { type CustomTabsProps } from '../customTabs/customTabs';

const meta: Meta<CustomTabsProps> = {
  title: 'Components/CustomTabs',
  component: CustomTabs,
  tags: ['autodocs'],
};

export default meta;
type Story = StoryObj<CustomTabsProps>;

export const BasicTabs: Story = {
  args: {
    defaultValue: 'tab1',
    tabs: [
      {
        label: 'Tab One',
        value: 'tab1',
        content: <div>This is content for Tab One</div>,
      },
      {
        label: 'Tab Two',
        value: 'tab2',
        content: <div>This is content for Tab Two</div>,
      },
      {
        label: 'Tab Three',
        value: 'tab3',
        content: <div>This is content for Tab Three</div>,
      },
    ],
  },
};
