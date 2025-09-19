import { useEffect, useState } from "react";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import { deleteApplicant, fetchAllApplicants } from "../../../application/features/applicant/applicantThunk";
import DataTableGrid from "../common/dataTableGrid/DataTableGrid";
import Button from "../common/button/Button";
import Input from "../common/input/Input";
import type { GridColDef } from "@mui/x-data-grid";
import { setSearchTerm, setPageNumber } from "../../../application/features/applicant/applicantSlice";
import { useNavigate } from "react-router-dom";
import type { GetAllApplicantsDto } from "../../../domain/dto/applicant.dto";
import { Box, Typography } from "@mui/material";
import Dialog from "../common/dialog/Dialog";
import { useAppSnackbar } from "../../../application/hooks/useAppSnackbar";

const ApplicantsList = () =>  {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();
    const { showMessage } = useAppSnackbar();
    const {applicants, searchTerm, sortBy, sortDirection, pageNumber, pageSize, totalCount, loading} = useAppSelector((state) =>state.applicant);
    const [openDelete, setOpenDelete] = useState(false);
    const [selectedApplicantId, setSelectedApplicantId] = useState<number | null>(null);

    useEffect(() => {
        dispatch(fetchAllApplicants({ searchTerm, sortBy, sortDirection, pageNumber, pageSize }));
    }, [dispatch, searchTerm, sortBy, sortDirection,  pageNumber, pageSize]);

    const columns: GridColDef[] = [
        { field: 'id', headerName: 'ID', width: 50 },
        { field: 'firstName', headerName: 'First Name', width: 150 },
        { field: 'middleName', headerName: 'Middle Name', width: 150 },
        { field: 'lastName', headerName: 'Last Name', width: 150 },
        { field: 'email', headerName: 'Email', width: 200 },
        { field: 'phone', headerName: 'Phone', width: 150 },
        { field: 'technologyStack', headerName: 'Technology Stack', width: 200 },
        { field: 'totalExperience', headerName: 'Total Experience', width: 150 }
    ];

    const handlePageChange = (newPage: number) => {
        dispatch(setPageNumber(newPage));
    }

    const handleOpenDelete = async(id: number) => {
        setSelectedApplicantId(id);
        setOpenDelete(true);
    }

    const handleCloseDelete = () => {
        setSelectedApplicantId(null);
        setOpenDelete(false);
    }

    const handleConfirmDelete = async () => {
        if(!selectedApplicantId) return;
        const result = await dispatch(deleteApplicant(selectedApplicantId)).unwrap();

        if(result.success) {
            showMessage(result.message, "success");
            dispatch(fetchAllApplicants({ searchTerm, sortBy, sortDirection, pageNumber, pageSize }));
        } 
        else {
            showMessage(result.message, "error");
        }
        setOpenDelete(false);
    }

    return (
    <Box sx={{ p: 1 }}>
        <Typography variant="h6" >Applicants</Typography>
        <Box sx={{ pt: 2, pb: 2 }}>
            <Button 
                label="Add New Applicant" 
                styleType="contained" 
                variant="primary" 
                type="button" 
                onClick={() => navigate("/applicants/add")}
            />
        </Box>

        <Input  
            label="Search"
            name="search"
            placeholder="Enter applicant first name, middle name, last name, email or technology"
            value={searchTerm}
            onChange={(e) => dispatch(setSearchTerm(e.target.value))}
            fullWidth
        />

        {loading && <p>Loading...</p>}
        <DataTableGrid<GetAllApplicantsDto>
            rows={applicants}
            columns={columns}
            totalRows={totalCount}
            currentPage={pageNumber}
            pageSize={pageSize}
            onPageChange={handlePageChange}
            actions={(row) => (
            <>
                <Button label="View" variant="primary" styleType="text" type="button" 
                    onClick={() => navigate(`/applicants/view/${row.id}`)}
                />
                <Button label="Edit" variant="primary" styleType="text" type="button" 
                    onClick={() => navigate(`/applicants/edit/${row.id}`)}
                />
                <Button label="Delete" variant="primary" styleType="text" type="button"
                    onClick={() => handleOpenDelete(row.id)}
                />
            </>
        )} />

        <Dialog 
            open={openDelete} 
            title="Delete Applicant"
            description={"Are you sure you want to delete this applicant? This action cannot be undone."}
            onClose={handleCloseDelete}
            onConfirm={handleConfirmDelete}
        />
    </Box>)

};

export default ApplicantsList;