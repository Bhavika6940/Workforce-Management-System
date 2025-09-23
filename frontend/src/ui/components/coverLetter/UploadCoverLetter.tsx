import { zodResolver } from "@hookform/resolvers/zod";
import { Grid, Typography } from "@mui/material";
import React from "react";
import { useForm } from "react-hook-form";
import { type UploadCoverLetterFormData, uploadCoverLetterSchema } from "../../../domain/validations/fileSchema";
import ControlledInputFileUpload from "../common/inputFileUpload/ControlledInputFileUpload";
import { useCoverLetter } from "../../../application/hooks/coverLetter";

interface CoverLetterUploadProps {
    applicantId: number;
    onUploaded?: () => void;
}

const UploadCoverLetter: React.FC<CoverLetterUploadProps> = ({ applicantId, onUploaded }) => {

    const { control, handleSubmit, watch } = useForm<UploadCoverLetterFormData>({ resolver: zodResolver(uploadCoverLetterSchema),
        defaultValues: {
            applicantId: 0,
            file: undefined,
    }});
    const { uploadCoverLetter } = useCoverLetter();
    const selectedCoverLetterFile = watch('file');

    const onSubmit = async (data: UploadCoverLetterFormData) => {
        const formData = new FormData();
        formData.append("applicantId", String(data.applicantId));
        if (data.file) {
            formData.append("file", data.file);
        }
        await uploadCoverLetter(formData, onUploaded);
    };

    return (
        <Grid container rowSpacing={1} spacing={2}>
                <form onSubmit={handleSubmit(onSubmit)}>
                    <Grid size={{ xs: 12, md: 12 }}>
                        <ControlledInputFileUpload 
                            name="file" 
                            control={control} 
                            label="Upload CoverLetter" 
                            accept=".pdf,.docx" 
                            multiple={false}
                        />
                        {selectedCoverLetterFile && (
                            <Typography variant="body2" sx={{ pt: 1 }}>
                                Uploaded CoverLetter File: {selectedCoverLetterFile.name}
                            </Typography>
                            )}
                    </Grid>
                </form>
            </Grid>
    );
}

export default UploadCoverLetter;