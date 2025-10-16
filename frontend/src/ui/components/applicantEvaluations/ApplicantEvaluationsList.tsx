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
import { MasterCodeIdConstant, MasterCodeTypeConstant, PERMISSIONSCONSTANT } from "../../../domain/shared/constants";
import { useApplicantEvaluationActions } from "../../../application/hooks/applicantEvaluation";
import ControlledSelect from "../common/select/ControlledSelect";
import { applicantEvaluationChangeStatusSchema, type ApplicantEvaluationChangeStatusFormData } from "../../../domain/validations/applicantEvaluationSchema";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMasterCodeActions } from "../../../application/hooks/masterCode";
import ControlledInput from "../common/input/ControlledInput";

const ApplicantEvaluationsList = () =>  {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();
    const { showMessage } = useAppSnackbar();
    const { hasPermissions } = useAuthorization();
    const { fetchCodeTypeMasterCode } = useMasterCodeActions();
    const { fetchAllFilterApplicantEvaluations, changeApplicantEvaluation, deleteApplicantEvaluation } = useApplicantEvaluationActions();
    
    const { applicantEvaluations, searchTerm, sortBy, sortDirection, pageNumber, pageSize, totalCount, loading } = useAppSelector((state) =>state.applicantEvaluation);
    const { masterCodeTypes } = useAppSelector((state) => state.masterCode);
    const applicantEvaluationList = masterCodeTypes?.[MasterCodeTypeConstant.ApplicantEvaluation] ?? [];

    const [selectedApplicantEvaluationId, setSelectedApplicantEvaluationId] = useState<number | null>(null);
    const [openChangeApplicantStatus, setOpenChangeApplicantStatus] = useState(false);
    const [openDelete, setOpenDelete] = useState(false);

    useEffect(() => {
        fetchAllFilterApplicantEvaluations({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
    }, [dispatch,fetchAllFilterApplicantEvaluations, searchTerm, sortBy, sortDirection,  pageNumber, pageSize]);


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

    //Delete Operation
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

    //Change Status Operation - 
    const { control, trigger, getValues, watch }  = useForm<ApplicantEvaluationChangeStatusFormData>({ resolver: zodResolver(applicantEvaluationChangeStatusSchema),
        defaultValues: {
            id: 0,
            statusCodeId: 0,
        }
    });
    const selectedStatus = watch('statusCodeId')

    const handleOpenApplicantChangeStatus = async(id: number) => {
        setSelectedApplicantEvaluationId(id);
        setOpenChangeApplicantStatus(true);
    }

    const handleCloseApplicantChangeStatus= () => {
        setSelectedApplicantEvaluationId(null);
        setOpenChangeApplicantStatus(false);
    }

    const handleConfirmApplicantChangeStatus = async () => {
        const valid = await trigger("statusCodeId");
        if(!valid) return;
        if(!selectedApplicantEvaluationId) return;

        const values = getValues();
        values.id = selectedApplicantEvaluationId;

        const result = await changeApplicantEvaluation(values);
        if (result.success) {
            showMessage(result.message, "success");
            fetchAllFilterApplicantEvaluations({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
            setOpenChangeApplicantStatus(false);
        }
        else {
            showMessage(result.message, "error");
        }
        setOpenChangeApplicantStatus(false);
    };

    useEffect(() => {
        if(openChangeApplicantStatus) {
            fetchCodeTypeMasterCode([MasterCodeTypeConstant.ApplicantEvaluation]);
        }
    }, [dispatch, fetchCodeTypeMasterCode, openChangeApplicantStatus]);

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
            rows={applicantEvaluations}
            columns={columns}
            totalRows={totalCount}
            currentPage={pageNumber}
            pageSize={pageSize}
            onPageChange={handlePageChange}
            actionWidth={350}
            actions={(row) => (
            <>
                {hasPermissions(PERMISSIONSCONSTANT.APPLICANTEVALUATION.CHANGE_STATUS) &&
                    <Button 
                        label="Change Status" 
                        variant="primary" 
                        styleType="text" 
                        type="button"
                        onClick={() => handleOpenApplicantChangeStatus(row.id)}
                    />
                }
               {hasPermissions(PERMISSIONSCONSTANT.APPLICANTEVALUATION.UPDATE) &&
                    <Button 
                        label="Edit" 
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

        {/* Delete Applicant Dialog */}
        <Dialog 
            open={openDelete} 
            title="Delete Applicant Evaluation"
            description={"Are you sure you want to delete this Applicant Evaluation? This action cannot be undone."}
            onClose={handleCloseDelete}
            onConfirm={handleConfirmDelete}
        />

        {/* Change Status Dialog */}
        <Dialog 
            open={openChangeApplicantStatus} 
            title="Change Status"
            description={"Please check the selected option before save. This action cannot be undone."}
            content = {
                <Box sx={{ p: 1 }}>
                    <Grid container spacing={1}>
                        <Grid size={{ xs: 12, md: 12 }}>
                            <ControlledSelect
                                name="statusCodeId"
                                control={control}
                                label="Status"
                                id='select-statusCodeId'
                                options={applicantEvaluationList.map((masterCode) => ({ label: masterCode.displayName, value: masterCode.id }))}
                            />
                        </Grid>
                        <Grid size={{ xs: 12, md: 12 }}>
                            {selectedStatus === MasterCodeIdConstant.REJECTED_STATUS_ID && (
                                <ControlledInput name="rejectionReason" control={control} label="Rejection Reason" required fullWidth />
                            )}
                        </Grid>
                    </Grid>
                </Box>
            }
            onClose={handleCloseApplicantChangeStatus}
            onConfirm={handleConfirmApplicantChangeStatus}
        />
    </Box>)

};

export default ApplicantEvaluationsList;