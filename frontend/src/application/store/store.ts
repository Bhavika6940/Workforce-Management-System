import { configureStore } from "@reduxjs/toolkit";
import authReducer from "../features/auth/authSlice";
import menuReducer from "../features/menu/menuSlice";
import roleReducer from "../features/role/roleSlice";
import snackbarReducer from "../features/snackbar/snackbarSlice";
import userReducer  from "../features/user/userSlice";
import jobReducer  from "../features/job/jobSlice";


export const store = configureStore({
    reducer: {
        snackbar: snackbarReducer,
        auth: authReducer,
        role: roleReducer,
        menu: menuReducer,
        user: userReducer,
        job: jobReducer
    }
});


export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;