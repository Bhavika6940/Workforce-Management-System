import { useEffect, useState } from "react";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import { deleteMasterCode, fetchAllMasterCodes } from "../../../application/features/masterCode/masterCodeThunk";
import DataTableGrid from "../common/dataTableGrid/DataTableGrid";
import Button from "../common/button/Button";
import Input from "../common/input/Input";
import type { GridColDef } from "@mui/x-data-grid";
import { setSearchTerm, setPageNumber } from "../../../application/features/masterCode/masterCodeSlice";
import { useNavigate } from "react-router-dom";
import type { GetAllMasterCodesDto } from "../../../domain/dto/masterCode.dto";
import { Box, Typography } from "@mui/material";
import Dialog from "../common/dialog/Dialog";
import { useAppSnackbar } from "../../../application/hooks/useAppSnackbar";

const MasterCodesList = () =>  {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();
    const { showMessage } = useAppSnackbar();
    const {masterCodes, searchTerm, sortBy, sortDirection, pageNumber, pageSize, totalCount, loading} = useAppSelector((state) =>state.masterCode);
    const [openDelete, setOpenDelete] = useState(false);
    const [selectedMasterCodeId, setSelectedMasterCodeId] = useState<number | null>(null);

    useEffect(() => {
        dispatch(fetchAllMasterCodes({ searchTerm, sortBy, sortDirection, pageNumber, pageSize }));
    }, [dispatch, searchTerm, sortBy, sortDirection,  pageNumber, pageSize]);

    const columns: GridColDef[] = [
        { field: 'id', headerName: 'ID', width: 100 },
        { field: 'codeName', headerName: 'Code Name', width: 300 },
        { field: 'codeType', headerName: 'Code Type', width: 200 },
        { field: 'displayName', headerName: 'Display Name', width: 300 },
        { field: 'sortOrder', headerName: 'Sort Order', width: 100 },
    ];

    const handlePageChange = (newPage: number) => {
        dispatch(setPageNumber(newPage));
    }

    const handleOpenDelete = async(id: number) => {
        setSelectedMasterCodeId(id);
        setOpenDelete(true);
    }

    const handleCloseDelete = () => {
        setSelectedMasterCodeId(null);
        setOpenDelete(false);
    }

    const handleConfirmDelete = async () => {
        if(!selectedMasterCodeId) return;
        const result = await dispatch(deleteMasterCode(selectedMasterCodeId)).unwrap();

        if(result.success) {
            showMessage(result.message, "success");
            dispatch(fetchAllMasterCodes({ searchTerm, sortBy, sortDirection, pageNumber, pageSize }));
        } 
        else {
            showMessage(result.message, "error");
        }
        setOpenDelete(false);
    }

    return (
    <Box sx={{ p: 1 }}>
        <Typography variant="h6" >MasterCodes</Typography>
        <Box sx={{ pt: 2, pb: 2 }}>
            <Button 
                label="Add New Master Code" 
                styleType="contained" 
                variant="primary" 
                type="button" 
                onClick={() => navigate("/mastercodes/add")}
            />
        </Box>

        <Input  
            label="Search"
            name="search"
            placeholder="Enter master code name, code type and display name"
            value={searchTerm}
            onChange={(e) => dispatch(setSearchTerm(e.target.value))}
            fullWidth
        />

        {loading && <p>Loading...</p>}
        <DataTableGrid<GetAllMasterCodesDto>
            rows={masterCodes}
            columns={columns}
            totalRows={totalCount}
            currentPage={pageNumber}
            pageSize={pageSize}
            onPageChange={handlePageChange}
            actions={(row) => (
            <>
                <Button label="View" variant="primary" styleType="text" type="button" 
                    onClick={() => navigate(`/mastercodes/view/${row.id}`)}
                />
                <Button label="Edit" variant="primary" styleType="text" type="button" 
                    onClick={() => navigate(`/mastercodes/edit/${row.id}`)}
                />
                <Button label="Delete" variant="primary" styleType="text" type="button"
                    onClick={() => handleOpenDelete(row.id)}
                />
            </>
        )} />

        <Dialog 
            open={openDelete} 
            title="Delete Master Code"
            description={"Are you sure you want to delete this master code? This action cannot be undone."}
            onClose={handleCloseDelete}
            onConfirm={handleConfirmDelete}
        />
    </Box>)

};

export default MasterCodesList;