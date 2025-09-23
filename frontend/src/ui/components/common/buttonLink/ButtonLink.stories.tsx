import React from "react";
import type { Meta, StoryObj } from "@storybook/react-webpack5";
import ButtonLink, { type ButtonLinkProps } from "../buttonLink/ButtonLink";

const meta: Meta<ButtonLinkProps> = {
  title: "Components/ButtonLink",
  component: ButtonLink,
  tags: ["autodocs"],
  argTypes: {
    label: { control: "text" },
    variant: {
      control: "select",
      options: ["body1", "body2", "inherit"],
    },
    underline: {
      control: "select",
      options: ["none", "hover", "always"],
    },
    onClick: { action: "clicked" },
  },
};

export default meta;
type Story = StoryObj<ButtonLinkProps>;

export const Default: Story = {
  args: {
    label: "Click Me",
    variant: "body2",
    underline: "hover",
    onClick: () => console.log("ButtonLink clicked"),
  },
};

export const BoldPrimary: Story = {
  args: {
    label: "View Details",
    variant: "body1",
    underline: "always",
    sx: { color: "primary.main", fontWeight: "bold" },
    onClick: () => alert("Viewing details..."),
  },
};
