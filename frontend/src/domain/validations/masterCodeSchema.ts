import z from "zod";

export const masterCodeSetStatusSchema = z.object({
    id: z.number().min(0, "Master Code ID is required"),
    jobCode: z.string().min(1, "Job Code is required"),
    statusId: z.number().min(1, "Status ID is required"),
    statusCodeType: z.string().min(1, "Status Code Type is required"),
});

export type MasterCodeSetStatusFormData = z.infer<typeof masterCodeSetStatusSchema>;

export const masterCodeEditSchema = z.object({
    id: z.number().min(0, "Master Code ID is required"),
    codeType: z.string().min(1, "Master Code Type is required"),
    codeName: z.string().min(1, "Master Code Name is required"),
    displayName: z.string().min(1, "Master Code Display Name is required"),
    sortOrder: z.number().min(0, "Master Code ID is required"),
    isActive: z.boolean()
});

export type MasterCodeEditFormData = z.infer<typeof masterCodeEditSchema>;

export const masterCodeAddSchema = z.object({
    codeType: z.string().min(1, "Master Code Type is required"),
    codeName: z.string().min(1, "Master Code Name is required"),
    displayName: z.string().min(1, "Master Code Display Name is required"),
    sortOrder: z.number().min(0, "Master Code ID is required")
});

export type MasterCodeAddFormData = z.infer<typeof masterCodeAddSchema>;