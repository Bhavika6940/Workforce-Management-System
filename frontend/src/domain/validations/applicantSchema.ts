import z from "zod";

export const applicantEditSchema = z.object({
    id: z.number().min(1, "Applicant ID is required"),
    firstName: z.string().min(1, "Firstname is required"),
    middleName: z.string().optional(),
    lastName: z.string().min(1, "Lastname is required"),
    email: z.string().min(1, "Applicant Email is required"),
    phone: z.string().min(1, "Phone number is required"),
    technologyStack: z.string().min(1, "Technology stack is required"),
    totalExperience: z.number().min(0, "Total Experience must be a positive number"),
    isActive: z.boolean()
});

export type ApplicantEditFormData = z.infer<typeof applicantEditSchema>;

export const applicantAddSchema = z.object({
    firstName: z.string().min(1, "First Name is required"),
    middleName: z.string().optional(),
    lastName: z.string().min(1, "Last Name is required"),
    email: z.string().min(1, "Applicant Email is required"),
    phone: z.string().min(1, "Phone number is required"),
    technologyStack: z.string().min(1, "Technology stack is required"),
    totalExperience: z.number().min(0, "Total Experience must be a positive number"),
    resume: z.any().refine((file: File | File [] | null) => {return file !== null && file !== undefined}, "Resume file is required"),
    coverLetter: z.any().optional()
});

export type ApplicantAddFormData = z.infer<typeof applicantAddSchema>;

export const applicantLinkSchema = z.object({
    applicantId: z.number().min(1, "Applicant ID is required"),
    jobId: z.number().min(1, "Job ID is required")
});

export type ApplicantLinkFormData = z.infer<typeof applicantLinkSchema>;

export const uploadResumeSchema = z.object({
   applicantId: z.number().min(1, "Applicant ID is required"),
   file: z.any().refine((file: File | File [] | null) => {return file !== null && file !== undefined}, "Resume file is required"),
});

export type UploadResumeFormData = z.infer<typeof uploadResumeSchema>;

export const coverLetterResumeSchema = z.object({
   applicantId: z.number().min(1, "Applicant ID is required"),
   file: z.any().refine((file: File | File [] | null) => {return file !== null && file !== undefined}, "Cover Letter file is required"),
});

export type CoverLetterFormData = z.infer<typeof coverLetterResumeSchema>;