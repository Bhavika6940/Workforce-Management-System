import { useEffect, useState } from "react";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import { deleteRole, fetchAllRoles } from "../../../application/features/role/roleThunk";
import Button from "../common/button/Button";
import { useNavigate } from "react-router-dom";
import { Accordion, AccordionDetails, AccordionSummary, Box, Grid, Paper, Typography } from "@mui/material";
import Dialog from "../common/dialog/Dialog";
import { useAppSnackbar } from "../../../application/hooks/useAppSnackbar";
import ExpandMoreIcon from '@mui/icons-material/ExpandMore';
import Checkbox from "../common/checkbox/Checkbox";

const RolesList = () =>  {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();
    const { showMessage } = useAppSnackbar();
    const {roles} = useAppSelector((state) =>state.role);
    const [openDelete, setOpenDelete] = useState(false);
    const [selectedRoleId, setSelectedRoleId] = useState<number | null>(null);

    useEffect(() => {
        dispatch(fetchAllRoles());
    }, [dispatch]);

    const handleOpenDelete = async(id: number) => {
        setSelectedRoleId(id);
        setOpenDelete(true);
    }

    const handleCloseDelete = () => {
        setSelectedRoleId(null);
        setOpenDelete(false);
    }

    const handleConfirmDelete = async () => {
        if(!selectedRoleId) return;
        const result = await dispatch(deleteRole(selectedRoleId)).unwrap();

        if(result.success) {
            showMessage(result.message, "success");
            dispatch(fetchAllRoles());
        } 
        else {
            showMessage(result.message, "error");
        }
        setOpenDelete(false);
    }

    return (
    <Box sx={{ p: 2, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <Paper elevation={3} sx={{ p: 2, borderRadius: 2, width: "100%",  textAlign: "left" }}>
            <Typography variant="h6" >Roles</Typography>
            {/* <Box sx={{ pt: 2, pb: 2 }}>
                <Button 
                    label="Add New Role" 
                    styleType="contained" 
                    variant="primary" 
                    type="button" 
                    onClick={() => navigate("/roles/add")}
                />
            </Box> */}

            {roles && roles.map(role => (
                <Accordion key={role.id} sx={{ mt: 2}}>
                    <AccordionSummary expandIcon={<ExpandMoreIcon />} >
                    <Typography>{role.displayName}</Typography>
                    </AccordionSummary>
                    <AccordionDetails>
                        <Grid container spacing={2}>
                            {role.permissions.length === 0 ? 
                                (<Typography color="textSecondary">No permission assigned</Typography>) 
                            : (role?.permissions?.map(permission => (
                                <Grid size={{ xs: 12, md: 4 }} >
                                    <Checkbox
                                        label={`${permission.name} - ${permission.displayName}`}
                                        key={permission.permissionId}
                                        disabled={true} 
                                        checked={permission.isActive}      
                                    />
                                </Grid>
                                ))
                               )
                            }
                        </Grid>
                        <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "left", alignItems:"center"}}>
                            <Button label="View" variant="primary" styleType="contained" type="button" 
                                onClick={() => navigate(`/roles/view/${role.id}`)}
                            />
                            <Button label="Edit" variant="primary" styleType="contained" type="button" 
                                onClick={() => navigate(`/roles/edit/${role.id}`)}
                            />
                            <Button label="Delete" variant="primary" styleType="contained" type="button"
                                onClick={() => handleOpenDelete(role.id)}
                            />
                        </Box>
                    </AccordionDetails>
                </Accordion>
               ))
            }

        </Paper>

        <Dialog 
            open={openDelete} 
            title="Delete Role"
            description={"Are you sure you want to delete this role? This action cannot be undone."}
            onClose={handleCloseDelete}
            onConfirm={handleConfirmDelete}
        />
    </Box>
    )

};

export default RolesList;