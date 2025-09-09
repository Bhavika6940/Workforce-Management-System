import React from "react";
import { Provider  } from "react-redux";
import { store } from "../../../application/store/store";
import Sidebar from "./Sidebar";
import { MemoryRouter } from "react-router-dom";

export default {
    title: "Layout/Sidebar",
    component: Sidebar
};

const Template = (args) => (
    <Provider store={store}>
        <MemoryRouter>
            <Sidebar {...args}/>
        </MemoryRouter>
    </Provider>
)

export const Expanded = Template.bind({});
Expanded.args = {};

export const Collapsed = Template.bind({});
Collapsed.args = {};