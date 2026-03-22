import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useApi } from '../context/ApiContext';
import { Post } from '../types/post';
import { PostService } from '../services/postService';
import './Dashboard.css';

const Dashboard: React.FC = () => {
  const { user } = useAuth();
  const api = useApi();
  const postService = new PostService(api);

  const [posts, setPosts] = useState<Post[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string>('');

  useEffect(() => {
    fetchUserPosts();
  }, []);

  const fetchUserPosts = async () => {
    try {
      setLoading(true);
      const allPosts = await postService.getPosts();
      // Filter posts by current user
      const userPosts = allPosts.filter(post => post.authorId === user?.id);
      setPosts(userPosts);
    } catch (err: any) {
      setError('Failed to fetch your posts');
      console.error('Error fetching posts:', err);
    } finally {
      setLoading(false);
    }
  };

  const handleDeletePost = async (postId: number) => {
    if (!window.confirm('Are you sure you want to delete this post?')) {
      return;
    }

    try {
      await postService.deletePost(postId);
      setPosts(posts.filter(post => post.id !== postId));
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to delete post');
    }
  };

  if (loading) {
    return (
      <div className="dashboard">
        <div className="container">
          <div className="loading">
            <div className="spinner"></div>
            <p>Loading your dashboard...</p>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="dashboard">
      <div className="container">
        <div className="dashboard-header">
          <h1>Welcome to your Dashboard, {user?.username}! 👋</h1>
          <p>Manage your posts and track your eco-journey</p>
        </div>

        {error && <div className="error-message">{error}</div>}

        <div className="dashboard-stats">
          <div className="stat-card">
            <h3>{posts.length}</h3>
            <p>Your Posts</p>
          </div>
          <div className="stat-card">
            <h3>{user?.role}</h3>
            <p>Your Role</p>
          </div>
          <div className="stat-card">
            <h3>🌍</h3>
            <p>Eco Warrior</p>
          </div>
        </div>

        <div className="dashboard-actions">
          <Link to="/posts/create" className="btn btn-primary">
            Create New Post
          </Link>
          <Link to="/posts" className="btn btn-secondary">
            Browse All Posts
          </Link>
        </div>

        <div className="dashboard-posts">
          <h2>Your Recent Posts</h2>
          {posts.length === 0 ? (
            <div className="empty-state">
              <h3>No posts yet</h3>
              <p>Start sharing your eco-friendly ideas with the community!</p>
              <Link to="/posts/create" className="btn btn-primary">
                Create Your First Post
              </Link>
            </div>
          ) : (
            <div className="posts-grid">
              {posts.map(post => (
                <div key={post.id} className="post-card">
                  <h3>{post.title}</h3>
                  <p className="post-excerpt">
                    {post.content.length > 100 
                      ? `${post.content.substring(0, 100)}...` 
                      : post.content}
                  </p>
                  <div className="post-actions">
                    <Link 
                      to={`/posts/${post.id}`} 
                      className="btn btn-secondary btn-sm"
                    >
                      View
                    </Link>
                    <Link 
                      to={`/posts/${post.id}/edit`} 
                      className="btn btn-primary btn-sm"
                    >
                      Edit
                    </Link>
                    <button
                      onClick={() => handleDeletePost(post.id)}
                      className="btn btn-danger btn-sm"
                    >
                      Delete
                    </button>
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  );
};

export default Dashboard;
