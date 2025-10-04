import { Box, Typography, Button } from '@mui/material';
import { useNavigate } from 'react-router-dom';

const UnauthorizedAccess = () => {
  const navigate = useNavigate();

  return (
    <Box textAlign="center" py={10} px={2}>
      <Typography variant="h3" color="warning.main">
        Access Denied
      </Typography>
      <Typography variant="body1" color="textSecondary" mb={4}>
        You do not have the necessary permissions to view this page. Please contact your administrator if you believe this is an error.
      </Typography>
      <Button variant="contained" color="primary" onClick={() => navigate('/')}>
        Go to Home
      </Button>
    </Box>
  );
};

export default UnauthorizedAccess;