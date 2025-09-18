import z from "zod";

export const forgotPasswordSchema = z.object({
    username: z.string().min(1, "Username is required"),
    email: z.string().min(1, "Email is required")
});

export type ForgotPasswordFormData = z.infer<typeof forgotPasswordSchema>;