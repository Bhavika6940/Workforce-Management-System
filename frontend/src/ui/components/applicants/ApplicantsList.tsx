import { useEffect, useState } from "react";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import { setSearchTerm, setPageNumber } from "../../../application/features/applicant/applicantSlice";
import { useNavigate } from "react-router-dom";
import { Box, Grid, Typography } from "@mui/material";
import { useAppSnackbar } from "../../../application/hooks/useAppSnackbar";
import { useForm } from "react-hook-form";
import { applicantChangeStatusSchema, applicantLinkSchema, type ApplicantChangeStatusFormData, type ApplicantLinkFormData } from "../../../domain/validations/applicantSchema";
import { zodResolver } from "@hookform/resolvers/zod";
import type { GridColDef } from "@mui/x-data-grid";
import type { GetAllFilterApplicantsDto } from "../../../domain/dto/applicant.dto";
import ControlledSelect from "../common/select/ControlledSelect";
import DataTableGrid from "../common/dataTableGrid/DataTableGrid";
import Button from "../common/button/Button";
import Input from "../common/input/Input";
import Dialog from "../common/dialog/Dialog";
import Modal from "../common/modal/Modal";
import { useApplicantActions } from "../../../application/hooks/applicant";
import { useJobActions } from "../../../application/hooks/job";
import { useAuthorization } from "../../../application/hooks/useAuthorization";
import { MasterCodeTypeConstant, PERMISSIONSCONSTANT } from "../../../domain/shared/constants";
import { useMasterCodeActions } from "../../../application/hooks/masterCode";

