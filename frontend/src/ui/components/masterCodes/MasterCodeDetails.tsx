import { useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { fetchMasterCode } from "../../../application/features/masterCode/masterCodeThunk";
import { clearSelectedMasterCode } from "../../../application/features/masterCode/masterCodeSlice";
import { Box, Paper, CircularProgress, Alert, Typography, Grid } from "@mui/material";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import Button from "../common/button/Button";

const MasterCodeDetails = () => {
    const { id } = useParams<{ id: string}>();
    const navigate = useNavigate();
    const dispatch = useAppDispatch();
    const { selectedMasterCode, loading, error, message } = useAppSelector((state) => state.masterCode);

    useEffect(() => {
        if(id) {
            dispatch(fetchMasterCode(id));
        }
        return () => {
            dispatch(clearSelectedMasterCode());
        };
    }, [id, dispatch]);

    if(loading) {
        return (
            <Box textAlign="center" mt={4}>
                <CircularProgress />
            </Box>
        );
    }

    if(error) {
        return (
            <Box textAlign="center" mt={4}>
                <Alert severity="error">{message}</Alert>
            </Box>
        );
    }

    if(!selectedMasterCode) {
        return (
            <Box textAlign="center" mt={4}>
                <Alert severity="error">No masterCode details available</Alert>
            </Box>
        )
    }

    const masterCodeDetails = [
        {label: "ID", value: selectedMasterCode.id},
        {label: "MasterCode Code", value: selectedMasterCode.masterCodeCode},
        {label: "Title", value: selectedMasterCode.title},
        {label: "Department" , value: selectedMasterCode.department},
        {label: "Location", value: selectedMasterCode.location},
        {label: "Description", value: selectedMasterCode.masterCodeDescription },
        {label: "Salary", value: selectedMasterCode.salary },
        {label: "Status", value: selectedMasterCode.status }
    ];

    return (
    <Box sx={{ p: 2, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <Paper elevation={3} sx={{ p: 4, width: 550, borderRadius: 2, textAlign: "left" }}>
            <Typography variant="h5" gutterBottom sx={{ pb: 2, textAlign: "center"}}>
                MasterCode Details
            </Typography>
            
            {masterCodeDetails.map((item) => (
                <Grid container spacing={2} columns={12}>
                    <Grid size={4}>
                        <Typography>{item.label}:</Typography>
                    </Grid>
                    <Grid size={8}>
                        <Typography sx={{ fontWeight:"bold" }}>{item.value}</Typography>
                    </Grid>
                </Grid>
            ))}

            <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                <Button 
                    label="Edit" 
                    styleType="contained" 
                    variant="primary" 
                    type="button" 
                    onClick={() => navigate(`/masterCodes/edit/${selectedMasterCode.id}`)}
                />
                <Button 
                    label="Back to List" 
                    styleType="outlined" 
                    variant="primary" 
                    type="button" 
                    onClick={() => navigate(`/masterCodes`)}    
                />
            </Box>
        </Paper>
    </Box>
    );
};

export default MasterCodeDetails;