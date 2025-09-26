import type { Role } from "./role.dto";

export interface GetAllFilterUsersDto {
    id: number;
    username: string;
    firstName: string;
    lastName: string;
    email: string;
    roles: string[];
}

export interface GetAllUsersDto {
    id: number;
    fullName: string;
    email: string;
}

export interface GetUserDto {
    id: number;
    username: string;
    firstName: string;
    lastName: string;
    password: string
    email: string;
    isActive: boolean;
    roles: Role[];
}

export interface CreateUserDto {
    username: string;
    firstName: string;
    lastName: string;
    password: string
    email: string;
    roleIds: number[];
}

export interface EditUserDto {
    username: string;
    firstName: string;
    lastName: string;
    email: string;
    isActive: boolean;
    roleIds: number[];
}