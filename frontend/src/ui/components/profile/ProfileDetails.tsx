import { Box, Grid, Typography } from "@mui/material";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import { useEffect } from "react";
import { clearSelectedUser } from "../../../application/features/user/userSlice";
import { getUserFromToken } from "../../../infrastructure/api/decodeToken";
import { useAccountActions } from "../../../application/hooks/account";

const ProfileDetails = () => {
    const dispatch = useAppDispatch();

    const user = getUserFromToken();
    const id = user?.id;
    const { fetchUserProfile } = useAccountActions();
    const { selectedUserProfile } = useAppSelector((state) => state.account);
    
     useEffect(() => {
          if(id) {
              fetchUserProfile(id);
          }
          return () => {
              dispatch(clearSelectedUser());
          };
      }, [dispatch, fetchUserProfile, id]);
    
    const userDetails = [
        {label: "Username", value: selectedUserProfile?.username},
        {label: "Email", value: selectedUserProfile?.email},
        {label: "First Name", value: selectedUserProfile?.firstName},
        {label: "Last Name" , value: selectedUserProfile?.lastName},
        {label: "Roles", value: selectedUserProfile?.roles.map(r => r.displayName).join(",") },
    ];

    return (
    <Box>
        <Grid>
            <Typography variant="subtitle1" color="text.primary" sx={{ pb: 3 }}>Bio & OtherDetails</Typography>
        </Grid>
        <Grid container spacing={2}>
            {userDetails.map((item) => (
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
    </Box>

);

};

export default ProfileDetails;