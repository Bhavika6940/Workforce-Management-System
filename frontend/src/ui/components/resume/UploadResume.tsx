import { zodResolver } from "@hookform/resolvers/zod";
import { Grid, Typography } from "@mui/material";
import React from "react";
import { useForm } from "react-hook-form";
import { type UploadResumeFormData, uploadResumeSchema } from "../../../domain/validations/fileSchema";
import ControlledInputFileUpload from "../common/inputFileUpload/ControlledInputFileUpload";
import { useResume } from "../../../application/hooks/resume";

interface ResumeUploadProps {
    applicantId: number;
    onUploaded?: () => void;
}

const UploadResume: React.FC<ResumeUploadProps> = ({ applicantId, onUploaded }) => {

    const { control, handleSubmit, watch } = useForm<UploadResumeFormData>({ resolver: zodResolver(uploadResumeSchema),
        defaultValues: {
            applicantId: 0,
            file: undefined,
    }});
    const { uploadResume } = useResume();
    const selectedResumeFile = watch('file');

    const onSubmit = async (data: UploadResumeFormData) => {
        const formData = new FormData();
        formData.append("applicantId", String(data.applicantId));
        if (data.file) {
            formData.append("file", data.file);
        }
        await uploadResume(formData, onUploaded);
    };

    return (
        <Grid container rowSpacing={1} spacing={2}>
            <form onSubmit={handleSubmit(onSubmit)}>
                <Grid size={{ xs: 12, md: 12 }}>
                    <ControlledInputFileUpload 
                        name="file" 
                        control={control} 
                        label="Upload Resume" 
                        accept=".pdf,.docx" 
                        multiple={false}
                    />
                {selectedResumeFile && (
                        <Typography variant="body2" sx={{ pt: 1 }}>
                            Uploaded Resume File: {selectedResumeFile.name}
                        </Typography>
                        )}
                </Grid>
            </form>
        </Grid>
    );
}

export default UploadResume;