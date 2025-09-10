import React from "react";
import { Pagination as MuiPagination } from "@mui/material";
import PropTypes from "prop-types"; 

const Pagination = ({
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

Pagination.propTypes = {
    totalPages: PropTypes.number.isRequired,
    currentPage: PropTypes.number.isRequired,
    onPageChange: PropTypes.func.isRequired,
    showFirstLast: PropTypes.bool,
    showPrevNext: PropTypes.bool
};

export default Pagination;