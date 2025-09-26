import z from "zod";

export const uploadResumeSchema = z.object({
   applicantId: z.number().min(1, "Applicant ID is required"),
   file: z.any().refine((file: File | File [] | null) => {return file !== null && file !== undefined}, "Resume file is required"),
});

export type UploadResumeFormData = z.infer<typeof uploadResumeSchema>;

export const uploadCoverLetterSchema = z.object({
   applicantId: z.number().min(1, "Applicant ID is required"),
   file: z.any().refine((file: File | File [] | null) => {return file !== null && file !== undefined}, "Cover Letter file is required"),
});

export type UploadCoverLetterFormData = z.infer<typeof uploadCoverLetterSchema>;