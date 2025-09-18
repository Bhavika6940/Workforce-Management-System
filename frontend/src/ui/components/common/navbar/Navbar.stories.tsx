import type { Meta, StoryObj } from '@storybook/react-webpack5';
import { Provider } from 'react-redux';
import { configureStore } from '@reduxjs/toolkit';
import { MemoryRouter } from 'react-router-dom';
import Navbar from './Navbar';
import authReducer from '../../../../application/features/auth/authSlice';
import { useState } from 'react';

const meta: Meta<typeof Navbar> = {
  title: 'Layout/Navbar',
  component: Navbar,
};

export default meta;

type Story = StoryObj<typeof Navbar>;

  const [open, setOpen] = useState(false);
  const handleToggleDrawer = () => {
      setOpen((prev) => !prev);
  };

const createMockStore = (user: { username: string; role: string; profilePictureUrl: string }) =>
  configureStore({
    reducer: { auth: authReducer },
    preloadedState: {
      auth: {
        user,
        accessToken: null,
        refreshToken: null,
        success: true,
        message: null,
        loading: false,
        error: false,
      },
    },
});

const withProviders = (user: { username: string; role: string; profilePictureUrl: string }) => (
  <Provider store={createMockStore(user)}>
    <MemoryRouter>
      <Navbar onToggleDrawer={handleToggleDrawer} />
    </MemoryRouter>
  </Provider>
);

export const AdminNavbar: Story = {
  render: () =>
    withProviders({
      username: 'Admin',
      role: 'Admin',
      profilePictureUrl: '',
    }),
};

export const UserNavbar: Story = {
  render: () =>
    withProviders({
      username: 'NormalUser',
      role: 'user',
      profilePictureUrl: '',
    }),
};