const ApplicantsList = () =>  {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();

    const { showMessage } = useAppSnackbar();
    const { fetchAllFilterApplicants, linkApplicant, changeApplicantStatus, trackApplicant, deleteApplicant  } = useApplicantActions();
    const { fetchAllJobCodes } = useJobActions(); 
    const { hasPermissions } = useAuthorization();
    const { fetchCodeTypeMasterCode } = useMasterCodeActions();
    const { allJobCodes } = useAppSelector((state) => state.job);
    const [openDelete, setOpenDelete] = useState(false);
    const [selectedApplicantId, setSelectedApplicantId] = useState<number | null>(null);
    const [openLinkApplicant, setOpenLinkApplicant] = useState(false);
    const [openChangeApplicantStatus, setOpenChangeApplicantStatus] = useState(false);
    const [openTrackApplicant, setOpenTrackApplicant] = useState(false);
    const { applicants, trackSelectedApplicant, searchTerm, sortBy, sortDirection, pageNumber, pageSize, totalCount, loading } = useAppSelector((state) =>state.applicant);
    const { masterCodeTypes } = useAppSelector((state) => state.masterCode);
    const applicantEvaluationList = masterCodeTypes?.[MasterCodeTypeConstant.ApplicationStatus] ?? [];
    
    const columns: GridColDef[] = [
        { field: 'dataGridId', headerName: 'Sr No.', width: 75 },
        { field: 'firstName', headerName: 'First Name', width: 150 },
        { field: 'middleName', headerName: 'Middle Name', width: 150 },
        { field: 'lastName', headerName: 'Last Name', width: 150 },
        { field: 'email', headerName: 'Email', width: 200 },
        { field: 'phone', headerName: 'Phone Number', width: 150 },
        { field: 'alternatePhone', headerName: 'Alternate Phone Number', width: 150 },
        { field: 'dob', headerName: 'Date of Birth', width: 100 },
        { field: 'pan', headerName: 'PAN', width: 150 },
        { field: 'identification', headerName: 'Identification Type', width: 150 },
        { field: 'identificationNumber', headerName: 'Identification Number', width: 150 },
        { field: 'addressLine1', headerName: 'AddressLine1', width: 150 },
        { field: 'addressLine2', headerName: 'AddressLine2', width: 150 },
        { field: 'city', headerName: 'City', width: 150 },
        { field: 'otherCity', headerName: 'Other City', width: 150 },
        { field: 'pinCode', headerName: 'Pin Code', width: 150 },
        { field: 'state', headerName: 'State', width: 150 },
        { field: 'otherState', headerName: 'Other State', width: 150 },
        { field: 'country', headerName: 'Country', width: 150 },
        { field: 'otherCountry', headerName: 'Other Country', width: 150 },
        { field: 'technologyStack', headerName: 'Technology Stack', width: 200 },
        { field: 'totalExperience', headerName: 'Total Experience', width: 150 }
    ];

    const handlePageChange = (newPage: number) => {
        dispatch(setPageNumber(newPage));
    }

    //Delete Operation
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
        const result = await deleteApplicant(selectedApplicantId);

        if(result.success) {
            showMessage(result.message, "success");
            fetchAllFilterApplicants({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
        } 
        else {
            showMessage(result.message, "error");
        }
        setOpenDelete(false);
    }

    //Link Applicant Operation
    const { control, trigger, getValues }  = useForm<ApplicantLinkFormData>({ resolver: zodResolver(applicantLinkSchema),
        defaultValues: {
            applicantId: 0,
            jobId: 0,
        }
    });

    const handleOpenApplicantLink = async(id: number) => {
        setSelectedApplicantId(id);
        setOpenLinkApplicant(true);
    }

    const handleCloseApplicantLink = () => {
        setSelectedApplicantId(null);
        setOpenLinkApplicant(false);
    }

    const handleConfirmApplicantLink = async () => {
        const valid = await trigger("jobId");
        if(!valid) return;
        if(!selectedApplicantId) return;

        const values = getValues();
        values.applicantId = selectedApplicantId;

        const result = await linkApplicant(values);
        if (result.success) {
            showMessage(result.message, "success");
            fetchAllFilterApplicants({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
        }
        else {
            showMessage(result.message, "error");
        }
        setOpenLinkApplicant(false);
    };

    //Change Applicant Status Operation
    const { control : changeStatusControl, trigger: changeStatusTrigger, getValues: getChangeStatusValues }  = useForm<ApplicantChangeStatusFormData>({ resolver: zodResolver(applicantChangeStatusSchema),
        defaultValues: {
            applicantId: 0,
            statusCodeId: 0,
        }
    });

    const handleOpenApplicantChangeStatus = async(id: number) => {
        setSelectedApplicantId(id);
        setOpenChangeApplicantStatus(true);
    }

    const handleCloseApplicantChangeStatus = () => {
        setSelectedApplicantId(null);
        setOpenChangeApplicantStatus(false);
    }

    const handleConfirmApplicantChangeStatus = async () => {
        const valid = await changeStatusTrigger("statusCodeId");
        if(!valid) return;
        if(!selectedApplicantId) return;

        const values = getChangeStatusValues();
        values.applicantId = selectedApplicantId;
        console.log(values);

        const result = await changeApplicantStatus(values);
        if (result.success) {
            showMessage(result.message, "success");
            fetchAllFilterApplicants({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
        }
        else {
            showMessage(result.message, "error");
        }
        setOpenChangeApplicantStatus(false);
    };

   //Track applicant modal
    const handleOpenApplicantTrack = async(id: number) => {
        setSelectedApplicantId(id);
        
        const result = await trackApplicant(id);
        if (result.message) {
            setOpenTrackApplicant(true);
        }
        else 
        {
            setSelectedApplicantId(null);
            setOpenTrackApplicant(false);
            showMessage(result.message, "error");
            fetchAllFilterApplicants({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
        }
    }

    const handleCloseApplicantTrack = () => {
        setSelectedApplicantId(null);
        setOpenTrackApplicant(false);
    }
    
    const trackApplicantDetails = [
        {label: "Applicant Name", value: trackSelectedApplicant?.applicantName},
        {label: "Job Code", value: trackSelectedApplicant?.jobCode},
        {label: "Status" , value: trackSelectedApplicant?.status},
    ];

    useEffect(() => {
        fetchAllFilterApplicants({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
    }, [dispatch, fetchAllFilterApplicants,  searchTerm, sortBy, sortDirection,  pageNumber, pageSize]);

    useEffect(()=> {
        if(openLinkApplicant) {
           fetchAllJobCodes();
        }
    }, [dispatch, fetchAllJobCodes, openLinkApplicant])

    useEffect(() => {
        if(openChangeApplicantStatus) {
            fetchCodeTypeMasterCode([MasterCodeTypeConstant.ApplicationStatus]);
        }
    }, [dispatch, fetchCodeTypeMasterCode, openChangeApplicantStatus]);

    return (
    <Box sx={{ px: 2, py : 1 }}>
         <Grid container sx={{ py: 1 }}>
            <Grid size={{ xs: 12, md: 6 }}>
                <Typography variant="h6" >Applicants</Typography>
            </Grid>
            {hasPermissions(PERMISSIONSCONSTANT.APPLICANT.CREATE) &&
                <Grid size={{ xs: 12, md: 6 }} className="textAlignResponsive">
                    <Button 
                        label="Add New" 
                        styleType="contained" 
                        variant="primary" 
                        type="button" 
                        onClick={() => navigate("/applicants/add")}
                    />
                </Grid>
            }
        </Grid>

        <Input  
            label="Search"
            name="search"
            placeholder="Enter applicant first name, middle name, last name, email or technology"
            value={searchTerm}
            onChange={(e) => dispatch(setSearchTerm(e.target.value))}
            fullWidth
        />

        {loading && <p>Loading...</p>}
        <DataTableGrid<GetAllFilterApplicantsDto>
            rows={applicants}
            columns={columns}
            totalRows={totalCount}
            currentPage={pageNumber}
            pageSize={pageSize}
            onPageChange={handlePageChange}
            actionWidth={600}
            actions={(row) => (
            <>
                {hasPermissions(PERMISSIONSCONSTANT.APPLICANT.CHANGE_STATUS) &&
                (row.isLinkedToJob ? (
                    <Button 
                        label="Change Status" 
                        variant="primary" 
                        styleType="text" 
                        type="button"
                        onClick={() => handleOpenApplicantChangeStatus(row.id)}
                    />
                ) : (
                    <Button label="Change Status" variant="primary" styleType="text" type="button" disabled />
                ))
                }
                {hasPermissions(PERMISSIONSCONSTANT.APPLICANT.TRACK) &&
                    (row.isLinkedToJob ? (
                    <Button 
                        label="Track Progress" 
                        variant="primary" 
                        styleType="text" 
                        type="button"
                        onClick={() => handleOpenApplicantTrack(row.id)}
                    />) : (
                    <Button label="No Job Linked" variant="primary" styleType="text" type="button" disabled />))
                }
                {hasPermissions(PERMISSIONSCONSTANT.APPLICANT.LINK) &&
                    (!row.isLinkedToJob ? (
                    <Button 
                        label="Link to Job" 
                        variant="primary" 
                        styleType="text" 
                        type="button"
                        onClick={() => handleOpenApplicantLink(row.id)}
                    />
                    ) : (
                    <Button label="Link to Job" variant="primary" styleType="text" type="button" disabled />
                    ))
                }
                {hasPermissions(PERMISSIONSCONSTANT.APPLICANT.VIEW) &&
                    <Button 
                        label="View" 
                        variant="primary" 
                        styleType="text" 
                        type="button" 
                        onClick={() => navigate(`/applicants/view/${row.id}`)}
                    />
                }
                {hasPermissions(PERMISSIONSCONSTANT.APPLICANT.EDIT) &&
                    <Button 
                        label="Edit" 
                        variant="primary" 
                        styleType="text" 
                        type="button" 
                        onClick={() => navigate(`/applicants/edit/${row.id}`)}
                    />
                 }   
                 {hasPermissions(PERMISSIONSCONSTANT.APPLICANT.DELETE) &&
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
            title="Delete Applicant"
            description={"Are you sure you want to delete this applicant? This action cannot be undone."}
            onClose={handleCloseDelete}
            onConfirm={handleConfirmDelete}
        />

        {/*Link Job Applicant Dialog */}
        <Dialog 
            open={openLinkApplicant} 
            title="Link Applicant"
            description={"Please check the job details and code before confirmation."}
            content = {
                <Box sx={{ p: 1 }}>
                    <ControlledSelect 
                        control={control} 
                        label="Select Job Code" 
                        id='link-jobId'
                        name="jobId"
                        options={allJobCodes.map((jobs) => ({ label: jobs.jobCode, value: jobs.id }))} 
                    />
                </Box>
            }
            onClose={handleCloseApplicantLink}
            onConfirm={handleConfirmApplicantLink}
        />

        {/* Change Status Dialog */}
        <Dialog 
            open={openChangeApplicantStatus} 
            title="Link Applicant"
            description={"Please check the applicant status before confirmation."}
            content = {
                 <Box sx={{ p: 1 }}>
                    <Grid container spacing={1}>
                        <Grid size={{ xs: 12, md: 12 }}>
                            <ControlledSelect
                                name="statusCodeId"
                                control={changeStatusControl}
                                label="Status"
                                id='select-statusCodeId'
                                options={applicantEvaluationList.map((masterCode) => ({ label: masterCode.displayName, value: masterCode.id }))}
                            />
                        </Grid>
                    </Grid>
                </Box>
            }
            onClose={handleCloseApplicantChangeStatus}
            onConfirm={handleConfirmApplicantChangeStatus}
        />

        {/* Track Applicant Progress */}
        <Modal 
            isOpen={openTrackApplicant} 
            title="Track Applicant Progress"
            children = {
                <Box>
                    {trackApplicantDetails.map((item) => (
                        <Grid size={{ xs: 12, md: 6}} sx={{ p: 1}}>
                            <Box>
                                <Typography variant="subtitle2" color="text.secondary">
                                    {item.label}
                                </Typography>
                                <Typography variant="body1">
                                    {item.value}
                                </Typography>
                            </Box>
                        </Grid>
                    ))}
                </Box>
            }
            onClose={handleCloseApplicantTrack}
        />
    </Box>)

};

export default ApplicantsList;