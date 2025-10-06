import { useEffect, useState } from "react";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import DataTableGrid from "../common/dataTableGrid/DataTableGrid";
import Button from "../common/button/Button";
import Input from "../common/input/Input";
import type { GridColDef } from "@mui/x-data-grid";
import { setSearchTerm, setPageNumber } from "../../../application/features/interview/interviewSlice";
import { useNavigate } from "react-router-dom";
import type { FlatDataGridInterviewsDto } from "../../../domain/dto/interview.dto";
import { Box, Grid, Typography } from "@mui/material";
import Dialog from "../common/dialog/Dialog";
import { useAppSnackbar } from "../../../application/hooks/useAppSnackbar";
import { useInterviewActions } from "../../../application/hooks/interview";
import ControlledInput from "../common/input/ControlledInput";
import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import { type InterviewFeedbackFormData, interviewFeedbackSchema } from "../../../domain/validations/interviewSchema";
import Modal from "../common/modal/Modal";
import { useAuthorization } from "../../../application/hooks/useAuthorization";
import { PERMISSIONSCONSTANT } from "../../../domain/shared/constants";

const InterviewsList = () =>  {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();
    const { showMessage } = useAppSnackbar();
    const { addInterviewFeedback ,deleteInterview, fetchAllFilterInterviews }  = useInterviewActions();
    const { hasPermissions } = useAuthorization();
    const {interviews, searchTerm, sortBy, sortDirection, pageNumber, pageSize, totalCount, loading} = useAppSelector((state) =>state.interview);
    const [openDelete, setOpenDelete] = useState(false);
    const [openAddFeedback, setOpenAddFeedback] = useState(false);
    const [openViewFeedback, setOpenViewFeedback] = useState(false);
    const [selectedInterviewId, setSelectedInterviewId] = useState<number | null>(null);
    const [selectedInterviewRow, setSelectedInterviewRow] = useState<FlatDataGridInterviewsDto | null>(null);
    
    const rows = interviews.flatMap((interviewSchedule: any) => 
        interviewSchedule.interviewRounds.map((round: any, index: number) => ({
            id: interviewSchedule.id,
            applicantName: interviewSchedule.applicantName,
            jobCode: interviewSchedule.jobCode,

            //Interview round fields
            interviewRoundId: round.id,
            interviewRoundNumber: round.interviewRoundNumber,
            interviewerName: round.interviewerName,
            interviewStartDateFormatted: round.interviewStartDateFormatted,
            interviewEndDateFormatted: round.interviewEndDateFormatted,
            interviewDetails: round.interviewDetails,
            feedback: round.feedback,
            rating: round.rating,
            status: round.status
    })));

    //Data Grid Columns (Show ID's on grid as incremented numbers) 
    const numberedRows = rows.map((row, index) => ({
        dataGridId: index + 1,
        ...row
    }))
    
    const columns: GridColDef[] = [
        { field: 'dataGridId', headerName: 'Sr No.', width: 75 },
        { field: 'applicantName', headerName: 'Applicant Name', width: 250 },
        { field: 'jobCode', headerName: 'Job Code', width: 150 },
        { field: 'interviewRoundNumber', headerName: 'Round Number', width: 100 },
        { field: 'interviewerName', headerName: 'Interviewer Name', width: 200 },
        { field: 'interviewStartDateFormatted', headerName: 'Interview Start Date', width: 200 },
        { field: 'interviewEndDateFormatted', headerName: 'Interview End Date', width: 200 },
        { field: 'interviewDetails', headerName: 'Interview Details', width: 200 },
        { field: 'feedback', headerName: 'Feedback', width: 200 },
        { field: 'rating', headerName: 'Rating', width: 100 },
        { field: 'status', headerName: 'Status', width: 200 },
    ];
    
    const handlePageChange = (newPage: number) => {
        dispatch(setPageNumber(newPage));
    }

    //Delete Operation 
    const handleOpenDelete = async(id: number) => {
        setSelectedInterviewId(id);
        setOpenDelete(true);
    }

    const handleCloseDelete = () => {
        setSelectedInterviewId(null);
        setOpenDelete(false);
    }

    const handleConfirmDelete = async () => {
        if(!selectedInterviewId) return;

        const result = await deleteInterview(selectedInterviewId);
        if(result.success) {
            showMessage(result.message, "success");
            fetchAllFilterInterviews({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
        } 
        else {
            showMessage(result.message, "error");
        }
        setOpenDelete(false);
    }

    //Add Feeback Operation
    const { control, trigger, reset, getValues }  = useForm<InterviewFeedbackFormData>({ resolver: zodResolver(interviewFeedbackSchema),
        defaultValues: {
            id: 0,
            feedback: '',
            rating: '',
        }
    });

    const isFeedbackSubmitted = !!selectedInterviewRow?.feedback || !!selectedInterviewRow?.rating;

    const handleOpenFeedback = async(row: FlatDataGridInterviewsDto) => {
        setSelectedInterviewRow(row);
        setOpenAddFeedback(true);
    }

    const handleCloseFeedback = () => {
        setSelectedInterviewRow(null);
        setOpenAddFeedback(false);
    }

    const handleConfirmFeedback = async () => {

        const isValid = await trigger();
        if(!isValid) return;
        if(!selectedInterviewRow) return;

        const values = getValues();
        const result = await addInterviewFeedback(values);
        if(result.success) {
            showMessage(result.message, "success");
            fetchAllFilterInterviews({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
        } 
        else {
            showMessage(result.message, "error");
        }
        setOpenAddFeedback(false);
    }

    //View Feedback Operation
    const handleOpenViewFeedback = async(row: FlatDataGridInterviewsDto) => {
        setSelectedInterviewRow(row);
        setOpenViewFeedback(true);
    }

    const handleCloseViewFeedback = () => {
        setSelectedInterviewRow(null);
        setOpenViewFeedback(false);
    }
    
    const viewFeedbackDetails = [
        {label: "Feedback", value: selectedInterviewRow?.feedback},
        {label: "Rating", value: selectedInterviewRow?.rating},
    ];
    
    useEffect(() => {
       fetchAllFilterInterviews({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
    }, [dispatch, fetchAllFilterInterviews, searchTerm, sortBy, sortDirection,  pageNumber, pageSize]);

    useEffect(() => {
        if(selectedInterviewRow) {
            reset({
                id: selectedInterviewRow.interviewRoundId ?? 0,
                feedback: selectedInterviewRow.feedback ?? "",
                rating: selectedInterviewRow.rating ?? "",
            })
        }
    }, [selectedInterviewRow, reset]);

    return (
    <Box sx={{ px: 2, py: 1 }}>
        <Grid container sx={{ py: 1 }}>
            <Grid size={{ xs: 12, md: 6 }}>
                <Typography variant="h6" >Interviews</Typography>
            </Grid>
            {hasPermissions(PERMISSIONSCONSTANT.INTERVIEWSCHEDULE.CREATE) &&
                <Grid size={{ xs: 12, md: 6 }} className="textAlignResponsive">
                    <Button
                        label="Schedule Interview"
                        styleType="contained"
                        variant="primary"
                        type="button"
                        onClick={() => navigate("/interviews/add")}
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
        <DataTableGrid<FlatDataGridInterviewsDto>
            rows={numberedRows}
            columns={columns}
            totalRows={totalCount}
            currentPage={pageNumber}
            pageSize={pageSize}
            onPageChange={handlePageChange}
            actionWidth={350}
            actions={(row) => (
            <>
                {hasPermissions(PERMISSIONSCONSTANT.INTERVIEWSCHEDULE.FEEDBACK) &&
                    <Button
                        label={row.feedback || row.rating ? "View Feedback" : "Add Feedback"}
                        variant="primary"
                        styleType="text"
                        type="button"
                        onClick={row.feedback || row.rating ? () => handleOpenViewFeedback(row) : () => handleOpenFeedback(row)}
                    />
                }
                {hasPermissions(PERMISSIONSCONSTANT.INTERVIEWSCHEDULE.VIEW) &&
                    <Button
                        label="View"
                        variant="primary"
                        styleType="text" type="button"
                        onClick={() => navigate(`/interviews/view/${row.id}/${row.interviewRoundNumber}`)}
                    />
                }
                {hasPermissions(PERMISSIONSCONSTANT.INTERVIEWSCHEDULE.UPDATE) &&
                    <Button
                        label="Edit"
                        variant="primary"
                        styleType="text"
                        type="button"
                        onClick={() => navigate(`/interviews/edit/${row.id}/${row.interviewRoundNumber}`)}
                    />
                }
                {hasPermissions(PERMISSIONSCONSTANT.INTERVIEWSCHEDULE.DELETE) &&
                    <Button
                        label="Delete"
                        variant="primary"
                        styleType="text"
                        type="button"
                        onClick={() => handleOpenDelete(row.interviewRoundId)}
                    />
                }
            </>
        )} />

        {/* Delete Dialog Box */}
        <Dialog 
            open={openDelete} 
            title="Delete Interview"
            description={"Are you sure you want to delete this interview? This action cannot be undone."}
            onClose={handleCloseDelete}
            onConfirm={handleConfirmDelete}
        />

        {/*Add Feedback Dialog Box */}
        <Dialog 
            open={openAddFeedback} 
            title="Add Interview Round Feedback"
            content = {
                <Grid container>
                    <Grid size={{ xs: 12, md: 12 }}>
                        <ControlledInput name="feedback" control={control} label="Feedback" disabled={isFeedbackSubmitted} required fullWidth/>
                    </Grid> 
                    <Grid size={{ xs: 12, md: 12 }}>
                        <ControlledInput name="rating" control={control} label="Rating" disabled={isFeedbackSubmitted} required fullWidth/>
                    </Grid>
                </Grid>
            }
            disabled={isFeedbackSubmitted}
            onClose={handleCloseFeedback}
            onConfirm={handleConfirmFeedback}
        />
        
        {/*View Feedback Modal */}
        <Modal 
            isOpen={openViewFeedback} 
            title="View Feedback"
            children = {
                <Box>
                    {viewFeedbackDetails.map((item) => (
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
            onClose={handleCloseViewFeedback}
        />
    </Box>)

};

export default InterviewsList;