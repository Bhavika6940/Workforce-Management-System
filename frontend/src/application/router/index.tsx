import { Routes, Route } from 'react-router-dom';
import { ROUTES } from './routes';
import PrivateRoute from './PrivateRoute';
import LoginPage from '../../ui/pages/auth/LoginPage';
import ResetPasswordPage from '../../ui/pages/auth/ResetPasswordPage';
import ForgotPasswordPage from '../../ui/pages/auth/ForgotPasswordPage';
import LogoutPage from '../../ui/pages/auth/LogoutPage';
import MainLayout from '../../ui/layouts/MainLayout';
import Dashboard from '../../ui/components/dashboard/Dashboard';
import UsersListPage from '../../ui/pages/users/UserListPage';
import UserViewPage from '../../ui/pages/users/UserViewPage';
import UserEditPage from '../../ui/pages/users/UserEditPage';
import UserAddPage from '../../ui/pages/users/UserAddPage';
import JobsListPage from '../../ui/pages/jobs/JobListPage';
import JobViewPage from '../../ui/pages/jobs/JobViewPage';
import JobEditPage from '../../ui/pages/jobs/JobEditPage';
import JobAddPage from '../../ui/pages/jobs/JobAddPage';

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
        </Route>
      </Route>

      {/* Fallback */}
      <Route path="*" element={ <h1>404 - Page Not Found</h1> } />
    </Routes>
)};

export default AppRouter;