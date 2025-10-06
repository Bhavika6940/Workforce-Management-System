import { useEffect, useState } from "react";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import { setSearchTerm, setPageNumber } from "../../../application/features/job/jobSlice";
import { useNavigate } from "react-router-dom";
import { Box, Grid, Typography } from "@mui/material";
import { jobSetStatusSchema, type JobSetStatusFormData } from "../../../domain/validations/jobSchema";
import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import { useAppSnackbar } from "../../../application/hooks/useAppSnackbar";
import { MasterCodeTypeConstant, PERMISSIONSCONSTANT } from "../../../domain/shared/constants"
import DataTableGrid from "../common/dataTableGrid/DataTableGrid";
import Button from "../common/button/Button";
import Input from "../common/input/Input";
import Dialog from "../common/dialog/Dialog";
import ControlledSelect from "../common/select/ControlledSelect";
import type { GridColDef } from "@mui/x-data-grid";
import type { GetAllJobsDto } from "../../../domain/dto/job.dto";
import { useMasterCodeActions } from "../../../application/hooks/masterCode";
import { useJobActions } from "../../../application/hooks/job";
import { useAuthorization } from "../../../application/hooks/useAuthorization";

const JobsList = () =>  {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();

    const { showMessage } = useAppSnackbar();
    const { fetchAllFilterJobs, deleteJob, setJobStatus } = useJobActions(); 
    const { fetchCodeTypeMasterCode } = useMasterCodeActions();
    const { masterCodeTypes } = useAppSelector((state) => state.masterCode);
    const { hasPermissions } = useAuthorization();
    const { jobs, searchTerm, sortBy, sortDirection, pageNumber, pageSize, totalCount, loading } = useAppSelector((state) =>state.job);
    const [selectedJobId, setSelectedJobId] = useState<number | null>(null);
    const [selectedJobRow, setSelectedJobRow] = useState<GetAllJobsDto | null>(null);
    const [openDelete, setOpenDelete] = useState(false);
    const [openChangeStatus, setOpenChangeStatus] = useState(false);
    
    //Data Grid Columns (Show ID's on grid as incremented numbers) 
    const numberedRows = jobs.map((row, index) => ({
        dataGridId: index + 1,
        ...row
    }))

    const columns: GridColDef[] = [
        { field: 'dataGridId', headerName: 'Sr No.', width: 75 },
        { field: 'jobCode', headerName: 'Job Code', width: 150 },
        { field: 'title', headerName: 'Title', width: 150 },
        { field: 'department', headerName: 'Department', width: 150 },
        { field: 'location', headerName: 'Location', width: 200 },
        { field: 'jobDescription', headerName: 'Job Description', width: 200 },
        { field: 'salary', headerName: 'Salary', width: 200 },
        { field: 'status', headerName: 'Status', width: 100 }
    ];

    const handlePageChange = (newPage: number) => {
        dispatch(setPageNumber(newPage));
    }

    //Delete Dialog Box
    const handleOpenDelete = async(id: number) => {
        setSelectedJobId(id);
        setOpenDelete(true);
    }

    const handleCloseDelete = () => {
        setSelectedJobId(null);
        setOpenDelete(false);
    }

    const handleConfirmDelete = async () => {
        if(!selectedJobId) return;
        const result = await deleteJob(selectedJobId);

        if(result.success) {
            showMessage(result.message, "success");
            fetchAllFilterJobs({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
        } 
        else {
            showMessage(result.message, "error");
        }
        setOpenDelete(false);
    }

    //Change status dialog box
    const { control, trigger, getValues, reset }  = useForm<JobSetStatusFormData>({ resolver: zodResolver(jobSetStatusSchema),
        defaultValues: {
            id: 0,
            jobCode: '',
            statusId: 0,
            statusCodeType: '',
        }
    });

    const handleOpenChangeStatus = async(row : GetAllJobsDto) => {
        setSelectedJobRow(row);
        setOpenChangeStatus(true);
    }

    const handleCloseChangeStatus = () => {
        setSelectedJobRow(null);
        setOpenChangeStatus(false);
    }

    const handleConfirmChangeStatus = async () => {
        const valid = await trigger();
        if(!valid) return;
        if(!selectedJobRow) return;

        const values = getValues();
        const result = await setJobStatus(values);
        if (result.success) {
          showMessage(result.message, "success");
          fetchAllFilterJobs({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
        }
        else {
          showMessage(result.message, "error");
        }
        setOpenChangeStatus(false);
    };

    useEffect(() => {
        fetchAllFilterJobs({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
    }, [dispatch,fetchAllFilterJobs, searchTerm, sortBy, sortDirection,  pageNumber, pageSize]);

    useEffect(() => {
        if(openChangeStatus) {
            fetchCodeTypeMasterCode(MasterCodeTypeConstant.JobStatus);
        }
    }, [dispatch, fetchCodeTypeMasterCode, openChangeStatus]);
       
    useEffect(() => {
        if(selectedJobRow) {
            reset({
                id: selectedJobRow.id,
                jobCode: selectedJobRow.jobCode,
                statusId: selectedJobRow.statusId,
                statusCodeType: MasterCodeTypeConstant.JobStatus,
            })
        }
    }, [selectedJobRow, reset]);

    return (
    <Box sx={{ px: 2, py: 1 }}>
         <Grid container sx={{ py: 1 }}>
            <Grid size={{ xs: 12, md: 6 }}>
                <Typography variant="h6" >Jobs</Typography>
            </Grid>
            {hasPermissions(PERMISSIONSCONSTANT.JOB.CREATE) &&
                <Grid size={{ xs: 12, md: 6 }} className="textAlignResponsive">
                    <Button 
                        label="Add New" 
                        styleType="contained" 
                        variant="primary" 
                        type="button" 
                        onClick={() => navigate("/jobs/add")}
                    />
                </Grid>
            }
        </Grid>
    
        <Input  
            label="Search"
            name="search"
            placeholder="Enter job code, title, department, description or location"
            value={searchTerm}
            onChange={(e) => dispatch(setSearchTerm(e.target.value))}
            fullWidth
        />

        {loading && <p>Loading...</p>}
        <DataTableGrid<GetAllJobsDto>
            rows={numberedRows}
            columns={columns}
            totalRows={totalCount}
            currentPage={pageNumber}
            pageSize={pageSize}
            onPageChange={handlePageChange}
            actionWidth={350}
            actions={(row) => (
            <>
            {hasPermissions(PERMISSIONSCONSTANT.JOB.SETSTATUS) &&
                <Button 
                    label="Change Status" 
                    variant="primary" 
                    styleType="text" 
                    type="button" 
                    onClick={() => handleOpenChangeStatus(row)}
                />
            }
            {hasPermissions(PERMISSIONSCONSTANT.JOB.VIEW) &&
                <Button 
                    label="View" 
                    variant="primary" 
                    styleType="text" 
                    type="button" 
                    onClick={() => navigate(`/jobs/view/${row.id}`)}
                />
            }
            {hasPermissions(PERMISSIONSCONSTANT.JOB.EDIT) &&
                <Button 
                    label="Edit" 
                    variant="primary" 
                    styleType="text" 
                    type="button" 
                    onClick={() => navigate(`/jobs/edit/${row.id}`)}
                />
            }
            {hasPermissions(PERMISSIONSCONSTANT.JOB.DELETE) &&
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

        {/* Delete Dialog Box */}
        <Dialog 
            open={openDelete} 
            title="Delete Job"
            description={"Are you sure you want to delete this job? This action cannot be undone."}
            onClose={handleCloseDelete}
            onConfirm={handleConfirmDelete}
        />

        {/* Change Status Dialog */}
        <Dialog 
            open={openChangeStatus} 
            title="Change Job Status"
            content = {
                <ControlledSelect 
                    control={control} 
                    label="Status" 
                    id='job-statusCodeType'
                    name="statusId"
                    options={masterCodeTypes.map((masterCode) => ({ label: masterCode.displayName, value: masterCode.id }))} 
                />
            }
            onClose={handleCloseChangeStatus}
            onConfirm={handleConfirmChangeStatus}
        />
    </Box>
    )
};

export default JobsList;