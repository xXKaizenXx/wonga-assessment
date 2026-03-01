/**
 * Blocks access unless logged in. Redirects to login otherwise.
 */

import { Navigate, useLocation } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export function ProtectedRoute({ children }) {
  const { isAuthenticated, loading } = useAuth();
  const location = useLocation();

  if (loading) {
    return (
      <div className="page loading">
        <p>Loading...</p>
      </div>
    );
  }

  if (!isAuthenticated) {
    // Send user back to where they were trying to go
    return <Navigate to="/login" state={{ from: location }} replace />;
  }

  return children;
}
