import React from "react";
import EducationAdd from "../../components/educations/EducationAdd";
import { useParams } from "react-router-dom";

const EducationAddPage = () => {
    const { id } = useParams<{ id: string}>();
    const numApplicantId = Number(id);

    return <EducationAdd applicantId={numApplicantId} />
};

export default EducationAddPage;