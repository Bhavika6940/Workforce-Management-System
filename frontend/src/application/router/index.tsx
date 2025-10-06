import { Routes, Route } from 'react-router-dom';
import { ROUTES } from './routes';
import PrivateRoute from './PrivateRoute';
import LoginPage from '../../ui/pages/auth/LoginPage';
import ResetPasswordPage from '../../ui/pages/auth/ResetPasswordPage';
import ForgotPasswordPage from '../../ui/pages/auth/ForgotPasswordPage';
import LogoutPage from '../../ui/pages/auth/LogoutPage';
import MainLayout from '../../ui/layouts/MainLayout';
import { ProtectedRoute } from './ProtectedRoute';
import { protectedRoutes } from './routeConfig';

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
           {/*All Protected Routes */}
            {protectedRoutes.map(({ path, element, permission }) => (
              <Route 
                key={path}
                path={path} 
                element={ permission ? (
                <ProtectedRoute permission={permission}>
                  {element}
                </ProtectedRoute>
                ) : element
              }/>
            ))}

        </Route>
      </Route>

      {/* Fallback */}
      <Route path="*" element={ <h1>404 - Page Not Found</h1> } />
    </Routes>
)};

export default AppRouter;