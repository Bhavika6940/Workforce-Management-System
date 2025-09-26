import z from "zod";

const EditPermissionDtoSchema = z.object({
  permissionId: z.number(),
  isActive: z.boolean(),
});

export const roleEditSchema = z.object({
    id: z.number().min(1, "Role ID is required"),
    displayName: z.string()
      .nonempty("Display Name is required") 
      .min(2, "Display Name must be at least 2 characters")
      .max(200, "Display Name must be at most 200 characters"),
    isActive: z.boolean(),
    permissions: z.array(EditPermissionDtoSchema).optional(), 
});

export type RoleEditFormData = z.infer<typeof roleEditSchema>;

export const roleAddSchema = z.object({
    name: z.string()
      .nonempty("Name is required") 
      .min(2, "Name must be at least 2 characters")
      .max(200, "Name must be at most 200 characters")
      .regex(/^[a-zA-Z0-9_.-]+$/, "Display name can only contain letters, numbers, underscores, hyphens, and periods"),
    displayName: z.string()
      .nonempty("Display Name is required") 
      .min(2, "Display Name must be at least 2 characters")
      .max(200, "Display Name must be at most 200 characters")
      .regex(/^[a-zA-Z0-9_.-]+$/, "Display name can only contain letters, numbers, underscores, hyphens, and periods"),
});

export type RoleAddFormData = z.infer<typeof roleAddSchema>;