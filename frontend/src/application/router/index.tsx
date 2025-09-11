import { Routes, Route } from 'react-router-dom';
import LoginPage from '../../ui/pages/auth/LoginPage';
import ResetPasswordPage from '../../ui/pages/auth/ResetPasswordPage';
import LogoutPage from '../../ui/pages/auth/LogoutPage';
import Dashboard from '../../ui/components/Dashboard/dashboard';
import { ROUTES } from './routes';
import PrivateRoute from './PrivateRoute';
import MainLayout from '../../ui/layouts/MainLayout';

const AppRouter = () => {
  return (
    <Routes>
      {/* Public Routes */}
      <Route path={ROUTES.ROOT} element={<LoginPage />}/>
      <Route path={ROUTES.LOGIN} element={<LoginPage />} />
      <Route path={ROUTES.RESET_PASSWORD} element={<ResetPasswordPage />} />
      <Route path={ROUTES.LOGOUT} element={ <LogoutPage /> } />
      
      <Route element={ 
        <MainLayout>
          <Dashboard />
        </MainLayout>
        
        }>
        {/* Add more pages here */}
        <Route path={ROUTES.DASHBAORD} element={  <PrivateRoute><Dashboard /></PrivateRoute> } />
      </Route>

      {/* Fallback */}
      <Route path="*" element={ <h1>404 - Page Not Found</h1> } />
    </Routes>
)};

export default AppRouter;