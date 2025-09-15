import { useEffect, useState } from "react";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import { fetchAllUsers, deleteUser } from "../../../application/features/user/userThunk";
import DataTableGrid from "../common/dataTableGrid/DataTableGrid";
import Button from "../common/button/Button";
import Input from "../common/input/Input";
import type { GridColDef } from "@mui/x-data-grid";
import type { User } from "../../../domain/models/users/User";
import { setSearchTerm } from "../../../application/features/user/userSlice";
import { useNavigate } from "react-router-dom";

const UsersList = () =>  {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();
    const {users, searchTerm, sortBy, sortDirection, pageNumber, pageSize, totalCount, loading, success, error, message} = useAppSelector((state) =>state.user);
    const [currentPage, setCurrentPage] = useState(1);

    useEffect(() => {
        dispatch(fetchAllUsers({ searchTerm, sortBy, sortDirection, pageNumber, pageSize }));
    }, [dispatch, searchTerm, pageNumber, pageSize]);

    const columns: GridColDef[] = [
        { field: 'id', headerName: 'ID', width: 50 },
        { field: 'username', headerName: 'Username', width: 200 },
        { field: 'firstName', headerName: 'First Name', width: 200 },
        { field: 'lastName', headerName: 'Last Name', width: 200 },
        { field: 'password', headerName: 'Password', width: 200 },
        { field: 'email', headerName: 'Email', width: 200 },
        { field: 'roleNames', headerName: 'Roles', width: 200 },
    ];

    return (
    <div>
        <h2>Users</h2>
        <Input  
                label="Search"
                name="search"
                placeholder="Enter first name, last name or email"
                value={searchTerm}
                onChange={(e) => dispatch(setSearchTerm(e.target.value))}
                fullWidth
        />

        {loading && <p>Loading...</p>}
        <DataTableGrid<User>
            rows={users}
            columns={columns}
            totalRows={totalCount}
            currentPage={pageNumber}
            pageSize={pageSize}
            onPageChange={setCurrentPage}
            actions={(row) => (
            <>
                <Button label="View" variant="primary" styleType="text" type="button" 
                    onClick={() => navigate(`/users/view/${row.id}`)}
                />
                <Button label="Edit" variant="primary" styleType="text" type="button"/>
                <Button label="Delete" variant="primary" styleType="text" type="button"/>
            </>
        )} />
    </div>)

};

export default UsersList;