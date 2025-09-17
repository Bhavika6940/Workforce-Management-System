import z from "zod";

export const userEditSchema = z.object({
    id: z.number().min(1, "User ID is required"),
    username: z.string().min(1, "Username is required"),
    firstName: z.string().min(1, "Firstname is required"),
    lastName: z.string().min(1, "Lastname is required"),
    email: z.string().min(1, "Email is required"),
    isActive: z.boolean(),
    roleIds: z.array(z.number()).nonempty("Select atleast one role")
});

export type UserEditFormData = z.infer<typeof userEditSchema>;


export const userAddSchema = z.object({
    username: z.string().min(1, "Username is required"),
    firstName: z.string().min(1, "Firstname is required"),
    lastName: z.string().min(1, "Lastname is required"),
    password: z.string().min(1, "Password is required"),
    email: z.string().min(1, "Email is required"),
    roleIds: z.array(z.number()).nonempty("Select atleast one role")
});

export type UserAddFormData = z.infer<typeof userAddSchema>;