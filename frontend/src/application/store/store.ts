import { configureStore } from "@reduxjs/toolkit";
import authReducer from "../features/auth/authSlice";
import menuReducer from "../features/menu/menuSlice";
import userReducer  from "../features/user/userSlice";

export const store = configureStore({
    reducer: {
        auth: authReducer,
        menu: menuReducer,
        user: userReducer
    }
});


export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;