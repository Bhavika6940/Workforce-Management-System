export const AuthStorage = {
    save: (auth) => localStorage.setItem("auth", JSON.stringify(auth)),
    load: () => JSON.parse(localStorage.getItem("auth") || "null"),
    clear: () => localStorage.removeItem("auth")
}