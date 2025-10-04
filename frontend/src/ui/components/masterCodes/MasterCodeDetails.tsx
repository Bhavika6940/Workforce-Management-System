import { useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { clearSelectedMasterCode } from "../../../application/features/masterCode/masterCodeSlice";
import { Box, Paper, Alert, Typography, Grid } from "@mui/material";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import Button from "../common/button/Button";
import CircularLoader from "../common/circularLoader/CircularLoader";
import { useMasterCodeActions } from "../../../application/hooks/masterCode";
import { useAuthorization } from "../../../application/hooks/useAuthorization";
import { PERMISSIONSCONSTANT } from "../../../domain/shared/constants";

const MasterCodeDetails = () => {
    const { id } = useParams<{ id: string}>();
    const navigate = useNavigate();
    const dispatch = useAppDispatch();
    const { fetchMasterCode } = useMasterCodeActions();
    const { hasPermissions } = useAuthorization();
    const { selectedMasterCode, loading, error, message } = useAppSelector((state) => state.masterCode);

    useEffect(() => {
        if(id) {
            fetchMasterCode(id);
        }
        return () => {
            dispatch(clearSelectedMasterCode());
        };
    }, [dispatch, fetchMasterCode, id]);

    if(loading) {
        return (
            <Box textAlign="center" mt={4}>
                <CircularLoader />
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
                <Alert severity="error">No master code details available</Alert>
            </Box>
        )
    }

    const masterCodeDetails = [
        {label: "ID", value: selectedMasterCode.id},
        {label: "Code Name", value: selectedMasterCode.codeName},
        {label: "Code Type", value: selectedMasterCode.codeType},
        {label: "Display Name" , value: selectedMasterCode.displayName},
        {label: "Sort Order", value: selectedMasterCode.sortOrder},
        {label: "Is Active", value: !!selectedMasterCode.isActive ? "Yes" : "No"}
    ];

    return (
        <Box  sx={{ p: 4 }}>
            <Paper elevation={3} sx={{ p: 3, borderRadius: 3 }}>
                <Grid size={{ xs: 12, md: 6 }}>
                    <Grid>
                        <Typography variant="subtitle1" color="text.primary" sx={{ pb: 3 }}>Master Code Details</Typography>
                    </Grid>
                    <Grid container spacing={2}>
                        {masterCodeDetails.map((item) => (
                            <Grid size={{ xs: 12, md: 6}}>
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
                    </Grid>
                    <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                        <Button 
                            label="Back to List" 
                            styleType="outlined" 
                            variant="primary" 
                            type="button" 
                            onClick={() => navigate(`/masterCodes`)}    
                        />
                        {hasPermissions(PERMISSIONSCONSTANT.MASTERCODE.UPDATE) &&
                            <Button
                                label="Edit"
                                styleType="contained"
                                variant="primary"
                                type="button"
                                onClick={() => navigate(`/mastercodes/edit/${selectedMasterCode.id}`)}
                            />
                        }
                    </Box>
                </Grid>
            </Paper>
        </Box>
    );
};

export default MasterCodeDetails;