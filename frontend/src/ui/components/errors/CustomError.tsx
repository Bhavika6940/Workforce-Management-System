import { Box, Typography, Button } from '@mui/material';
import { useNavigate } from 'react-router-dom';

const CustomError= () => {
  const navigate = useNavigate();

  return (
    <Box textAlign="center" py={10} px={2}>
      <Typography variant="h3" color="error" gutterBottom>
        Something went wrong.
      </Typography>
      <Typography variant="body1" color="textSecondary" mb={4}>
        An unexpected error occurred. Please try again later or contact support if the issue persists.
      </Typography>
      <Button variant="contained" color="primary" onClick={() => navigate('/')}>
        Go to Home
      </Button>
    </Box>
  );
};

export default CustomError;