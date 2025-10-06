import { useEffect, useState } from "react";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import DataTableGrid from "../common/dataTableGrid/DataTableGrid";
import Button from "../common/button/Button";
import Input from "../common/input/Input";
import type { GridColDef } from "@mui/x-data-grid";
import { setSearchTerm, setPageNumber } from "../../../application/features/user/userSlice";
import { useNavigate } from "react-router-dom";
import type { GetAllFilterUsersDto } from "../../../domain/dto/user.dto";
import { Box, Grid, Typography } from "@mui/material";
import Dialog from "../common/dialog/Dialog";
import { useAppSnackbar } from "../../../application/hooks/useAppSnackbar";
import { useUserActions } from "../../../application/hooks/user";
import { useAuthorization } from "../../../application/hooks/useAuthorization";
import { PERMISSIONSCONSTANT } from "../../../domain/shared/constants";

const UsersList = () =>  {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();
    const { showMessage } = useAppSnackbar();
    const { hasPermissions } = useAuthorization();
    const { deleteUser, fetchAllFilterUsers }  = useUserActions();
    const {users, searchTerm, sortBy, sortDirection, pageNumber, pageSize, totalCount, loading} = useAppSelector((state) =>state.user);
    const [openDelete, setOpenDelete] = useState(false);
    const [selectedUserId, setSelectedUserId] = useState<number | null>(null);

    //Data Grid Columns (Show ID's on grid as incremented numbers) 
    const numberedRows = users.map((row, index) => ({
        dataGridId: index + 1,
        ...row
    }))

    const columns: GridColDef[] = [
        { field: 'dataGridId', headerName: 'Sr No.', width: 75 },
        { field: 'username', headerName: 'Username', width: 200 },
        { field: 'firstName', headerName: 'First Name', width: 200 },
        { field: 'lastName', headerName: 'Last Name', width: 200 },
        { field: 'password', headerName: 'Password', width: 200 },
        { field: 'email', headerName: 'Email', width: 200 },
        { field: 'roleNames', headerName: 'Roles', width: 200 },
    ];

    const handlePageChange = (newPage: number) => {
        dispatch(setPageNumber(newPage));
    }

    const handleOpenDelete = async(id: number) => {
        setSelectedUserId(id);
        setOpenDelete(true);
    }

    const handleCloseDelete = () => {
        setSelectedUserId(null);
        setOpenDelete(false);
    }

    const handleConfirmDelete = async () => {
        if(!selectedUserId) return;
        const result = await deleteUser(selectedUserId);

        if(result.success) {
            showMessage(result.message, "success");
            fetchAllFilterUsers({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
        } 
        else {
            showMessage(result.message, "error");
        }
        setOpenDelete(false);
    }

    useEffect(() => {
       fetchAllFilterUsers({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
    }, [dispatch, fetchAllFilterUsers, searchTerm, sortBy, sortDirection,  pageNumber, pageSize]);

    return (
    <Box sx={{ px: 2, py: 1 }}>
        <Grid container sx={{ py: 1 }}>
            <Grid size={{ xs: 12, md: 6 }}>
                <Typography variant="h6" >Users</Typography>
            </Grid>
            {hasPermissions(PERMISSIONSCONSTANT.USER.CREATE) &&
                <Grid size={{ xs: 12, md: 6 }} className="textAlignResponsive">
                    <Button 
                        label="Add New" 
                        styleType="contained" 
                        variant="primary" 
                        type="button" 
                        onClick={() => navigate("/users/add")}
                    />
                </Grid>
            }
        </Grid>

        <Input  
            label="Search"
            name="search"
            placeholder="Enter first name, last name or email"
            value={searchTerm}
            onChange={(e) => dispatch(setSearchTerm(e.target.value))}
            fullWidth
        />

        {loading && <p>Loading...</p>}
        <DataTableGrid<GetAllFilterUsersDto>
            rows={numberedRows}
            columns={columns}
            totalRows={totalCount}
            currentPage={pageNumber}
            pageSize={pageSize}
            onPageChange={handlePageChange}
            actions={(row) => (
            <>
                {hasPermissions(PERMISSIONSCONSTANT.USER.VIEW) &&
                    <Button 
                        label="View" 
                        variant="primary" 
                        styleType="text" 
                        type="button" 
                        onClick={() => navigate(`/users/view/${row.id}`)}
                    />
                }
                {hasPermissions(PERMISSIONSCONSTANT.USER.EDIT) &&
                    <Button 
                        label="Edit" 
                        variant="primary" 
                        styleType="text" 
                        type="button" 
                        onClick={() => navigate(`/users/edit/${row.id}`)}
                    />
                }
                {hasPermissions(PERMISSIONSCONSTANT.USER.DELETE) &&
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
            title="Delete User"
            description={"Are you sure you want to delete this user? This action cannot be undone."}
            onClose={handleCloseDelete}
            onConfirm={handleConfirmDelete}
        />
    </Box>)

};

export default UsersList;