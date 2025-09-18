import z from "zod";

export const jobEditSchema = z.object({
    id: z.number().min(1, "Job ID is required"),
    jobCode: z.string().min(1, "Job Code is required"),
    title: z.string().min(1, "Job Title is required"),
    department: z.string().min(1, "Job Department is required"),
    location: z.string().min(1, "Job Location is required"),
    jobDescription: z.string().min(1, "Job Description is required"),
    salary: z.number().min(0, "Salary must be a positive number"),
    isActive: z.boolean()
});

export type JobEditFormData = z.infer<typeof jobEditSchema>;

export const jobAddSchema = z.object({
    jobCode: z.string().min(1, "Job Code is required"),
    title: z.string().min(1, "Job Title is required"),
    department: z.string().min(1, "Job Department is required"),
    location: z.string().min(1, "Job Location is required"),
    jobDescription: z.string().min(1, "Job Description is required"),
    salary: z.number().min(0, "Salary must be a positive number")
});

export type JobAddFormData = z.infer<typeof jobAddSchema>;