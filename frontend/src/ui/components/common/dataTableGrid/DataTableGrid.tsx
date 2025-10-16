import React, { useState } from "react";
import { DataGrid, type GridColDef } from '@mui/x-data-grid';
import Pagination from "../pagination/Pagination";
import { Box } from "@mui/material";

interface DataTableGridProps<T>
{
    rows: T[];
    columns: GridColDef[];
    totalRows: number;
    currentPage: number;
    pageSize: number;
    onPageChange: (page: number) => void;
    actions?: (row: T) => React.ReactNode;
    actionWidth?: number; 
}

const DataTableGrid = <T extends { id: string | number}>({
    rows,
    columns,
    totalRows,
    currentPage = 1,
    pageSize = 10,
    onPageChange,
    actions,
    actionWidth
} : DataTableGridProps<T>) => {

    //dataGridId - Data Grid ID (Show ID's on grid as incremented numbers ID/Sr.No Column)
    //id - Data Grid ID (Shows the api id fields 1st ID/Sr.No Column) 
    //Change on list page instead field: 'dataGridId' to field: 'id' if needed
    const numberedRows = rows.map((row, index) => ({
        dataGridId: currentPage === 1 ? (index + 1) : ((index + 1) + ((currentPage - 1) * 10)),
        ...row
    }))

    const actionCoumn : GridColDef = {
        field: "actions",
        headerName: "Actions",
        sortable: false,
        filterable: false,
        minWidth: actionWidth ?? 250,
        renderCell: (params) => actions ? actions(params.row) : null
    };

    const [paginationModel, setPaginationModel] = useState({
        page: 0,
        pageSize: 10
    });

    return (
        <Box sx={{ width: "100%", height: { xs:'auto', md: 350 } }}>
            <DataGrid 
                rows={numberedRows}
                getRowId={(row) => row.dataGridId ?? row.id}
                columns={[...columns, actionCoumn]}
                pagination
                paginationMode="server"
                rowCount={totalRows}
                paginationModel={paginationModel}
                onPaginationModelChange={setPaginationModel}
                hideFooter
            />
        
        { /* pagination component */ }
        {   
            <Box mt={1} display="flex" justifyContent="center">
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