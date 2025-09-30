import { Routes, Route } from 'react-router-dom';
import { ROUTES } from './routes';
import PrivateRoute from './PrivateRoute';
import LoginPage from '../../ui/pages/auth/LoginPage';
import ResetPasswordPage from '../../ui/pages/auth/ResetPasswordPage';
import ForgotPasswordPage from '../../ui/pages/auth/ForgotPasswordPage';
import LogoutPage from '../../ui/pages/auth/LogoutPage';
import MainLayout from '../../ui/layouts/MainLayout';
import Dashboard from '../../ui/components/dashboard/Dashboard';
import ProfilePage from '../../ui/pages/profile/ProfilePage';
import MasterCodesListPage from '../../ui/pages/masterCodes/MasterCodeListPage';
import MasterCodeAddPage from '../../ui/pages/masterCodes/MasterCodeAddPage';
import MasterCodeEditPage from '../../ui/pages/masterCodes/MasterCodeEditPage';
import MasterCodeViewPage from '../../ui/pages/masterCodes/MasterCodeViewPage';
import UsersListPage from '../../ui/pages/users/UserListPage';
import UserViewPage from '../../ui/pages/users/UserViewPage';
import UserEditPage from '../../ui/pages/users/UserEditPage';
import UserAddPage from '../../ui/pages/users/UserAddPage';
import JobsListPage from '../../ui/pages/jobs/JobListPage';
import JobViewPage from '../../ui/pages/jobs/JobViewPage';
import JobEditPage from '../../ui/pages/jobs/JobEditPage';
import JobAddPage from '../../ui/pages/jobs/JobAddPage';
import ApplicantsListPage from '../../ui/pages/applicants/ApplicantListPage';
import ApplicantAddPage from '../../ui/pages/applicants/ApplicantAddPage';
import ApplicantEditPage from '../../ui/pages/applicants/ApplicantEditPage';
import ApplicantViewPage from '../../ui/pages/applicants/ApplicantViewPage';
import RolesListPage from '../../ui/pages/roles/RoleListPage';
import RoleAddPage from '../../ui/pages/roles/RoleAddPage';
import RoleEditPage from '../../ui/pages/roles/RoleEditPage';
import RoleViewPage from '../../ui/pages/roles/RoleViewPage';
import ApplicantEvaluationAddPage from '../../ui/pages/applicantEvaluations/ApplicantEvaluationAddPage';
import ApplicantEvaluationEditPage from '../../ui/pages/applicantEvaluations/ApplicantEvaluationEditPage';
import ApplicantEvaluationsListPage from '../../ui/pages/applicantEvaluations/ApplicantEvaluationListPage';
import ApplicantEvaluationViewPage from '../../ui/pages/applicantEvaluations/ApplicantEvaluationViewPage';
import InterviewAddPage from '../../ui/pages/interviews/InterviewAddPage';
import InterviewEditPage from '../../ui/pages/interviews/InterviewEditPage';
import InterviewsListPage from '../../ui/pages/interviews/InterviewListPage';
import InterviewViewPage from '../../ui/pages/interviews/InterviewViewPage';

const AppRouter = () => {
  return (
    <Routes>
      {/* Public Routes */}
      <Route path={ROUTES.ROOT} element={<LoginPage />}/>
      <Route path={ROUTES.LOGIN} element={<LoginPage />} />
      <Route path={ROUTES.RESET_PASSWORD} element={<ResetPasswordPage />} />
      <Route path={ROUTES.FORGOT_PASSWORD} element={<ForgotPasswordPage />} />
      <Route path={ROUTES.LOGOUT} element={ <LogoutPage /> } />
      
      {/* Private Routes */}
      <Route element={ <MainLayout />}>
        <Route element={<PrivateRoute />}>
            <Route path={ROUTES.DASHBAORD} element={ <Dashboard /> } />
            <Route path={ROUTES.PROFILE} element={ <ProfilePage /> } />
            {/* Roles Route */}
            <Route path={ROUTES.ROLES} element={ <RolesListPage /> } />
            <Route path={ROUTES.ROLEVIEW} element={ <RoleViewPage /> } />
            <Route path={ROUTES.ROLEADD} element={ <RoleAddPage /> } />
            <Route path={ROUTES.ROLEEDIT} element={ <RoleEditPage /> } />
            {/* Master Codes Route */}
            <Route path={ROUTES.MASTERCODES} element={ <MasterCodesListPage /> } />
            <Route path={ROUTES.MASTERCODEVIEW} element={ <MasterCodeViewPage /> } />
            <Route path={ROUTES.MASTERCODEADD} element={ <MasterCodeAddPage /> } />
            <Route path={ROUTES.MASTERCODEEDIT} element={ <MasterCodeEditPage /> } />
            {/* Users Route */}
            <Route path={ROUTES.USERS} element={ <UsersListPage /> } />
            <Route path={ROUTES.USERVIEW} element={ <UserViewPage /> } />
            <Route path={ROUTES.USERADD} element={ <UserAddPage /> } />
            <Route path={ROUTES.USEREDIT} element={ <UserEditPage /> } />
            {/* Jobs Route */}
            <Route path={ROUTES.JOBS} element={ <JobsListPage /> } />
            <Route path={ROUTES.JOBVIEW} element={ <JobViewPage /> } />
            <Route path={ROUTES.JOBADD} element={ <JobAddPage /> } />
            <Route path={ROUTES.JOBEDIT} element={ <JobEditPage /> } />
            {/* Applicants Route */}
            <Route path={ROUTES.APPLICANTS} element={ <ApplicantsListPage /> } />
            <Route path={ROUTES.APPLICANTVIEW} element={ <ApplicantViewPage /> } />
            <Route path={ROUTES.APPLICANTADD} element={ <ApplicantAddPage /> } />
            <Route path={ROUTES.APPLICANTEDIT} element={ <ApplicantEditPage /> } />
            {/* Applicant Evaluation Routes */}
            <Route path={ROUTES.APPLICANTEVALUATIONS} element={ <ApplicantEvaluationsListPage /> } />
            <Route path={ROUTES.APPLICANTEVALUATIONVIEW} element={ <ApplicantEvaluationViewPage /> } />
            <Route path={ROUTES.APPLICANTEVALUATIONASSIGN} element={ <ApplicantEvaluationAddPage /> } />
            <Route path={ROUTES.APPLICANTEVALUATIONEDIT} element={ <ApplicantEvaluationEditPage /> } />
            {/* Interviews */}
            <Route path={ROUTES.INTERVIEWS} element={ <InterviewsListPage /> } />
            <Route path={ROUTES.INTERVIEWVIEW} element={ <InterviewViewPage /> } />
            <Route path={ROUTES.INTERVIEWADD} element={ <InterviewAddPage /> } />
            <Route path={ROUTES.INTERVIEWEDIT} element={ <InterviewEditPage /> } />
        </Route>
      </Route>

      {/* Fallback */}
      <Route path="*" element={ <h1>404 - Page Not Found</h1> } />
    </Routes>
)};

export default AppRouter;