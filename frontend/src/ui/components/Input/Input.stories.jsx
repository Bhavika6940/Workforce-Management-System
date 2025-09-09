import React, { useState } from 'react';
import Input from './Input';

export default {
  title: 'Components/Input',
  component: Input,
  // argTypes: {
  //    variant : { 
  //     control: {type : "select"}    
  //   }
  // }
};

export const DefaultTextInput = () => {
  const [value, setValue] = useState('');
  return <Input label="Name" value={value} onChange={(e) => setValue(e.target.value)} />;
};

export const EmailInputWithPlaceholder = () => {
  const [value, setValue] = useState('');
  return (
    <Input
      label="Email"
      type="email"
      variant="outlined"
      placeholder="Enter your email"
      value={value}
      onChange={(e) => setValue(e.target.value)}
    />
  );
};

export const PasswordInput = () => {
  const [value, setValue] = useState('');
  return (
    <Input
      label="Password"
      type="password"
      variant="outlined"
      value={value}
      onChange={(e) => setValue(e.target.value)}
    />
  );
};

export const InputWithErrorMessage = () => {
  const [value, setValue] = useState('');
  return (
    <Input
      label="Username"
      variant="outlined"
      value={value}
      onChange={(e) => setValue(e.target.value)}
      error="Username is required"
    />
  );
};

export const DisabledInput = () => (
  <Input label="Disabled Field" variant="outlined" value="Can't edit this" disabled onChange={() => {}} />
);

export const RequiredField = () => {
  const [value, setValue] = useState('');
  return (
    <Input
      label="Required Field"
      value={value}
      variant="outlined"
      onChange={(e) => setValue(e.target.value)}
      required
    />
  );
};