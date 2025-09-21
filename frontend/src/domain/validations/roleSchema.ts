import { permission } from "process";
import z from "zod";

const EditPermissionDtoSchema = z.object({
  permissionId: z.number(),
  isActive: z.boolean(),
});

export const roleEditSchema = z.object({
    id: z.number().min(1, "Role ID is required"),
    displayName: z.string().min(1, "Role display name is required"),
    isActive: z.boolean(),
    permissions: z.array(EditPermissionDtoSchema).optional(), // 👈 optional array
});

export type RoleEditFormData = z.infer<typeof roleEditSchema>;

export const roleAddSchema = z.object({
    name: z.string().min(1, "Role name is required"),
    displayName: z.string().min(1, "Role display name is required"),
});

export type RoleAddFormData = z.infer<typeof roleAddSchema>;