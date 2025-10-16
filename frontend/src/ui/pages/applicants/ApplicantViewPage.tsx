import React from "react";
import { useParams } from "react-router-dom";
import { Typography } from "@mui/material";
import CustomTabs from "../../components/common/customTabs/customTabs";
import EducationDetails from "../../components/educations/EducationDetails";
import ApplicantDetails from "../../components/applicants/ApplicantDetails";

const tabs = {
  APPLICANT: "applicant",
  EDUCATION: "education"
}

const ApplicantViewPage = () => {

    const { id } = useParams<{ id: string}>();
    if (!id) return <Typography variant="h3">Invalid Applicant ID</Typography>;

    const tabItems = [
        { label: 'Applicant Details', value: tabs.APPLICANT, content:
        (
            <ApplicantDetails id={id} />
        )},
        { label: 'Education Details', value: tabs.EDUCATION, content: 
        (
            <EducationDetails id={id} />
        )},
    ];

  return <CustomTabs tabs={tabItems} defaultValue="applicant" />;
};

export default ApplicantViewPage;