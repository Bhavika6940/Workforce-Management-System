export interface Permission
{
    permissionId: number;
    name: string;
    displayName: string;
    isActive: boolean;
}

export interface Role {
    id: number;
    name: string;
    displayName: string;
    permission: Permission[];
}

export interface GetAllRolesDto {
    id: number;
    name: string;
    displayName: string;
    permissions: Permission[];
}

export interface GetRoleDto {
    id: number;
    name: string;
    displayName: string;
    isActive: boolean;
    permissions: Permission[];
}

export interface CreateRoleDto {
    name: string;
    displayName: string;
}

export interface EditRoleDto {
    id: number;
    displayName: string;
    isActive: boolean;
    permissions: EditPermissionDto[];
}

export interface EditPermissionDto {
    permissionId: number;
    isActive: boolean;
}