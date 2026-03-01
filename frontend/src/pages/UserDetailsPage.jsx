/**
 * Shows user profile. Protected route. Data from AuthContext.
 */

import { useAuth } from '../context/AuthContext';

export function UserDetailsPage() {
  const { user, logout } = useAuth();

  if (!user) {
    return (
      <div className="page user-details-page">
        <div className="user-details-card loading-card">
          <div className="loading-spinner" />
          <p className="loading-text">Loading your profile...</p>
        </div>
      </div>
    );
  }

  const initial = user.firstName?.[0]?.toUpperCase() || '?';

  return (
    <div className="page user-details-page">
      <div className="user-details-card">
        <div className="profile-avatar" aria-hidden>{initial}</div>
        <h1>Your Profile</h1>
        <p className="user-details-subtitle">Here are your account details</p>

        <div className="user-details-grid">
          <div className="detail-item">
            <span className="detail-label">First Name</span>
            <span className="detail-value">{user.firstName}</span>
          </div>
          <div className="detail-item">
            <span className="detail-label">Last Name</span>
            <span className="detail-value">{user.lastName}</span>
          </div>
          <div className="detail-item">
            <span className="detail-label">Email</span>
            <span className="detail-value">{user.email}</span>
          </div>
        </div>

        <button onClick={logout} className="btn btn-secondary">
          Log Out
        </button>
      </div>
    </div>
  );
}
