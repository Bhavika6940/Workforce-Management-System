import React, {useState} from "react";
import Pagination from "./Pagination";

export default {
    title: "Components/Pagination",
    component: Pagination
};

const Template = (args) => {
     const [page, setPage] = useState(args.currentPage);
     return (
     <Pagination 
        {...args}
        currentPage={page}
        onPageChange={(newPage) => setPage(newPage)}
     />
    ); 
};

export const Default = Template.bind({});
Default.args = {
    totalPages: 10,
    currentPage: 1,
    showFirstLast: true,
    showPrevNext: true, 
}

export const MiddlePage = Template.bind({});
MiddlePage.args = {
    totalPages: 10,
    currentPage: 5,
    showFirstLast: true,
    showPrevNext: true
}

export const FewPages = Template.bind({});
FewPages.args = {
    totalPages: 3,
    currentPage: 1,
    showFirstLast: true,
    showPrevNext: true
}

export const WithoutFirstLastPrevNext = Template.bind({});
WithoutFirstLastPrevNext.args = {
    totalPages: 10,
    currentPage: 5,
    showFirstLast: false,
    showPrevNext: false
}