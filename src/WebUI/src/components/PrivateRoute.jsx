import React from 'react';
import { Navigate, useLocation } from 'react-router-dom';
import auth from '../services/auth';
export default function PrivateRoute({ children }) {
  const token = auth.getToken();
  const location = useLocation();
  if (!token) return <Navigate to="/login" state={{ from: location }} replace />;
  return children;
}
