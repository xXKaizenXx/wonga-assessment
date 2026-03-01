/**
 * App entry. AuthProvider wraps everything. ProtectedRoute guards /user-details.
 */

import { BrowserRouter, Routes, Route, Navigate, Link } from 'react-router-dom';
import { AuthProvider, useAuth } from './context/AuthContext';
import { ProtectedRoute } from './components/ProtectedRoute';
import { RegisterPage } from './pages/RegisterPage';
import { LoginPage } from './pages/LoginPage';
import { UserDetailsPage } from './pages/UserDetailsPage';
import './App.css';

function NavLinks() {
  const { isAuthenticated } = useAuth();
  return (
    <nav className="nav-links">
      {isAuthenticated ? (
        <Link to="/user-details">User Details</Link>
      ) : (
        <>
          <Link to="/login">Login</Link>
          <Link to="/register">Register</Link>
        </>
      )}
    </nav>
  );
}

function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <div className="app">
          <header className="app-header">
            <nav className="nav">
              <Link to="/" className="nav-brand">Wonga Assessment</Link>
              <NavLinks />
            </nav>
          </header>

          <main className="app-main">
            <Routes>
              {/* Root goes to register */}
              <Route path="/" element={<Navigate to="/register" replace />} />
              <Route path="/register" element={<RegisterPage />} />
              <Route path="/login" element={<LoginPage />} />
              {/* Requires login */}
              <Route
                path="/user-details"
                element={
                  <ProtectedRoute>
                    <UserDetailsPage />
                  </ProtectedRoute>
                }
              />
              {/* Unknown routes go to register */}
              <Route path="*" element={<Navigate to="/register" replace />} />
            </Routes>
          </main>

          <footer className="app-footer">
            <p>Wonga Assessment - React + C# + PostgreSQL</p>
          </footer>
        </div>
      </BrowserRouter>
    </AuthProvider>
  );
}

export default App;
