import Button from "./Button";
import type { Meta, StoryObj } from '@storybook/react-webpack5';

const meta: Meta<typeof Button> = {
  title: "Components/Button",
  component: Button,
  argTypes: {
    variant: { control: { type: "select" } },
    styleType: { control: { type: "select" } },
    size: { control: { type: "select" } },
    type: { control: { type: "select" } },
  },
};

export default meta;
type Story = StoryObj<typeof Button>;

export const Primary: Story = {
  args: {
    label: "Primary Button",
    variant: "primary",
    styleType: "contained"
  }
};

export const Secondary : Story = {
  args : {
    label: "Secondary Button",
    variant: "secondary",
    styleType: "contained"
  }
};

export const Danger : Story = {
  args : {
    label: "Danger Button",
    variant: "danger",
    styleType: "contained"
  }
};