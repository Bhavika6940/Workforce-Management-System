import { Container, Grid, Paper, Typography } from "@mui/material";
import ProfileCard from "../../components/profile/ProfileCard";
import ProfileDetails from "../../components/profile/ProfileDetails";

const ProfilePage = () => {
    return (
        <Container maxWidth="lg" sx={{ py: 4 }}>
            <Typography variant="h4" fontWeight="bold" sx={{ pb: 2 }}>
                Profile
            </Typography>

            <Grid container spacing={3}>
                {/* Left Section */}
                <Grid size={{ xs: 12, md: 3 }}>
                    <Paper elevation={3} sx={{ p: 3, borderRadius: 3 }} style={{ height: 300 }}>
                        <ProfileCard />
                    </Paper>
                </Grid>

                {/* Right Section */}
                <Grid size={{ xs: 12, md: 9 }}>
                    <Paper elevation={3} sx={{ p: 3, borderRadius: 3 }} style={{ minHeight: 300 }}>
                        <ProfileDetails />
                    </Paper>
                </Grid>
            </Grid>
        </Container>
    );
}

export default ProfilePage;