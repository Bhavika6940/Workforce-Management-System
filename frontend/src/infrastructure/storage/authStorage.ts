interface AuthTokens {
  accessToken: string | null;
  refreshToken: string | null;
}

export const AuthStorage = {
    save: (auth: AuthTokens) => localStorage.setItem("auth", JSON.stringify(auth)),
    load: (): AuthTokens | null => {
        const raw = localStorage.getItem("auth");
        return raw ? JSON.parse(raw) : null;
    },
    clear: () => localStorage.removeItem("auth"),
}