import React from "react";
import type { Meta, StoryObj } from "@storybook/react-webpack5";
import Card from "../card/card";
import { Button } from "@mui/material";

const meta: Meta<typeof Card> = {
  title: "Components/Card",
  component: Card,
  tags: ["autodocs"],
};

export default meta;

type Story = StoryObj<typeof Card>;

export const Default: Story = {
  args: {
    title: "Sample Card Title",
    description: "This is a sample description for the reusable card component. You can use this card to display content in a visually appealing way.",
    image: "https://source.unsplash.com/random/400x200?technology",
    actions: (
      <>
        <Button size="small">Share</Button>
        <Button size="small">Learn More</Button>
      </>
    ),
  },
};
