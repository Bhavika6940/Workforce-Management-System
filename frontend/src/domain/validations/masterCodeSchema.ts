import z from "zod";

export const masterCodeEditSchema = z.object({
    id: z.number().min(0, "Master Code ID is required"),
    codeType: z.string()
        .nonempty("Master Code Type is required")
        .min(2, "Master Code Type be at least 3 characters")
        .max(100, "Master Code Type be at most 100 characters"),
    codeName: z.string()
        .nonempty("Master Code Name is required")
        .min(2, "Master Code Name be at least 3 characters")
        .max(100, "Master Code Name be at most 100 characters"),
    displayName: z.string()        
        .nonempty("Master Display Name is required")
        .min(2, "Master Display Name be at least 3 characters")
        .max(100, "Master Display Name be at most 100 characters"),
    sortOrder: z.number().min(0, "Master Code ID is required"),
    isActive: z.boolean()
});

export type MasterCodeEditFormData = z.infer<typeof masterCodeEditSchema>;

export const masterCodeAddSchema = z.object({
    codeType: z.string()
        .nonempty("Master Code Type is required")
        .min(2, "Master Code Type be at least 3 characters")
        .max(100, "Master Code Type be at most 100 characters"),
    codeName: z.string()
        .nonempty("Master Code Name is required")
        .min(2, "Master Code Name be at least 3 characters")
        .max(100, "Master Code Name be at most 100 characters"),
    displayName: z.string()        
        .nonempty("Master Display Name is required")
        .min(2, "Master Display Name be at least 3 characters")
        .max(100, "Master Display Name be at most 100 characters"),
    sortOrder: z.number().min(0, "Master Code ID is required")
});

export type MasterCodeAddFormData = z.infer<typeof masterCodeAddSchema>;