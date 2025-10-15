import { useFieldArray, useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { useNavigate } from 'react-router-dom';
import { educationEditSchema, type EducationEditFormData } from '../../../domain/validations/educationSchema';
import { Box, Divider, Grid, Typography } from '@mui/material';
import { useEffect, useState } from 'react';
import { clearEducationByApplicantId } from '../../../application/features/education/educationSlice';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import { useEducationActions } from '../../../application/hooks/education';
import ControlledDatePicker from '../common/datePicker/ControlledDatePicker';
import ControlledInput from '../common/input/ControlledInput';
import Button from '../common/button/Button';
import Dialog from "../common/dialog/Dialog";

export interface EducationEditProps {
    applicantId: string;
}

const EducationEdit: React.FC<EducationEditProps> = ({ applicantId }) => {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();

    const { showMessage } = useAppSnackbar();
    const { fetchByApplicantId, updateEducation, deleteEducation }  = useEducationActions();
    const { educationByApplicantId } = useAppSelector((state) => state.education);
    const [selectedEducationId, setSelectedEducationId] = useState<number | null>(null);
    const [selectedEducationIndex, setSelectedEducationIndex] = useState<number | null>(null);
    const [openDelete, setOpenDelete] = useState(false);
    
    const transformedEducation = educationByApplicantId.map(() => ({
        id: 0,
        educationType: '',
        specialization: '',
        schoolOrInstituteName: '',
        boardOrUniversity: '',
        percentage: '',
        cgpa: '',
        grade: '',
    }));

    const { control, handleSubmit, getValues, reset, watch } = useForm<EducationEditFormData>({ resolver: zodResolver(educationEditSchema),
        defaultValues: {
            education : transformedEducation,
        }
    });

    const allEducations = watch("education");
    const { fields, remove } = useFieldArray({ control, name: 'education' });

    const onSubmit = (data: EducationEditFormData) => {
         data.education.forEach(async (edu) => {
            const result = await updateEducation(edu);
            if (result.success) {
                showMessage(result.message, "success");
                navigate(`/applicants/edit/${applicantId}`);
            }
            else {
             showMessage(result.message, "error");
            }
        });
    };

    //Delete Operation 
    const handleOpenDelete = async(index: number, id: number) => {
        setSelectedEducationId(id);
        setSelectedEducationIndex(index);
        setOpenDelete(true);
    }

    const handleCloseDelete = () => {
        setSelectedEducationId(null);
        setSelectedEducationIndex(null);
        setOpenDelete(false);
    }

    const handleConfirmDelete = async () => {
        if(!selectedEducationId) return;

        const result = await deleteEducation(selectedEducationId);
        if (result.success) {
            showMessage(result.message, "success");
            navigate(`/applicants/edit/${applicantId}`);
        }
        else {
            showMessage(result.message, "error");
        }
        setOpenDelete(false);

        if(!selectedEducationIndex) return;
        remove(selectedEducationIndex);
    }

    useEffect(() => {
        if(applicantId) {
            fetchByApplicantId(applicantId);
        }

        return () => {
            dispatch(clearEducationByApplicantId());
        };
    }, [dispatch, fetchByApplicantId, applicantId]);

    
    useEffect(() => {
        if (educationByApplicantId.length > 0) {
            const transformedEducation = educationByApplicantId.map((edu) => ({
                id: edu.id ?? 0,
                educationType: edu.educationType ?? '',
                specialization: edu.specialization ?? '',
                schoolOrInstituteName: edu.schoolOrInstituteName ?? '',
                boardOrUniversity: edu.boardOrUniversity ?? '',
                percentage: String(edu.percentage) ?? '',
                cgpa: String(edu.cgpa) ?? '',
                grade: edu.grade ?? '',
                startDate: new Date(edu.startDate),
                endDate: new Date(edu.endDate),
            }));

            reset({ education: transformedEducation }); 
        }
    }, [educationByApplicantId, reset]);

    return (
    <Box sx={{ px: 2, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <Grid container spacing={2} rowSpacing={1} width="100%">
            <Grid size={{ xs: 12, md: 12 }}>
                <Box gap={1} sx={{ p: 1, display: "flex", justifyContent: "right", alignItems: "center" }}>
                    <Button 
                        label="Add New Education" 
                        variant="primary" 
                        styleType="contained" 
                        type="button" 
                        onClick={() => navigate(`/education/add/${applicantId}`)}
                    />
                </Box>
            </Grid>
                {educationByApplicantId.length === 0 ? (
                    <Grid size={{ xs: 12, md: 12 }} sx={{ textAlign: "center" }}>
                        <Box sx={{ p: 4 }}>
                            <Typography variant="body1" color="textSecondary">
                                No education details exist for the applicant. Please click "Add New Education" button to add the education details
                            </Typography>
                        </Box>
                    </Grid>) : (
                    <form onSubmit={handleSubmit(onSubmit)}>
                        {fields.map((field, index) => (
                            <Box key={field.id} sx={{ py: 1 }}>
                                <Grid container spacing={2} rowSpacing={1}>
                                    <Grid size={{ xs: 12, md: 6 }}>
                                        <Typography variant="h6" gutterBottom>
                                            {field.educationType}
                                        </Typography>
                                    </Grid>
                                    <Grid size={{ xs: 12, md: 6 }} sx={{ textAlign: "right" }}>
                                        <Button
                                            label="Delete"
                                            variant="primary"
                                            styleType="text"
                                            type="button"
                                            onClick={() => handleOpenDelete(index, getValues(`education.${index}.id`))}
                                        />
                                    </Grid>
                                </Grid>
                                <Divider sx={{ mb: 2 }} />
                                <Grid container spacing={2} rowSpacing={1}>
                                    <Grid size={{ xs: 12, md: 3 }} sx={{ display: "none" }}>
                                        <ControlledInput name={`education.${index}.id`} control={control} label="ID" type="hidden" required fullWidth />
                                    </Grid>
                                    <Grid size={{ xs: 12, md: 3 }}>
                                        <ControlledInput name={`education.${index}.educationType`} control={control} label="Education Type" disabled fullWidth />
                                    </Grid>
                                    <Grid size={{ xs: 12, md: 3 }}>
                                        <ControlledInput name={`education.${index}.specialization`} control={control} label="Specialization" required fullWidth />
                                    </Grid>
                                    <Grid size={{ xs: 12, md: 3 }}>
                                        <ControlledInput name={`education.${index}.schoolOrInstituteName`} control={control} label="School / InstituteName" required fullWidth />
                                    </Grid>
                                    <Grid size={{ xs: 12, md: 3 }}>
                                        <ControlledInput name={`education.${index}.boardOrUniversity`} control={control} label="Board / University" required fullWidth />
                                    </Grid>
                                    <Grid size={{ xs: 12, md: 3 }}>
                                        <ControlledInput name={`education.${index}.percentage`} control={control} label="Percentage" fullWidth />
                                    </Grid>
                                    <Grid size={{ xs: 12, md: 3 }}>
                                        <ControlledInput name={`education.${index}.cgpa`} control={control} label="CGPA" fullWidth />
                                    </Grid>
                                    <Grid size={{ xs: 12, md: 3 }}>
                                        <ControlledInput name={`education.${index}.grade`} control={control} label="Grade" fullWidth />
                                    </Grid>
                                    <Grid size={{ xs: 12, md: 3 }}>
                                        <ControlledDatePicker
                                            name={`education.${index}.startDate`}
                                            control={control}
                                            label="Start Date"
                                            maxDate={new Date()}
                                        />
                                    </Grid>
                                    <Grid size={{ xs: 12, md: 3 }}>
                                        <ControlledDatePicker
                                            name={`education.${index}.endDate`}
                                            control={control}
                                            label="End Date"
                                            minDate={allEducations?.[index]?.startDate ?? new Date()}
                                            maxDate={new Date()}
                                        />
                                    </Grid>
                                </Grid>
                         
                            </Box>
                        ))}
                        <Box gap={1} sx={{ pb: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                            <Button 
                                label="Back to List" 
                                styleType="outlined" 
                                variant="primary" 
                                type="button" 
                                onClick={() => navigate(`/applicants`)}    
                            />
                            <Button label="Save" styleType="contained" variant="primary" type="submit" />
                        </Box>
                    </form>
                )}
        </Grid>
  

    {/* Delete Dialog Box */}
    <Dialog 
        open={openDelete} 
        title="Delete Education"
        description={"Are you sure you want to delete this education details? This action cannot be undone."}
        onClose={handleCloseDelete}
        onConfirm={handleConfirmDelete}
    />
    </Box>
    );
};

export default EducationEdit;