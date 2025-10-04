import type { Meta, StoryObj } from '@storybook/react-webpack5';
import CustomError from "../errors/CustomError";
import { MemoryRouter } from 'react-router-dom';

const meta: Meta<typeof CustomError> = {
  title: 'Pages/ErrorPage',
  component: CustomError,
  decorators: [(Story) => <MemoryRouter><Story /></MemoryRouter>],
};

export default meta;
type Story = StoryObj<typeof CustomError>;

export const Default: Story = {};