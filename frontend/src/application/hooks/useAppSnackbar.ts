import { useDispatch } from 'react-redux';
import { showSnackbar  } from '../features/snackbar/snackbarSlice';
import { useCallback } from 'react';

export const useAppSnackbar = () => {
  const dispatch = useDispatch();

  const showMessage = useCallback (
    (message: string, severity: 'success' | 'error' | 'info' | 'warning' = 'info') => {
        dispatch(showSnackbar({ message, severity }));
    }, [dispatch]);
  return { showMessage };
};

