import React from "react";
import { useNavigate, useParams } from "react-router-dom";
import { Typography } from "@mui/material";
import ApplicantEdit from "../../components/applicants/ApplicantEdit";
import CustomTabs from "../../components/common/customTabs/customTabs";
import UploadCoverLetter from "../../components/coverLetter/UploadCoverLetter";
import UploadResume from "../../components/resume/UploadResume";

const ApplicantEditPage = () => {
    const navigate = useNavigate();

    const { id } = useParams<{ id: string}>();
    const applicantId = Number(id);

    if (!id) return <Typography variant="h3">Invalid Applicant ID</Typography>;

    const tabItems = [
        { label: 'Applicant Details', value: 'applicant', content:
        (
            <ApplicantEdit id={id} />
        )},
        { label: 'Resume', value: 'resume', content: 
        (
            <UploadResume applicantId={applicantId} onUploaded={() => navigate("/applicants")} />
        )},
        { label: 'Cover Letters', value: 'coverLetter', content: 
        (
            <UploadCoverLetter applicantId={applicantId} onUploaded={() => navigate("/applicants")} />
        )},
    ];

  return <CustomTabs tabs={tabItems} defaultValue="applicant" />;
};

export default ApplicantEditPage;