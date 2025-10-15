import React from "react";
import { useNavigate, useParams } from "react-router-dom";
import { Typography } from "@mui/material";
import ApplicantEdit from "../../components/applicants/ApplicantEdit";
import CustomTabs from "../../components/common/customTabs/customTabs";
import UploadCoverLetter from "../../components/coverLetter/UploadCoverLetter";
import UploadResume from "../../components/resume/UploadResume";
import EducationEdit from "../../components/educations/EducationEdit";

const tabs = {
  APPLICANT: "applicant",
  EDUCATION: "education",
  RESUME: "resume",
  COVERLETTER: "coverLetter"
}

const ApplicantEditPage = () => {
    const navigate = useNavigate();

    const { id } = useParams<{ id: string}>();
    const applicantId = Number(id);

    if (!id) return <Typography variant="h3">Invalid Applicant ID</Typography>;

    const tabItems = [
        { label: 'Applicant Details', value: tabs.APPLICANT, content:
        (
            <ApplicantEdit id={id} />
        )},
        { label: 'Education Details', value: tabs.EDUCATION, content: 
        (
            <EducationEdit applicantId={id} />
        )},
        { label: 'Resume', value: tabs.RESUME, content: 
        (
            <UploadResume applicantId={applicantId} onUploaded={() => navigate("/applicants")} />
        )},
        { label: 'Cover Letters', value: tabs.COVERLETTER, content: 
        (
            <UploadCoverLetter applicantId={applicantId} onUploaded={() => navigate("/applicants")} />
        )},
    ];

  return <CustomTabs tabs={tabItems} defaultValue="applicant" />;
};

export default ApplicantEditPage;