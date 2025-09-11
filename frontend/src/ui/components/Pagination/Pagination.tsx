import React from "react";
import { Pagination as MuiPagination } from "@mui/material";

interface PaginationProps {
    totalPages: number;
    currentPage: number;
    onPageChange: (page: number) => void,
    showFirstLast: boolean;
    showPrevNext: boolean;
}

const Pagination : React.FC<PaginationProps> = ({
    totalPages,
    currentPage,
    onPageChange,
    showFirstLast = true,
    showPrevNext = true,
}) => {
    return (
        <MuiPagination 
            count={totalPages}
            page={currentPage}
            onChange={(_, page) => onPageChange(page)}
            showFirstButton={showFirstLast}
            showLastButton={showFirstLast}
            siblingCount={1}
            boundaryCount={1}
            hidePrevButton={!showPrevNext}
            hideNextButton={!showPrevNext} 
        />
    );
}

export default Pagination;