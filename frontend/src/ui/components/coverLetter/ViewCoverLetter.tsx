import ButtonLink from "../common/buttonLink/ButtonLink";
import { useCoverLetter } from "../../../application/hooks/coverLetter";

interface CoverLetterUploadProps {
    applicantId: number;
    label: string;
}

const ViewCoverLetter: React.FC<CoverLetterUploadProps> = ({ applicantId, label }) => {
  const { viewCoverLetter } = useCoverLetter();

  const handleViewClick = () => {
      viewCoverLetter(Number(applicantId), (url) => {
          window.open(url, "_blank"); // Opens the coverLetter in a new tab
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


export default ViewCoverLetter;