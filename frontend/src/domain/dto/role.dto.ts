import type { Permission } from "./user.dto";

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