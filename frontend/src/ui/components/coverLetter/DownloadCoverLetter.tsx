import React from "react";
import ButtonLink from "../common/buttonLink/ButtonLink";
import { useCoverLetter } from "../../../application/hooks/coverLetter";

export interface DownloadCoverLetterProps {
    applicantId: number;
    label: string
}

const DownloadCoverLetter: React.FC<DownloadCoverLetterProps> = ({ applicantId, label }) => {
    const { downloadCoverLetter } = useCoverLetter();
    
    const handleDownloadCoverLetter = async (applicantId: number) => {
        downloadCoverLetter(Number(applicantId)); 
    };

    return(
        <ButtonLink
            label={label}
            onClick={() => handleDownloadCoverLetter(applicantId)}
            variant="body1"
            sx={{ color: "primary.main", fontWeight: "bold" }}
        /> 
    );
};

export default DownloadCoverLetter;