import React from 'react';
import type { Meta, StoryObj } from '@storybook/react-webpack5';
import IconButton, { type IconButtonProps } from '../iconButton/iconButton';

const meta: Meta<IconButtonProps> = {
  title: 'Components/IconButton',
  component: IconButton,
  tags: ['autodocs'],
  argTypes: {
    iconName: {
      control: 'select',
      options: ['Delete', 'Edit', 'Home', 'Search', 'Settings'],
    },
    fontSize: {
      control: 'select',
      options: ['inherit', 'small', 'medium', 'large'],
    },
  },
};

export default meta;
type Story = StoryObj<IconButtonProps>;

export const DeleteIcon: Story = {
  args: {
    iconName: 'Delete',
    fontSize: 'medium',
  },
};

export const EditIcon: Story = {
  args: {
    iconName: 'Edit',
    fontSize: 'medium',
  },
};

export const HomeIcon: Story = {
  args: {
    iconName: 'Home',
    fontSize: 'medium',
  },
};

export const SearchIcon: Story = {
  args: {
    iconName: 'Search',
    fontSize: 'medium',
  },
};

export const SettingsIcon: Story = {
  args: {
    iconName: 'Settings',
    fontSize: 'medium',
  },
};