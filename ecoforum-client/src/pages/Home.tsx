import React from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import './Home.css';

const Home: React.FC = () => {
  const { isAuthenticated, user } = useAuth();

  return (
    <div className="home">
      <div className="container">
        <div className="hero">
          <h1>Welcome to EcoForum</h1>
          <p>A platform for discussing environmental topics and sharing eco-friendly ideas</p>
          
          {!isAuthenticated ? (
            <div className="hero-actions">
              <Link to="/register" className="btn btn-primary">
                Get Started
              </Link>
              <Link to="/login" className="btn btn-secondary">
                Sign In
              </Link>
            </div>
          ) : (
            <div className="hero-actions">
              <Link to="/dashboard" className="btn btn-primary">
                Go to Dashboard
              </Link>
              <Link to="/posts" className="btn btn-secondary">
                Browse Posts
              </Link>
            </div>
          )}
        </div>

        <div className="features">
          <div className="feature-card">
            <h3>🌍 Environmental Discussions</h3>
            <p>Join conversations about climate change, sustainability, and green living.</p>
          </div>
          
          <div className="feature-card">
            <h3>💡 Share Ideas</h3>
            <p>Post your eco-friendly tips and learn from the community.</p>
          </div>
          
          <div className="feature-card">
            <h3>🤝 Community Driven</h3>
            <p>Connect with like-minded individuals passionate about the environment.</p>
          </div>
        </div>

        {isAuthenticated && (
          <div className="user-welcome">
            <h2>Welcome back, {user?.username}! 👋</h2>
            <p>Ready to continue your eco-journey?</p>
            <div className="quick-actions">
              <Link to="/posts/create" className="btn btn-primary">
                Create New Post
              </Link>
              <Link to="/posts" className="btn btn-secondary">
                View All Posts
              </Link>
            </div>
          </div>
        )}
      </div>
    </div>
  );
};

export default Home;
