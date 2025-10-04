import { useEffect, useState } from "react";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import Button from "../common/button/Button";
import { useNavigate } from "react-router-dom";
import { Accordion, AccordionDetails, AccordionSummary, Box, Grid, Typography } from "@mui/material";
import Dialog from "../common/dialog/Dialog";
import { useAppSnackbar } from "../../../application/hooks/useAppSnackbar";
import ExpandMoreIcon from '@mui/icons-material/ExpandMore';
import Checkbox from "../common/checkbox/Checkbox";
import { useRoleActions } from "../../../application/hooks/role";
import { useAuthorization } from "../../../application/hooks/useAuthorization";
import { PERMISSIONSCONSTANT } from "../../../domain/shared/constants";

const RolesList = () =>  {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();

    const { showMessage } = useAppSnackbar();
    const { fetchAllRoles, deleteRole } = useRoleActions();
    const { hasPermissions } = useAuthorization();
    const {roles} = useAppSelector((state) =>state.role);
    const [openDelete, setOpenDelete] = useState(false);
    const [selectedRoleId, setSelectedRoleId] = useState<number | null>(null);

    useEffect(() => {
        fetchAllRoles();
    }, [dispatch, fetchAllRoles]);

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
        const result = await deleteRole(selectedRoleId);

        if(result.success) {
            showMessage(result.message, "success");
            fetchAllRoles();
        } 
        else {
            showMessage(result.message, "error");
        }
        setOpenDelete(false);
    }

    return (
    <Box sx={{ px: 2, py : 2 }}>
        <Grid container sx={{ py: 1 }}>
            <Grid size={{ xs: 12, md: 6 }}>
                <Typography variant="h6" >Roles</Typography>
            </Grid>
            {hasPermissions(PERMISSIONSCONSTANT.ROLE.CREATE) &&
                <Grid size={{ xs: 12, md: 6 }} className="textAlignResponsive">
                {/* 
                    <Button 
                        label="Add New" 
                        styleType="contained" 
                        variant="primary" 
                        type="button" 
                        onClick={() => navigate("/roles/add")}
                    />
                */}
            </Grid> 
            }
           
        </Grid>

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
                        {hasPermissions(PERMISSIONSCONSTANT.ROLE.VIEW) &&
                        <Button 
                            label="View"
                            variant="primary" 
                            styleType="contained" 
                            type="button" 
                            onClick={() => navigate(`/roles/view/${role.id}`)}
                        />
                        }
                        {hasPermissions(PERMISSIONSCONSTANT.ROLE.UPDATE) &&
                            <Button 
                                label="Edit" 
                                variant="primary" 
                                styleType="contained" 
                                type="button" 
                                onClick={() => navigate(`/roles/edit/${role.id}`)}
                            />
                        }
                        {hasPermissions(PERMISSIONSCONSTANT.ROLE.DELETE) &&
                            <Button 
                                label="Delete" 
                                variant="primary" 
                                styleType="contained" 
                                type="button"
                                onClick={() => handleOpenDelete(role.id)}
                            />
                        }
                    </Box>
                </AccordionDetails>
            </Accordion>
            ))
        }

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