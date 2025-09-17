import { configureStore } from "@reduxjs/toolkit";
import authReducer from "../features/auth/authSlice";
import menuReducer from "../features/menu/menuSlice";
import userReducer  from "../features/user/userSlice";
import roleReducer from "../features/role/roleSlice";
import snackbarReducer from "../features/snackbar/snackbarSlice";

export const store = configureStore({
    reducer: {
        snackbar: snackbarReducer,
        auth: authReducer,
        menu: menuReducer,
        user: userReducer,
        role: roleReducer
    }
});


export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;