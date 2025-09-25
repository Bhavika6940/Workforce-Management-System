import z from "zod";

export const resetPasswordSchema = z.object({
    token: z.string().optional(),
    newPassword: z.string()
        .nonempty("New password is required")
        .min(8, "New Password must be at least 8 characters")
        .max(32, "New Password must be at most 32 characters")
        .regex(/[A-Z]/, "New Password must contain at least one uppercase letter")
        .regex(/[a-z]/, "New Password must contain at least one lowercase letter")
        .regex(/[0-9]/, "New Password must contain at least one number")
        .regex(/[^A-Za-z0-9]/, "New Password must contain at least one special character"),
    confirmPassword: z.string()
        .nonempty("Confirm password is required")
        .min(8, "Confirm Password must be at least 8 characters")
        .max(32, "Confirm Password must be at most 32 characters")
        .regex(/[A-Z]/, "Confirm Password must contain at least one uppercase letter")
        .regex(/[a-z]/, "Confirm Password must contain at least one lowercase letter")
        .regex(/[0-9]/, " Confirm Password must contain at least one number")
        .regex(/[^A-Za-z0-9]/, "Confirm Password must contain at least one special character"),
}).refine((data) => data.newPassword === data.confirmPassword, {
    message: "Password do not match", path: ["confirmPassword"]
});

export type ResetPasswordFormData = z.infer<typeof resetPasswordSchema>;