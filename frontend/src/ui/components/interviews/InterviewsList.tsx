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

const InterviewsList = () =>  {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();
    const { showMessage } = useAppSnackbar();
    const { deleteInterview, fetchAllFilterInterviews }  = useInterviewActions();
    const {interviews, searchTerm, sortBy, sortDirection, pageNumber, pageSize, totalCount, loading} = useAppSelector((state) =>state.interview);
    const [openDelete, setOpenDelete] = useState(false);
    const [selectedInterviewId, setSelectedInterviewId] = useState<number | null>(null);

    const rows = interviews.flatMap((interviewSchedule: any) => 
        interviewSchedule.interviewRounds.map((round: any, index: number) => ({
            interviewScheduleId: interviewSchedule.id,
            applicantName: interviewSchedule.applicantName,
            jobCode: interviewSchedule.jobCode,

            //Interview round fields
            interviewRoundId: round.id,
            interviewRoundNumber: round.interviewRoundNumber,
            interviewerName: round.interviewerName,
            interviewDateFormatted: round.interviewDateFormatted,
            interviewDetails: round.interviewDetails,
            feedback: round.feedbcak || '-',
            rating: round.rating || '-',
            status: round.status
    })));

    //Show ID's on grid as incremented numbers 
    const numberedRows = rows.map((row, index) => ({
        id: index + 1,
        ...row
    }))
    
    const handlePageChange = (newPage: number) => {
        dispatch(setPageNumber(newPage));
    }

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

    const columns: GridColDef[] = [
        { field: 'id', headerName: 'ID', width: 50 },
        { field: 'applicantName', headerName: 'Applicant Name', width: 250 },
        { field: 'jobCode', headerName: 'Job Code', width: 150 },
        { field: 'interviewRoundNumber', headerName: 'Round Number', width: 200 },
        { field: 'interviewerName', headerName: 'Interviewer Name', width: 200 },
        { field: 'interviewDateFormatted', headerName: 'Interview Date', width: 200 },
        { field: 'interviewDetails', headerName: 'Interview Details', width: 200 },
        { field: 'feedback', headerName: 'Feedback', width: 200 },
        { field: 'rating', headerName: 'Rating', width: 200 },
        { field: 'status', headerName: 'Status', width: 200 },
    ];
    
    useEffect(() => {
       fetchAllFilterInterviews({ searchTerm, sortBy, sortDirection, pageNumber, pageSize });
    }, [dispatch, fetchAllFilterInterviews, searchTerm, sortBy, sortDirection,  pageNumber, pageSize]);

    return (
    <Box sx={{ px: 2, py: 1 }}>
        <Grid container sx={{ py: 1 }}>
            <Grid size={{ xs: 12, md: 6 }}>
                <Typography variant="h6" >Interviews</Typography>
            </Grid>
            <Grid size={{ xs: 12, md: 6 }} className="textAlignResponsive">
                <Button 
                    label="Add New" 
                    styleType="contained" 
                    variant="primary" 
                    type="button" 
                    onClick={() => navigate("/interviews/add")}
                />
            </Grid>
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
            actions={(row) => (
            <>
                <Button label="View" variant="primary" styleType="text" type="button" 
                    onClick={() => navigate(`/interviews/view/${row.interviewScheduleId}/${row.interviewRoundNumber}`)}
                />
                <Button label="Edit" variant="primary" styleType="text" type="button" 
                    onClick={() => navigate(`/interviews/edit/${row.interviewScheduleId}/${row.interviewRoundNumber}`)}
                />
                <Button label="Delete" variant="primary" styleType="text" type="button"
                    onClick={() => handleOpenDelete(row.interviewRoundId)}
                />
            </>
        )} />

        <Dialog 
            open={openDelete} 
            title="Delete Interview"
            description={"Are you sure you want to delete this interview? This action cannot be undone."}
            onClose={handleCloseDelete}
            onConfirm={handleConfirmDelete}
        />
    </Box>)

};

export default InterviewsList;