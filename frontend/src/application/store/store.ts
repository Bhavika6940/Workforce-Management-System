import { configureStore } from "@reduxjs/toolkit";
import snackbarReducer from "../features/snackbar/snackbarSlice";
import loadingReducer from "../features/loading/loadingSlice";
import authReducer from "../features/auth/authSlice";
import accountReducer from "../features/acccount/accountSlice";
import menuReducer from "../features/menu/menuSlice";
import roleReducer from "../features/role/roleSlice";
import masteCodeReducer from "../features/masterCode/masterCodeSlice";
import userReducer  from "../features/user/userSlice";
import jobReducer  from "../features/job/jobSlice";
import applicantReducer  from "../features/applicant/applicantSlice";
import educationReducer from "../features/education/educationSlice";
import resumeReducer  from "../features/resume/resumeSlice";
import coverLetterReducer  from "../features/coverLetter/coverLetterSlice";
import applicantEvaluationReducer  from "../features/applicantEvaluation/applicantEvaluationSlice";
import interviewReducer from "../features/interview/interviewSlice";
import dashboardReducer from "../features/dashboard/dashboardSlice";
import permissionReducer from "../features/permission/permissionSlice";

export const store = configureStore({
    reducer: {
        snackbar: snackbarReducer,
        loading: loadingReducer,
        dashboard: dashboardReducer,
        account: accountReducer,
        auth: authReducer,
        masterCode: masteCodeReducer,
        role: roleReducer,
        permission: permissionReducer,
        menu: menuReducer,
        user: userReducer,
        job: jobReducer,
        applicant: applicantReducer,
        education: educationReducer,
        resume: resumeReducer,
        coverLetter: coverLetterReducer,
        applicantEvaluation: applicantEvaluationReducer,
        interview: interviewReducer
    }
});

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;