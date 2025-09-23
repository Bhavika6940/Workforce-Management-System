import { zodResolver } from "@hookform/resolvers/zod";
import { Box, Grid, Typography } from "@mui/material";
import React from "react";
import { useForm } from "react-hook-form";
import { type UploadResumeFormData, uploadResumeSchema } from "../../../domain/validations/fileSchema";
import ControlledInputFileUpload from "../common/inputFileUpload/ControlledInputFileUpload";
import { useResume } from "../../../application/hooks/resume";
import Button from "../common/button/Button";
import { da } from "zod/v4/locales";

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
        console.log("data", data)
        const formData = new FormData();
        formData.append("applicantId", String(data.applicantId));
        if (data.file) {
            formData.append("file", data.file);
        }
        await uploadResume(formData, onUploaded);
    };

    return (
    <Box sx={{ p: 3, display: "flex", justifyContent: "initial", alignItems: "initial" }}>
        <form onSubmit={handleSubmit(onSubmit)}>
            <Grid container spacing={2}>
                <Grid size={{ xs: 12, md: 12 }} >                   
                    <ControlledInputFileUpload 
                        name="file" 
                        control={control} 
                        label="Upload Resume File" 
                        accept=".pdf,.docx" 
                        multiple={false}
                        variant="outlined"
                    />
                </Grid>
                <Grid size={{ xs: 12, md: 12 }}>
                    <Button label="Save File" variant="primary" styleType="contained" type="submit"  />
                </Grid>
            </Grid>
            {selectedResumeFile && (
                <Typography variant="body2" sx={{ pt: 1 }}>
                    Uploaded Resume File: {selectedResumeFile.name}
                </Typography>
            )}
        </form>
    </Box>
    );
}

export default UploadResume;