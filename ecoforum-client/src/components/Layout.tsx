import React from 'react';
import { Link, useNavigate, useLocation } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import './Layout.css';

interface LayoutProps {
  children: React.ReactNode;
}

const Layout: React.FC<LayoutProps> = ({ children }) => {
  const { user, isAuthenticated, logout } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  const isActiveRoute = (path: string) => {
    return location.pathname === path;
  };

  return (
    <div className="layout">
      <header className="header">
        <nav className="nav">
          <div className="nav-brand">
            <Link to="/">EcoForum</Link>
          </div>
          
          <div className="nav-links">
            <Link 
              to="/" 
              className={`nav-link ${isActiveRoute('/') ? 'active' : ''}`}
            >
              Home
            </Link>
            
            {isAuthenticated ? (
              <>
                <Link 
                  to="/dashboard" 
                  className={`nav-link ${isActiveRoute('/dashboard') ? 'active' : ''}`}
                >
                  Dashboard
                </Link>
                <Link 
                  to="/posts" 
                  className={`nav-link ${isActiveRoute('/posts') ? 'active' : ''}`}
                >
                  Posts
                </Link>
                <Link 
                  to="/posts/create" 
                  className={`nav-link ${isActiveRoute('/posts/create') ? 'active' : ''}`}
                >
                  Create Post
                </Link>
              </>
            ) : (
              <>
                <Link 
                  to="/login" 
                  className={`nav-link ${isActiveRoute('/login') ? 'active' : ''}`}
                >
                  Login
                </Link>
                <Link 
                  to="/register" 
                  className={`nav-link ${isActiveRoute('/register') ? 'active' : ''}`}
                >
                  Register
                </Link>
              </>
            )}
          </div>
          
          {isAuthenticated && (
            <div className="nav-user">
              <span className="user-info">
                Welcome, {user?.username}
                {user?.role === 'Admin' && <span className="admin-badge">Admin</span>}
              </span>
              <button onClick={handleLogout} className="logout-btn">
                Logout
              </button>
            </div>
          )}
        </nav>
      </header>
      
      <main className="main">
        {children}
      </main>
      
      <footer className="footer">
        <p>&copy; 2024 EcoForum. All rights reserved.</p>
      </footer>
    </div>
  );
};

export default Layout;
