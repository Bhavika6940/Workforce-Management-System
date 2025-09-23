import { Container, Grid, Paper, Typography } from "@mui/material";
import ProfileCard from "../../components/profile/ProfileCard";
import ProfileDetails from "../../components/profile/ProfileDetails";

const ProfilePage = () => {
    return (
        <Container maxWidth="lg" sx={{ py: 4, bgcolor: "#fff" }}>
            <Typography variant="h4" fontWeight="bold" sx={{ pb: 2 }}>
                Profile
            </Typography>

            <Grid container spacing={3}>
                {/* Left Section */}
                <Grid size={{ xs: 12, md: 3 }}>
                    <Paper elevation={3} sx={{ p: 3, borderRadius: 3 }}>
                        <ProfileCard />
                    </Paper>
                </Grid>

                    {/* Right Section */}
                <Grid size={{ xs: 12, md: 9 }}>
                    <Paper  elevation={3} sx={{ p: 3, borderRadius: 3 }}>
                        <ProfileDetails />
                    </Paper>
                </Grid>
            </Grid>
        </Container>
    );
}

export default ProfilePage;