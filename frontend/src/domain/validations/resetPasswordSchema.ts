import z from "zod";

export const resetPasswordSchema = z.object({
    username: z.string().min(1, "Username is required"),
    newPassword: z.string().min(1, "Newpassword is required")
});

export type ResetPasswordFormData = z.infer<typeof resetPasswordSchema>;