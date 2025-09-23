import { useEffect, useState } from "react";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import { deleteApplicant, fetchAllApplicants, linkApplicant, trackApplicant } from "../../../application/features/applicant/applicantThunk";
import DataTableGrid from "../common/dataTableGrid/DataTableGrid";
import Button from "../common/button/Button";
import Input from "../common/input/Input";
import type { GridColDef } from "@mui/x-data-grid";
import { setSearchTerm, setPageNumber } from "../../../application/features/applicant/applicantSlice";
import { useNavigate } from "react-router-dom";
import type { GetAllApplicantsDto } from "../../../domain/dto/applicant.dto";
import { Box, Grid, Typography } from "@mui/material";
import Dialog from "../common/dialog/Dialog";
import Modal from "../common/modal/Modal";
import { useAppSnackbar } from "../../../application/hooks/useAppSnackbar";
import { useForm } from "react-hook-form";
import { applicantLinkSchema, uploadResumeSchema, type ApplicantLinkFormData, type UploadResumeFormData } from "../../../domain/validations/applicantSchema";
import { zodResolver } from "@hookform/resolvers/zod";
import ControlledSelect from "../common/select/ControlledSelect";
import { fetchAllJobCodes } from "../../../application/features/job/jobThunk";
import ControlledInputFileUpload from "../common/inputFileUpload/ControlledInputFileUpload";
import { fetchUploadResume } from "../../../application/features/resume/resumeThunk";
import type { file } from "zod";

const ApplicantsList = () =>  {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();
    const { showMessage } = useAppSnackbar();
    const { allJobCodes } = useAppSelector((state) => state.job);
    const {applicants, trackSelectedApplicant, searchTerm, sortBy, sortDirection, pageNumber, pageSize, totalCount, loading} = useAppSelector((state) =>state.applicant);
    const [openDelete, setOpenDelete] = useState(false);
    const [selectedApplicantId, setSelectedApplicantId] = useState<number | null>(null);
    const [openLinkApplicant, setOpenLinkApplicant] = useState(false);
    const [openTrackApplicant, setOpenTrackApplicant] = useState(false);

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

    //Link applicant dialog box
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

        const result = await dispatch(linkApplicant(values));
        if (linkApplicant.fulfilled.match(result)) {
            showMessage(result.payload.message, "success");
            dispatch(fetchAllApplicants({ searchTerm, sortBy, sortDirection, pageNumber, pageSize }));
        }
        else {
            showMessage(result.payload as string, "error");
        }
        setOpenLinkApplicant(false);
    };

   //Track applicant modal
    const handleOpenApplicantTrack = async(id: number) => {
        setSelectedApplicantId(id);
        
        const result = await dispatch(trackApplicant(String(id)));
        if (trackApplicant.fulfilled.match(result)) {
            setOpenTrackApplicant(true);
        }
        else 
        {
            setSelectedApplicantId(null);
            setOpenTrackApplicant(false);
            showMessage(result.payload as string, "error");
            dispatch(fetchAllApplicants({ searchTerm, sortBy, sortDirection, pageNumber, pageSize }));
        }
    }

    const handleCloseApplicantTrack = () => {
        setSelectedApplicantId(null);
        setOpenTrackApplicant(false);
    }
    
    const trackApplicantDetails = [
        {label: "ID", value: trackSelectedApplicant?.applicantId},
        {label: "Applicant Name", value: trackSelectedApplicant?.applicantName},
        {label: "Job Code", value: trackSelectedApplicant?.jobCode},
        {label: "Status" , value: trackSelectedApplicant?.status},
    ];

    //Upload Resume
    //   const { control, handleSubmit, watch } = useForm<UploadResumeFormData>({ resolver: zodResolver(uploadResumeSchema),
    //     defaultValues: {
    //         applicantId: 0,
    //         file: undefined,
    //   }});
    //   const selectedResumeFile = watch('file');

    //   const onSubmit = async (data: UploadResumeFormData) => {
    //     const formData = new FormData();
    //     formData.append("applicantId", String(data.applicantId));
    //     if (data.file) {
    //         formData.append("file", data.file);
    //     }
    
    //     const result = await dispatch(fetchUploadResume(formData));
    //     if (fetchUploadResume.fulfilled.match(result)) {
    //       showMessage(result.payload.message, "success");
    //       navigate('/applicants');
    //     }
    //     else {
    //       showMessage(result.payload as string, "error");
    //     }
    //   };

    useEffect(() => {
        dispatch(fetchAllApplicants({ searchTerm, sortBy, sortDirection, pageNumber, pageSize }));
    }, [dispatch, searchTerm, sortBy, sortDirection,  pageNumber, pageSize]);

    useEffect(()=> {
        if(openLinkApplicant) {
           dispatch(fetchAllJobCodes());
        }
    }, [openLinkApplicant, dispatch])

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
            actionWidth={450}
            actions={(row) => (
            <>
                <Button label="Track Progress" variant="primary" styleType="text" type="button"
                    onClick={() => handleOpenApplicantTrack(row.id)}
                />
                <Button label="Link to Job" variant="primary" styleType="text" type="button"
                    onClick={() => handleOpenApplicantLink(row.id)}
                />
                <Button label="View" variant="primary" styleType="text" type="button" 
                    onClick={() => navigate(`/applicants/view/${row.id}`)}
                />
                <Button label="Edit" variant="primary" styleType="text" type="button" 
                    onClick={() => navigate(`/applicants/edit/${row.id}`)}
                />
                <Button label="Delete" variant="primary" styleType="text" type="button"
                    onClick={() => handleOpenDelete(row.id)}
                />
                {/* <form onSubmit={handleSubmit(onSubmit)}>
                    <ControlledInputFileUpload name="file"control={uploadControl} label="Upload Resume" accept=".pdf,.docx" multiple={false}/>
                    {selectedResumeFile && (
                        <Typography variant="body2" sx={{ pt: 1 }}>
                            Uploaded Resume File: {selectedResumeFile.file}
                        </Typography>
                    )}
                </form> */}
            </>
        )} />

        <Dialog 
            open={openDelete} 
            title="Delete Applicant"
            description={"Are you sure you want to delete this applicant? This action cannot be undone."}
            onClose={handleCloseDelete}
            onConfirm={handleConfirmDelete}
        />

        {/* Job Link Dialog */}
        <form>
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
        </form>

        {/* Track Applicant Progress */}
          <Modal 
                isOpen={openTrackApplicant} 
                title="Track Applicant Progress"
                children = {
                    <Box sx={{ p: 4 }}>
                        {trackApplicantDetails.map((item) => (
                            <Grid container spacing={2} columns={12}>
                                <Grid size={4}>
                                    <Typography>{item.label}:</Typography>
                                </Grid>
                                <Grid size={8}>
                                    <Typography sx={{ fontWeight:"bold" }}>{item.value}</Typography>
                                </Grid>
                            </Grid>
                        ))}
                    </Box>
                }
                onClose={handleCloseApplicantTrack}
            />
    </Box>)

};

export default ApplicantsList;