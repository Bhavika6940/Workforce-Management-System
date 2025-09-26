import React from "react";
import ButtonLink from "../common/buttonLink/ButtonLink";
import { useResume } from "../../../application/hooks/resume";

export interface DownloadResumeProps {
    applicantId: number;
    label: string
}

const DownloadResume: React.FC<DownloadResumeProps> = ({ applicantId, label }) => {
    const { downloadResume } = useResume();
    
    const handleDownloadResume = async (applicantId: number) => {
        downloadResume(Number(applicantId)); 
    };

    return(
        <ButtonLink
            label={label}
            onClick={() => handleDownloadResume(applicantId)}
            variant="body1"
            sx={{ color: "primary.main", fontWeight: "bold" }}
        /> 
    );
};

export default DownloadResume;