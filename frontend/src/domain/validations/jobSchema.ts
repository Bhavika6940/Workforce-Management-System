import z from "zod";

export const jobSetStatusSchema = z.object({
    id: z.number().min(0, "Master Code ID is required"),
    jobCode: z.string()
        .nonempty("Job Code is required")
        .min(2, "Job Code must be at least 2 characters")
        .max(200, "Job Code must be at most 200 characters"),
    statusId: z.number().min(1, "Status ID is required"),
    statusCodeType: z.string()
        .nonempty("Status Code Type is required")
        .min(2, "Status Code Type must be at least 2 characters")
        .max(200, "Status Code Type be at most 200 characters"),
});

export type JobSetStatusFormData = z.infer<typeof jobSetStatusSchema>;

export const jobEditSchema = z.object({
    id: z.number().min(1, "Job ID is required"),
    jobCode: z.string()
        .nonempty("Job Code is required")
        .min(2, "Job Code must be at least 2 characters")
        .max(200, "Job Code must be at most 200 characters"),
    title: z.string()
        .nonempty("Job Title is required")
        .min(2, "Job Title must be at least 2 characters")
        .max(200, "Job Title must be at most 200 characters"),
    department: z.string()
        .nonempty("Job Department is required")
        .min(2, "Job Department must be at least 2 characters")
        .max(200, "Job Department must be at most 200 characters"),
    location: z.string()
        .nonempty("Job Location is required")
        .min(2, "Job Location must be at least 2 characters")
        .max(200, "Job Location must be at most 200 characters"),
    jobDescription: z.string()
        .nonempty("Job Description is required")
        .min(2, "Job Description must be at least 2 characters"),
    salary: z.string()
        .min(0, "Salary must be a positive number")
        .regex(/^\d+(\.\d+)?$/, "Salary must be a valid number"),
    isActive: z.boolean()
});

export type JobEditFormData = z.infer<typeof jobEditSchema>;

export const jobAddSchema = z.object({
    jobCode: z.string()
        .nonempty("Job Code is required")
        .min(2, "Job Code must be at least 2 characters")
        .max(200, "Job Code must be at most 200 characters"),
    title: z.string()
        .nonempty("Job Title is required")
        .min(2, "Job Title must be at least 2 characters")
        .max(200, "Job Title must be at most 200 characters"),
    department: z.string()
        .nonempty("Job Department is required")
        .min(2, "Job Department must be at least 2 characters")
        .max(200, "Job Department must be at most 200 characters"),
    location: z.string()
        .nonempty("Job Location is required")
        .min(2, "Job Location must be at least 2 characters")
        .max(200, "Job Location must be at most 200 characters"),
    jobDescription: z.string()
        .nonempty("Job Description is required")
        .min(2, "Job Description must be at least 2 characters"),
    salary: z.string()
        .min(0, "Salary must be a positive number")
        .regex(/^\d+(\.\d+)?$/, "Salary must be a valid number"),
});

export type JobAddFormData = z.infer<typeof jobAddSchema>;