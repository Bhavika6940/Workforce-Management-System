import React from 'react';
import "../app/App.css";
import AppRouter from "../../../application/router/index";
import apiClient from "../../../infrastructure/api/apiClient";
import { setupTokenInterCeptor } from "../../../infrastructure/api/tokenInterceptor";

setupTokenInterCeptor(apiClient);

function App() {
  return (
    <AppRouter />
  );
}

export default App;