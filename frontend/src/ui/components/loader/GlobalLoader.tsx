import { Box, Grid, Typography } from "@mui/material";
import { useAppSelector } from "../../../application/store/hook"
import CircularLoader from "../common/circularLoader/CircularLoader";

export const GlobalLoader = () => {
    const loadingCount = useAppSelector((state) => state.loading.loadingCount)

    if(loadingCount === 0) return null;


    return(
        <Box
            sx={{ 
                position:"fixed", 
                top: 0, 
                left: 0, 
                width:"100%",
                height:"100%",
                justifyContent:"center",
                alignItems:"center",
                backgroundColor: "rgba(255,255,255,0.5)",
                zIndex: 2000
            }}
        >
            <Grid container gap={2}>
                <Grid size={12}>
                    <Typography color="primary.main" variant="h5" >Please wait while loading.</Typography>
                </Grid>
                <Grid size={12}>
                    <CircularLoader 
                        size={350}  
                        thickness={5}
                        color="primary"
                        centered={true}
                    />
                </Grid>
            </Grid>
         
        </Box>
    )
}