import { useEffect, useState } from "react";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import DataTableGrid from "../common/dataTableGrid/DataTableGrid";
import Button from "../common/button/Button";
import Input from "../common/input/Input";
import type { GridColDef } from "@mui/x-data-grid";
import { setSearchTerm, setPageNumber } from "../../../application/features/applicantEvaluation/applicantEvaluationSlice";
import { useNavigate } from "react-router-dom";
import type { GetAllApplicantEvaluationsDto } from "../../../domain/dto/applicantEvaluation.dto";
import { Box, Grid, Typography } from "@mui/material";
import Dialog from "../common/dialog/Dialog";
import { useAppSnackbar } from "../../../application/hooks/useAppSnackbar";
import { useAuthorization } from "../../../application/hooks/useAuthorization";
import { PERMISSIONSCONSTANT } from "../../../domain/shared/constants";
import { useApplicantEvaluationActions } from "../../../application/hooks/applicantEvaluation";

const ApplicantEvaluationsList = () =>  {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();
    const { showMessage } = useAppSnackbar();
    const { hasPermissions } = useAuthorization();
    const { fetchAllFilterApplicantEvaluations, deleteApplicantEvaluation } = useApplicantEvaluationActions();
    const {applicantEvaluations, searchTerm, sortBy, sortDirection, pageNumber, pageSize, totalCount, loading} = useAppSelector((state) =>state.applicantEvaluation);
    const [openDelete, setOpenDelete] = useState(false);
    const [selectedApplicantEvaluationId, setSelectedApplicantEvaluationId] = useState<number | null>(null);

    useEffect(() => {
        fetchAllFilterApplicantEvaluations({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
    }, [dispatch,fetchAllFilterApplicantEvaluations, searchTerm, sortBy, sortDirection,  pageNumber, pageSize]);

    //Data Grid Columns (Show ID's on grid as incremented numbers) 
    const numberedRows = applicantEvaluations.map((row, index) => ({
        dataGridId: index + 1,
        ...row
    }))

    const columns: GridColDef[] = [
        { field: 'dataGridId', headerName: 'Sr No.', width: 75 },
        { field: 'hiringManagerName', headerName: 'Hiring Manager Name', width: 200 },
        { field: 'applicantName', headerName: 'Applicant Name', width: 200 },
        { field: 'jobCode', headerName: 'Job Code', width: 200 },
        { field: 'status', headerName: 'Status', width: 200 },
        { field: 'rejectionReason', headerName: 'Rejection Reason', width: 200 },
    ];

    const handlePageChange = (newPage: number) => {
        dispatch(setPageNumber(newPage));
    }

    const handleOpenDelete = async(id: number) => {
        setSelectedApplicantEvaluationId(id);
        setOpenDelete(true);
    }

    const handleCloseDelete = () => {
        setSelectedApplicantEvaluationId(null);
        setOpenDelete(false);
    }

    const handleConfirmDelete = async () => {
        if(!selectedApplicantEvaluationId) return;
        const result = await deleteApplicantEvaluation(selectedApplicantEvaluationId);

        if(result.success) {
            showMessage(result.message, "success");
            fetchAllFilterApplicantEvaluations({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
        } 
        else {
            showMessage(result.message, "error");
        }
        setOpenDelete(false);
    }

    return (
    <Box sx={{ px: 2, py : 1 }}>
        <Grid container sx={{ py: 1 }}>
            <Grid size={{ xs: 12, md: 6 }}>
                <Typography variant="h6" >Applicant Evaluations</Typography>
            </Grid>
            {hasPermissions(PERMISSIONSCONSTANT.APPLICANTEVALUATION.ASSIGN) &&
                <Grid size={{ xs: 12, md: 6 }} className="textAlignResponsive">
                    <Button 
                        label="Assign For Evaluation" 
                        styleType="contained" 
                        variant="primary" 
                        type="button" 
                        onClick={() => navigate("/applicantEvaluations/assign")}
                    />
                </Grid>
            }
        </Grid>

        <Input  
            label="Search"
            name="search"
            placeholder="Enter Hiring Manager Name, Applicant Name, Email, Job Code or Status"
            value={searchTerm}
            onChange={(e) => dispatch(setSearchTerm(e.target.value))}
            fullWidth
        />

        {loading && <p>Loading...</p>}
        <DataTableGrid<GetAllApplicantEvaluationsDto>
            rows={numberedRows}
            columns={columns}
            totalRows={totalCount}
            currentPage={pageNumber}
            pageSize={pageSize}
            onPageChange={handlePageChange}
            actions={(row) => (
            <>
               {hasPermissions(PERMISSIONSCONSTANT.APPLICANTEVALUATION.UPDATE) &&
                    <Button 
                        label="Change Status" 
                        variant="primary" 
                        styleType="text" 
                        type="button"
                        onClick={() => navigate(`/applicantEvaluations/edit/${row.id}`)}
                    />
                }
                {hasPermissions(PERMISSIONSCONSTANT.APPLICANTEVALUATION.VIEW) &&
                    <Button 
                        label="View" 
                        variant="primary" 
                        styleType="text" 
                        type="button"
                        onClick={() => navigate(`/applicantEvaluations/view/${row.id}`)}
                    />
                }
                {hasPermissions(PERMISSIONSCONSTANT.APPLICANTEVALUATION.DELETE) &&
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
            title="Delete Applicant Evaluation"
            description={"Are you sure you want to delete this Applicant Evaluation? This action cannot be undone."}
            onClose={handleCloseDelete}
            onConfirm={handleConfirmDelete}
        />
    </Box>)

};

export default ApplicantEvaluationsList;