import { configureStore } from "@reduxjs/toolkit";
import authReducer from "../features/auth/authSlice";
import menuReducer from "../features/menu/menuSlice";
import roleReducer from "../features/role/roleSlice";
import masteCodeReducer from "../features/masterCode/masterCodeSlice";
import snackbarReducer from "../features/snackbar/snackbarSlice";
import userReducer  from "../features/user/userSlice";
import jobReducer  from "../features/job/jobSlice";
import applicantReducer  from "../features/applicant/applicantSlice";
import resumeReducer  from "../features/resume/resumeSlice";
import coverLetterReducer  from "../features/coverLetter/coverLetterSlice";
import applicantEvaluationReducer  from "../features/applicantEvaluation/applicantEvaluationSlice";

export const store = configureStore({
    reducer: {
        snackbar: snackbarReducer,
        auth: authReducer,
        masterCode: masteCodeReducer,
        role: roleReducer,
        menu: menuReducer,
        user: userReducer,
        job: jobReducer,
        applicant: applicantReducer,
        resume: resumeReducer,
        coverLetter: coverLetterReducer,
        applicantEvaluation: applicantEvaluationReducer
    }
});


export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;