import type { Meta, StoryObj } from '@storybook/react-webpack5';
import { Provider } from 'react-redux';
import { configureStore } from '@reduxjs/toolkit';
import Sidebar from './Sidebar';
import { MemoryRouter } from 'react-router-dom';
import menuReducer from '../../../../application/features/menu/menuSlice'; 

const meta: Meta<typeof Sidebar> = {
  title: 'Layout/Sidebar',
  component: Sidebar,
};

export default meta;

type Story = StoryObj<typeof Sidebar>;

const createMockStore = () =>
  configureStore({
    reducer: {
      menu: menuReducer,
    },
    preloadedState: {
      menu: {
        menus: [
          { id: 1, title: 'Dashboard', route: '/dashboard' },
          { id: 2, title: 'Home', route: '/home' },
          { id: 3, title: 'Users', route: '/users' },
        ],
        isCollapsed: false,
        loading: false,
        error: false,
        message: null
      },
    },
  });

const Template = () => (
  <Provider store={createMockStore()}>
    <MemoryRouter>
      <Sidebar open={false} onClose={function (): void {
        throw new Error('Function not implemented.');
      } } />
    </MemoryRouter>
  </Provider>
);

export const Expanded: Story = {
  render: () => <Template />,
};

export const Collapsed: Story = {
  render: () => (
    <Provider store={createMockStore()}>
      <MemoryRouter>
        <Sidebar open={false} onClose={function (): void {
          throw new Error('Function not implemented.');
        } } />
      </MemoryRouter>
    </Provider>
  ),
};
