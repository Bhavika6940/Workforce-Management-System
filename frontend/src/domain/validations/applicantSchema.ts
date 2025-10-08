import z from "zod";

export const applicantEditSchema = z.object({
    id: z.number().min(1, "Applicant ID is required"),
    firstName: z.string()
        .nonempty("Firstname is required")
        .min(2, "Firstname  must be at least 2 characters")
        .max(100, "Firstname must be at most 100 characters")
        .regex(/^[a-zA-Z]+$/, "Firstname must contain only letters"),
    middleName: z.string().optional(),
    lastName: z.string()
        .nonempty("Lastname is required")
        .min(2, "Lastname must be at least 2 charcter")
        .max(100, "Lastname must be at most 100 characters")
        .regex(/^[a-zA-Z]+$/, "Lastname must contain only letters"),
    email: z.string()
        .nonempty("Email is required")
        .transform((val) => val.trim().toLowerCase())
        .refine((val) => /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(val), {
            message: "Invalid email format",
        }),
    phone: z.string()
        .nonempty("Phone number is required")
        .regex(/^\+?[0-9]{8,15}$/, "Phone number must be valid and atleast 8 charcters, contain only digits (optionally starting with +)"),
    alternatePhone: z.string()
        .regex(/^\+?[0-9]{8,15}$/, "Alternate Phone number must be valid and atleast 8 charcters, contain only digits (optionally starting with +)")
        .optional(),
    technologyStack: z.string()
        .nonempty("Technology stack is required")
        .min(2, "Technology stack must be at least 2 characters")
        .regex(/^([a-zA-Z0-9.#+\- ]+,)*[a-zA-Z0-9.#+\- ]+$/, "Technology stack must be a comma-separated list of valid items"),
    totalExperience: z.string()
        .min(0, "Total Experience must be a positive number")
        .regex(/^\d+(\.\d+)?$/, "Total Experience be a valid number"),
    isActive: z.boolean()
});

export type ApplicantEditFormData = z.infer<typeof applicantEditSchema>;

export const applicantAddSchema = z.object({
    firstName: z.string()
        .nonempty("Firstname is required")
        .min(2, "Firstname  must be at least 2 characters")
        .max(100, "Firstname must be at most 100 characters")
        .regex(/^[a-zA-Z]+$/, "Firstname must contain only letters"),
    middleName: z.string().optional(),
    lastName: z.string()
        .nonempty("Lastname is required")
        .min(2, "Lastname must be at least 2 charcter")
        .max(100, "Lastname must be at most 100 characters")
        .regex(/^[a-zA-Z]+$/, "Lastname must contain only letters"),
    email: z.string()
        .nonempty("Email is required")
        .transform((val) => val.trim().toLowerCase())
        .refine((val) => /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(val), {
            message: "Invalid email format",
        }),
    phone: z.string()
        .nonempty("Phone number is required")
        .regex(/^\+?[0-9]{8,15}$/, "Phone number must be valid and atleast 8 charcters, contain only digits (optionally starting with +)"),
    alternatePhone: z.string()
        .regex(/^\+?[0-9]{8,15}$/, "Alternate Phone number must be valid and atleast 8 charcters, contain only digits (optionally starting with +)")
        .optional(),
    technologyStack: z.string()
        .nonempty("Technology stack is required")
        .min(2, "Technology stack must be at least 2 characters")
        .regex(/^([a-zA-Z0-9.#+\- ]+,)*[a-zA-Z0-9.#+\- ]+$/, "Technology stack must be a comma-separated list of valid items"),
    totalExperience: z.string()
        .min(0, "Total Experience must be a positive number")
        .regex(/^\d+(\.\d+)?$/, "Total Experience be a valid number"),
    resume: z.any().refine((file: File | File [] | null) => {return file !== null && file !== undefined}, "Resume file is required"),
    coverLetter: z.any().optional()
});

export type ApplicantAddFormData = z.infer<typeof applicantAddSchema>;

export const applicantLinkSchema = z.object({
    applicantId: z.number().min(1, "Applicant ID is required"),
    jobId: z.number().min(1, "Job ID is required")
});

export type ApplicantLinkFormData = z.infer<typeof applicantLinkSchema>;