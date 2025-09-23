import { Box, Grid, Typography } from "@mui/material";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import { useEffect } from "react";
import { fetchUser } from "../../../application/features/user/userThunk";
import { clearSelectedUser } from "../../../application/features/user/userSlice";
import { getUserFromToken } from "../../../infrastructure/api/decodeToken";

const ProfileDetails = () => {
    const user = getUserFromToken();
    const id = user?.id;
    const dispatch = useAppDispatch();
    const { selectedUser } = useAppSelector((state) => state.user);
    
     useEffect(() => {
          if(id) {
              dispatch(fetchUser(id));
          }
          return () => {
              dispatch(clearSelectedUser());
          };
      }, [id, dispatch]);
    
    const userDetails = [
        {label: "Id", value: selectedUser?.id},
        {label: "Username", value: selectedUser?.username},
        {label: "First Name", value: selectedUser?.firstName},
        {label: "Last Name" , value: selectedUser?.lastName},
        {label: "Email", value: selectedUser?.email},
        {label: "Roles", value: selectedUser?.roles.map(r => r.displayName).join(",") },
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