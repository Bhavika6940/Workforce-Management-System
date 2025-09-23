import { Box, Grid } from '@mui/material';
import { useNavigate, useParams } from 'react-router-dom';
import CustomTabs from '../common/customTabs/customTabs';
import UploadResume from '../resume/UploadResume';
import UploadCoverLetter from '../coverLetter/UploadCoverLetter';
import ApplicantEditDetailsForm from '../applicants/ApplicantForm';
import ViewResume from '../resume/ViewResume';
import ViewCoverLetter from '../coverLetter/ViewCoverLetter';
import DownloadResume from '../resume/DownloadResume';
import DownloadCoverLetter from '../coverLetter/DownloadCoverLetter';

const ApplicantEdit = () => {

    const { id } = useParams<{ id: string}>();
    const applicantId = Number(id);
    const navigate = useNavigate();

    if (!id) return <div>Invalid student ID</div>;

    const tabItems = [
    { label: 'Applicant Details', value: 'personal', content:
    (
        <ApplicantEditDetailsForm id={id} />
    )},
    { label: 'Resume & Cover Letters', value: 'document', content: 
    (
        <Box gap={1} sx={{ p: 5, display: "flex", justifyContent: "center", alignItems:"center"}}>
            <Grid size={12}>
                <UploadResume applicantId={applicantId} onUploaded={() => navigate("/applicants")} />
            </Grid>
            <Grid size={12}>
                <UploadCoverLetter applicantId={applicantId} onUploaded={() => navigate("/applicants")} />
            </Grid>
            {/* <Grid size={12}>
                <ViewResume label="View Resume" applicantId={applicantId} />
            </Grid>
            <Grid size={12}>
                <DownloadResume label="Download Resume" applicantId={applicantId} />
            </Grid>
            <Grid>
                <ViewCoverLetter label="View Cover Letter" applicantId={applicantId} />
            </Grid>
            <Grid size={12}>
                <DownloadCoverLetter label="Download Cover Letter" applicantId={applicantId} />
            </Grid> */}
        </Box>
    )},
  ];

  return <CustomTabs tabs={tabItems} defaultValue="personal" />;

};

export default ApplicantEdit;