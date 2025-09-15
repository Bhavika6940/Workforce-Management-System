export interface GetAllUsersDto {
    id: number;
    username: string;
    firstName: string;
    lastName: string;
    email: string;
    roles: string[];
}

export interface GetUserDto {
    id: number;
    username: string;
    firstName: string;
    lastName: string;
    password: string
    email: string;
    roles: Role[];
}

export interface CreateUserDto {
    username: string;
    firstName: string;
    lastName: string;
    password: string
    email: string;
    roles: string[];
}

export interface UpdateUserDto {
    username: string;
    firstName: string;
    lastName: string;
    password: string
    email: string;
    roles: string[];
}

export interface Permission
{
    permissionId: string;
    displayName: string;
    isActive: string;
}

export interface Role {
    id: number;
    name: string;
    displayName: string;
    permission: Permission[];
}