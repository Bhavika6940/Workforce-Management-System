import React, { useEffect } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import { useResume } from "../../../application/hooks/resume";
import { Box, Grid, Typography } from "@mui/material";
import { type UploadResumeFormData, uploadResumeSchema } from "../../../domain/validations/fileSchema";
import ControlledInputFileUpload from "../common/inputFileUpload/ControlledInputFileUpload";
import Button from "../common/button/Button";
import ControlledInput from "../common/input/ControlledInput";

interface ResumeUploadProps {
    applicantId: number;
    onUploaded?: () => void;
}

const UploadResume: React.FC<ResumeUploadProps> = ({ applicantId, onUploaded }) => {

    const { control, trigger, watch, getValues, reset } = useForm<UploadResumeFormData>({ resolver: zodResolver(uploadResumeSchema),
        defaultValues: {
            applicantId: 0,
            file: undefined,
    }});
    const { uploadResume } = useResume();
    const selectedResumeFile = watch('file');

    const onSubmit = async () => {
        const valid = await trigger();
        if(!valid) return;
        
        const values = getValues();
        const formData = new FormData();
        formData.append("applicantId", String(values.applicantId));
        if (values.file) {
            formData.append("file", values.file);
        }
       await uploadResume(formData, onUploaded);
    };

    useEffect(() => {
        if(applicantId) {
            reset({
                applicantId: applicantId,
                file: selectedResumeFile,
            })
        }
    }, [applicantId, selectedResumeFile, reset]);

    return (
    <Box sx={{ p: 3, display: "flex", justifyContent: "initial", alignItems: "initial" }}>
        <Grid container spacing={2}>
            <Grid size={{ xs: 12, md: 4 }} sx={{display: 'none' }}>
                <ControlledInput name="applicantId" control={control} label="Applicant Id" required disabled fullWidth type="hidden" />
            </Grid>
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
                <Button label="Save File" variant="primary" styleType="contained" type="button" onClick={onSubmit}  />
            </Grid>
        </Grid>
        {selectedResumeFile && (
            <Typography variant="body2" sx={{ pt: 1 }}>
                Uploaded Resume File: {selectedResumeFile.name}
            </Typography>
        )}
    </Box>
    );
}

export default UploadResume;