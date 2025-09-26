import { jwtDecode } from "jwt-decode";

export interface JwtPayload {
    sub: string;
    username: string;
    role: string;
    exp: number;
    id: string;
}

export const getUserFromToken = () : JwtPayload | null => {
    const token = localStorage.getItem("auth");
    if(!token) return null;

    try {
        return jwtDecode<JwtPayload>(token);
    }
    catch {
        return null;
    }
}