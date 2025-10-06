import { useEffect, useState } from "react";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import DataTableGrid from "../common/dataTableGrid/DataTableGrid";
import Button from "../common/button/Button";
import Input from "../common/input/Input";
import type { GridColDef } from "@mui/x-data-grid";
import { setSearchTerm, setPageNumber } from "../../../application/features/masterCode/masterCodeSlice";
import { useNavigate } from "react-router-dom";
import type { GetAllMasterCodesDto } from "../../../domain/dto/masterCode.dto";
import { Box, Grid, Typography } from "@mui/material";
import Dialog from "../common/dialog/Dialog";
import { useAppSnackbar } from "../../../application/hooks/useAppSnackbar";
import { useMasterCodeActions } from "../../../application/hooks/masterCode";
import { useAuthorization } from "../../../application/hooks/useAuthorization";
import { PERMISSIONSCONSTANT } from "../../../domain/shared/constants";

const MasterCodesList = () =>  {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();
    const { showMessage } = useAppSnackbar();
    const { fetchAllFilterMasterCodes, deleteMasterCode } = useMasterCodeActions();
    const { hasPermissions } = useAuthorization();
    const {masterCodes, searchTerm, sortBy, sortDirection, pageNumber, pageSize, totalCount, loading} = useAppSelector((state) =>state.masterCode);
    const [openDelete, setOpenDelete] = useState(false);
    const [selectedMasterCodeId, setSelectedMasterCodeId] = useState<number | null>(null);

    useEffect(() => {
        fetchAllFilterMasterCodes({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
    }, [dispatch, fetchAllFilterMasterCodes, searchTerm, sortBy, sortDirection,  pageNumber, pageSize]);

    //Data Grid Columns (Show ID's on grid as incremented numbers) 
    const numberedRows = masterCodes.map((row, index) => ({
        dataGridId: index + 1,
        ...row
    }))

    const columns: GridColDef[] = [
        { field: 'dataGridId', headerName: 'Sr No.', width: 75 },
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
        const result = await deleteMasterCode(selectedMasterCodeId);

        if(result.success) {
            showMessage(result.message, "success");
            fetchAllFilterMasterCodes({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
        } 
        else {
            showMessage(result.message, "error");
        }
        setOpenDelete(false);
    }

    return (
    <Box sx={{ px: 2, py: 1 }}>
         <Grid container sx={{ py: 1 }}>
            <Grid size={{ xs: 12, md: 6 }}>
                <Typography variant="h6" >Master Codes</Typography>
            </Grid>
            {hasPermissions(PERMISSIONSCONSTANT.MASTERCODE.CREATE) &&
                <Grid size={{ xs: 12, md: 6 }} className="textAlignResponsive">
                    <Button 
                        label="Add New" 
                        styleType="contained" 
                        variant="primary" 
                        type="button" 
                        onClick={() => navigate("/mastercodes/add")}
                    />
                </Grid>
            }
        </Grid>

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
            rows={numberedRows}
            columns={columns}
            totalRows={totalCount}
            currentPage={pageNumber}
            pageSize={pageSize}
            onPageChange={handlePageChange}
            actions={(row) => (
            <>
                {hasPermissions(PERMISSIONSCONSTANT.MASTERCODE.VIEW) &&
                    <Button 
                        label="View" 
                        variant="primary" 
                        styleType="text" 
                        type="button" 
                        onClick={() => navigate(`/mastercodes/view/${row.id}`)}
                    />
                }
                {hasPermissions(PERMISSIONSCONSTANT.MASTERCODE.UPDATE) &&
                    <Button 
                        label="Edit" 
                        variant="primary" 
                        styleType="text" 
                        type="button" 
                        onClick={() => navigate(`/mastercodes/edit/${row.id}`)}
                    />
                    }
                {hasPermissions(PERMISSIONSCONSTANT.MASTERCODE.DELETE) &&
                    <Button 
                        label="Delete" 
                        variant="primary" 
                        styleType="text" 
                        type="button"
                        onClick={() => handleOpenDelete(row.id)}
                    />
                }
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