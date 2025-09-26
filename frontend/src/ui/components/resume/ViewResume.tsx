import ButtonLink from "../common/buttonLink/ButtonLink";
import { useResume } from "../../../application/hooks/resume";

interface ResumeUploadProps {
    applicantId: number;
    label: string;
}

const ViewResume: React.FC<ResumeUploadProps> = ({ applicantId, label }) => {
  const { viewResume } = useResume();

  const handleViewClick = () => {
      viewResume(Number(applicantId), (url) => {
          window.open(url, "_blank"); // Opens the resume in a new tab
      });
  };

  return (
    <ButtonLink
        label={label}
        onClick={handleViewClick}
        variant="body1"
        sx={{ color: "primary.main", fontWeight: "bold" }}
      />
  );
};

export default ViewResume;