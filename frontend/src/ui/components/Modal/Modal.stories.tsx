import React, { useState } from "react";
import Modal from "./Modal";
import { Button, Box } from "@mui/material";

export default {
    title: "Components/Modal",
    component: Modal
};

const Template = (args) => {
    const [open, setOpen] = useState(args.isOpen);

    return (
        <Box>
            <Button onClick={ () => setOpen(true)}>Open Modal</Button>
            <Modal {...args} isOpen={open} onClose={() => setOpen(false)}/>
        </Box>
    );
}

export const DefaultModal = Template.bind({});
DefaultModal.args = {
    isOpen: true,
    title: "Default Modal",
    children: "This is a simple modal body text."
}

export const ModalWithFooter = Template.bind({});
ModalWithFooter.args = {
    isOpen: true,
    title: "Modal with Footer",
    children: "This modal has a footer with Save/Cancel buttons.",
    footer: (
        <Box display="flex" justifyContent="flex-end" gap={1}>
            <Button variant="outlined">Cancel</Button>
            <Button variant="contained">Save</Button> 
        </Box>
    )
};

export const ModalWithLongContent = Template.bind({});
ModalWithLongContent.args = {
    isOpen: true,
    title: "long Content Modal",
    children: (
        <div>
            {[...Array(30)].map((_, i) => (
                <p key={i}>This is line {i+1}</p>
            ))}
        </div>
    )
};

export const ClosedModal = Template.bind({});
ClosedModal.args = {
    isOpen: false,
    title: "Closed Modal",
    children: "You shouldn't see this because modal is closed."
};