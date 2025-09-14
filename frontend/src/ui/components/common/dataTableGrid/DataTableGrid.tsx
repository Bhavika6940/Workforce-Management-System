import React, { useState } from "react";
import { DataGrid, type GridColDef, type GridRenderCellParams } from '@mui/x-data-grid';
import Pagination from "../pagination/Pagination";
import { Box } from "@mui/material";
import Input from "../input/Input";

interface DataTableGridProps<T>
{
    rows: T[];
    columns: GridColDef[];
    totalRows: number;
    currentPage: number;
    pageSize: number;
    onPageChange: (page: number) => void;
    actions?: (row: T) => React.ReactNode;
}

const DataTableGrid = <T extends { id: string | number}>({
    rows,
    columns,
    totalRows,
    currentPage = 1,
    pageSize = 10,
    onPageChange,
    actions,
} : DataTableGridProps<T>) => {

    const actionCoumn : GridColDef = {
        field: "actions",
        headerName: "Actions",
        sortable: false,
        filterable: false,
        width: 250,
        renderCell: (params) => actions ? actions(params.row) : null
    };

    const [paginationModel, setPaginationModel] = useState({
        page: 0,
        pageSize: 10
    });

    return (
        <Box style={{ width: "100%" }}>
            <DataGrid 
                rows={rows}
                columns={[...columns, actionCoumn]}
                autoHeight
                pagination
                paginationMode="server"
                rowCount={totalRows}
                paginationModel={paginationModel}
                onPaginationModelChange={setPaginationModel}
                hideFooter
            />
        

        { /* pagination component */ }
        {   
            <Box mt={2} display="flex" justifyContent="center">
                <Pagination 
                    totalPages={Math.ceil(totalRows/pageSize)}
                    currentPage={currentPage}
                    onPageChange={onPageChange}
                    showFirstLast
                    showPrevNext
                />
            </Box>
        }
        </Box>
    )
};

export default DataTableGrid;