import z from "zod";

export const resetPasswordSchema = z.object({
    token: z.string().optional(),
    newPassword: z.string().min(1, "New password is required"),
    confirmPassword: z.string().min(1, "Confirm password is required")
});

export type ResetPasswordFormData = z.infer<typeof resetPasswordSchema>;