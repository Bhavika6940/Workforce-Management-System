import { Avatar , Typography, Box } from "@mui/material"
import { getUserFromToken } from "../../../infrastructure/api/decodeToken";

const ProfileCard = () => {
    const user = getUserFromToken();
    
    return (
        <Box display="flex" flexDirection="column" alignItems="center" textAlign="center" justifyContent="center" height="100%">
            <Avatar src="/avatar.png" alt="User Avatar" sx={{ width: 120, height: 120, mb: 2 }} />
            <Typography variant="h6" fontWeight="bold">{user?.username}</Typography>
        </Box>
    );    
};

export default ProfileCard;