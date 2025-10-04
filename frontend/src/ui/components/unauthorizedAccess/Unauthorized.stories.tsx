import type { Meta, StoryObj } from '@storybook/react-webpack5';
import UnauthorizedAccess from "../unauthorizedAccess/Unauthorized";
import { MemoryRouter } from 'react-router-dom';

const meta: Meta<typeof UnauthorizedAccess> = {
  title: 'Pages/UnauthorizedAccess',
  component: UnauthorizedAccess,
  decorators: [(Story) => <MemoryRouter><Story /></MemoryRouter>],
};

export default meta;
type Story = StoryObj<typeof UnauthorizedAccess>;

export const Default: Story = {};
