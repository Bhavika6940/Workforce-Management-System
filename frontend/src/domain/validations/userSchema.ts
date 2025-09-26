import z from "zod";

export const userEditSchema = z.object({
    id: z.number().min(1, "User ID is required"),
    username: z.string()
        .nonempty("Username is required") 
        .min(3, "Username must be at least 3 characters")
        .max(20, "Username must be at most 20 characters")
        .regex(/^[a-zA-Z0-9_]+$/, "Username can only contain letters, numbers, and underscores")
        .regex(/^\S+$/, "Username must not contain spaces"),
    firstName: z.string()
        .nonempty("First Name is required")
        .min(2, "First Name  must be at least 2 characters")
        .max(100, "First Name must be at most 100 characters")
        .regex(/^[a-zA-Z\s]+$/, "First Name must contain only letters"),
    lastName: z.string()
        .nonempty("Last Name is required")
        .min(2, "Last Name must be at least 2 charcter")
        .max(100, "Last Name must be at most 100 characters")
        .regex(/^[a-zA-Z\s]+$/, "Last Name must contain only letters"),
    email: z.string()
        .nonempty("Email is required")
        .transform((val) => val.trim().toLowerCase())
        .refine((val) => /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(val), {
            message: "Invalid email format",
        }),
    isActive: z.boolean(),
    roleIds: z.array(z.number()).nonempty("Select atleast one role")
});

export type UserEditFormData = z.infer<typeof userEditSchema>;


export const userAddSchema = z.object({
       username: z.string()
        .nonempty("Username is required") 
        .min(3, "Username must be at least 3 characters")
        .max(20, "Username must be at most 20 characters")
        .regex(/^[a-zA-Z0-9_]+$/, "Username can only contain letters, numbers, and underscores")
        .regex(/^\S+$/, "Username must not contain spaces"),
    firstName: z.string()
        .min(3, "First Name is required")
        .max(100, "First Name must be at most 100 characters")
        .regex(/^[a-zA-Z\s]+$/, "First Name must contain only letters"),
    lastName: z.string()
        .min(3, "Last Name is required")
        .max(100, "Last Name must be at most 100 characters")
        .regex(/^[a-zA-Z\s]+$/, "Last Name must contain only letters"),
    password: z.string()
        .nonempty("Password is required")
        .min(8, "Password must be at least 8 characters")
        .max(32, "Password must be at most 32 characters")
        .regex(/[A-Z]/, "Password must contain at least one uppercase letter")
        .regex(/[a-z]/, "Password must contain at least one lowercase letter")
        .regex(/[0-9]/, "Password must contain at least one number")
        .regex(/[^A-Za-z0-9]/, "Password must contain at least one special character"),
    email: z.string()
        .nonempty("Email is required")
        .transform((val) => val.trim().toLowerCase())
        .refine((val) => /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(val), {
            message: "Invalid email format",
        }),
    roleIds: z.array(z.number()).nonempty("Select atleast one role")
});

export type UserAddFormData = z.infer<typeof userAddSchema>;