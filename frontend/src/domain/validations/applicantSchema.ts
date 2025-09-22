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
    firstName: z.string().min(1, "Firstname is required"),
    middleName: z.string().optional(),
    lastName: z.string().min(1, "Lastname is required"),
    email: z.string().min(1, "Applicant Email is required"),
    phone: z.string().min(1, "Phone number is required"),
    technologyStack: z.string().min(1, "Technology stack is required"),
    totalExperience: z.number().min(0, "Total Experience must be a positive number")
});

export type ApplicantAddFormData = z.infer<typeof applicantAddSchema>;