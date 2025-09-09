import React from "react";
import Button from "./Button"

export default {
  title: "Components/Button",
  component: Button,
  argTypes: {
     variant : { 
      control: {type : "select"}    
    },
    styleType : { 
      control: {type : "select"}    
    },
    size : { 
      control: {type : "select"}    
    }
  }
}

const Template = (args) => <Button {...args}/>;

export const Primary = Template.bind({});
Primary.args = {
  label: "Primary Button",
  variant: "primary",
  styleType: "contained"
};

export const Secondary = Template.bind({});
Secondary.args = {
  label: "Secondary Button",
  variant: "secondary",
  styleType: "contained"
};

export const Danger = Template.bind({});
Danger.args = {
  label: "Danger Button",
  variant: "danger",
  styleType: "contained"
};

export const Disabled = Template.bind({});
Disabled.args = {
  label: "Disabled Button",
  variant: "disabled",
  styleType: "contained",
  disabled: true
};
