import React from "react";
import { Provider  } from "react-redux";
import { store } from "../../../application/store/store";
import Navbar from "./Navbar";


export default {
    title: "Layout/Navbar",
    component: Navbar
};

const Template = (args) => (
    <Provider store={store}>
        <Navbar {...args}/>
    </Provider>
);

export const AdminNavbar = Template.bind({});
AdminNavbar.args = {
    user: { username: "Admin", role: "Admin" }
};


export const UserNavbar = Template.bind({});
UserNavbar.args = {
    user: { username: "NormalUser", role: "user" }
};