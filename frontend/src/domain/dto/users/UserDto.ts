export interface CreateUserDto {
    username: string;
    firstName: string;
    lastName: string;
    password: string
    email: string;
    roles: string[];
}

export type UpdateuserDto = CreateUserDto &  { id: number };