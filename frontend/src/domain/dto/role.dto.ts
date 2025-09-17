import type { Permission } from "./user.dto";

export interface GetRoleDto {
    id: number;
    name: string;
    displayName: string;
    permissions? : Permission[]; 
}