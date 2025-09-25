import type { Meta, StoryObj } from "@storybook/react-webpack5";
import CircularLoader from "./CircularLoader";

const meta: Meta<typeof CircularLoader> = {
  title: "Components/CircularLoader",
  component: CircularLoader,
  tags: ["autodocs"],
  argTypes: {
    size: { control: "number" },
    thickness: { control: "number" },
    color: {
      control: "select",
      options: ["primary", "secondary", "inherit"],
    },
    centered: { control: "boolean" },
  },
};

export default meta;
type Story = StoryObj<typeof CircularLoader>;

export const Default: Story = {
  args: {
    size: 40,
    thickness: 4,
    color: "primary",
    centered: true,
  },
};

export const LargeSecondary: Story = {
  args: {
    size: 60,
    thickness: 5,
    color: "secondary",
    centered: true,
  },
};

export const InlineLoader: Story = {
  args: {
    size: 30,
    thickness: 3,
    color: "inherit",
    centered: false,
  },
};
