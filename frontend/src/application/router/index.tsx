import { Routes, Route } from 'react-router-dom';
import LoginPage from '../../ui/pages/LoginPage';
import ResetPasswordPage from '../../ui/pages/ResetPasswordPage';
import LogoutPage from '../../ui/pages//LogoutPage';
import Dashboard from '../../ui/components/dashboard/Dashboard';
import { ROUTES } from './routes';
import PrivateRoute from './PrivateRoute';
import MainLayout from '../../ui/layouts/MainLayout';
import UsersListPage from '../../ui/pages/UserListPage';
import UserViewPage from '../../ui/pages/UserViewPage';
import UserEditPage from '../../ui/pages/UserEditPage';
import UserAddPage from '../../ui/pages/UserAddPage';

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
        <Route path={ROUTES.DASHBAORD} element={ <PrivateRoute><Dashboard /></PrivateRoute> } />
        <Route path={ROUTES.USERS} element={ <PrivateRoute><UsersListPage /></PrivateRoute> } />
        <Route path={ROUTES.USERVIEW} element={ <PrivateRoute><UserViewPage /></PrivateRoute> } />
        <Route path={ROUTES.USERADD} element={ <PrivateRoute><UserAddPage /></PrivateRoute> } />
        <Route path={ROUTES.USEREDIT} element={ <PrivateRoute><UserEditPage /></PrivateRoute> } />
        {/* <Route path={ROUTES.USERDELETE} element={ <PrivateRoute><UserViewPage /></PrivateRoute> } /> */}
      </Route>

      {/* Fallback */}
      <Route path="*" element={ <h1>404 - Page Not Found</h1> } />
    </Routes>
)};

export default AppRouter;