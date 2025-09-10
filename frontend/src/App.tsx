import React from 'react';
import './App.css';
import AppRouter from "./application/router/index";
import apiClient from "./infrastructure/api/apiClient";
import { setupTokenInterCeptor } from "./infrastructure/services/interceptors/tokenInterceptor";

setupTokenInterCeptor(apiClient);

function App() {
  return (
    <AppRouter />
  );
}

export default App;