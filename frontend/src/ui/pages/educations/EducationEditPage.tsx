import { useParams } from "react-router-dom";
import EducationEdit from "../../components/educations/EducationEdit";

const EducationEditPage = () => {
    const { id } = useParams<{ id: string}>();

    return <EducationEdit applicantId={id ?? "0"} />
};

export default EducationEditPage;