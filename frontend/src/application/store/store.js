import { configureStore } from "@reduxjs/toolkit";
import authReducer from "../../application/features/auth/authSlice";
import menuReducer from "../../application/features/menu/menuSlice";

export const store = configureStore({
    reducer: {
        auth: authReducer,
        menu: menuReducer
    }
});

export default store;