import React from "react";
import EducationDetails from "../../components/educations/EducationDetails";
import { useParams } from "react-router-dom";

const EducationViewPage = () => {
    const { id } = useParams<{ id: string}>();

    return <EducationDetails id={id ?? "0"} />
};

export default EducationViewPage;