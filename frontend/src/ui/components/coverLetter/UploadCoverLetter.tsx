import { zodResolver } from "@hookform/resolvers/zod";
import { Box, Grid, Typography } from "@mui/material";
import React, { useEffect } from "react";
import { useForm } from "react-hook-form";
import { type UploadCoverLetterFormData, uploadCoverLetterSchema } from "../../../domain/validations/fileSchema";
import ControlledInputFileUpload from "../common/inputFileUpload/ControlledInputFileUpload";
import { useCoverLetter } from "../../../application/hooks/coverLetter";
import Button from "../common/button/Button";

interface CoverLetterUploadProps {
    applicantId: number;
    onUploaded?: () => void;
}

const UploadCoverLetter: React.FC<CoverLetterUploadProps> = ({ applicantId, onUploaded }) => {

    const { control, trigger, getValues, watch, reset } = useForm<UploadCoverLetterFormData>({ resolver: zodResolver(uploadCoverLetterSchema),
        defaultValues: {
            applicantId: 0,
            file: undefined,
    }});
    const { uploadCoverLetter } = useCoverLetter();
    const selectedCoverLetterFile = watch('file');

    const onSubmit = async () => {
        const valid = await trigger();
        if(!valid) return;
        
        const values = getValues();
        const formData = new FormData();
        formData.append("applicantId", String(values.applicantId));
        if (values.file) {
            formData.append("file", values.file);
        }
       await uploadCoverLetter(formData, onUploaded);
    };

    useEffect(() => {
        if(applicantId) {
            reset({
                applicantId: applicantId,
                file: selectedCoverLetterFile,
            })
        }
    }, [applicantId, selectedCoverLetterFile, reset]);

    return (
       <Box sx={{ p: 3, display: "flex", justifyContent: "initial", alignItems: "initial" }}>
                <Grid container spacing={2}>
                    <Grid size={{ xs: 12, md: 12 }} >  
                        <ControlledInputFileUpload 
                            name="file" 
                            control={control} 
                            label="Upload Cover Letter" 
                            accept=".pdf,.docx" 
                            multiple={false}
                            variant="outlined"
                        />
                        {selectedCoverLetterFile && (
                            <Typography variant="body2" sx={{ pt: 1 }}>
                                Uploaded CoverLetter File: {selectedCoverLetterFile.name}
                            </Typography>
                            )}
                    </Grid>
                    <Grid size={{ xs: 12, md: 12 }}>
                        <Button label="Save File" variant="primary" styleType="contained" type="button" onClick={onSubmit}  />
                    </Grid>
                </Grid>
        </Box>
    );
}

export default UploadCoverLetter;