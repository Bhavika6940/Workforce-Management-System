import z from "zod";

export const userSchema = z.object({
    username: z.string().min(1, "Username is required"),
    firstName: z.string().min(1, "Firstname is required"),
    lastName: z.string().min(1, "Lastname is required"),
    password: z.string().min(1, "Password is required"),
    email: z.string().min(1, "Email is required"),
    roleIds: z.array(z.number()).nonempty("Select atleast one role")
});

export type UserFormData = z.infer<typeof userSchema>;