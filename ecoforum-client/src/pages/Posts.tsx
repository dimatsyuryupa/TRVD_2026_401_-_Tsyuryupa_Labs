import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useApi } from '../context/ApiContext';
import { Post } from '../types/post';
import { PostService } from '../services/postService';
import './Posts.css';

const Posts: React.FC = () => {
  const { user } = useAuth();
  const api = useApi();
  const postService = new PostService(api);

  const [posts, setPosts] = useState<Post[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string>('');
  const [searchTerm, setSearchTerm] = useState<string>('');

  useEffect(() => {
    fetchPosts();
  }, []);

  const fetchPosts = async () => {
    try {
      setLoading(true);
      const fetchedPosts = await postService.getPosts();
      setPosts(fetchedPosts);
    } catch (err: any) {
      setError('Failed to fetch posts');
      console.error('Error fetching posts:', err);
    } finally {
      setLoading(false);
    }
  };

  const handleDeletePost = async (postId: number, authorId: number) => {
    if (authorId !== user?.id && user?.role !== 'Admin') {
      setError('You can only delete your own posts');
      return;
    }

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

  const filteredPosts = posts.filter(post =>
    post.title.toLowerCase().includes(searchTerm.toLowerCase()) ||
    post.content.toLowerCase().includes(searchTerm.toLowerCase()) ||
    post.author.toLowerCase().includes(searchTerm.toLowerCase())
  );

  if (loading) {
    return (
      <div className="posts">
        <div className="container">
          <div className="loading">
            <div className="spinner"></div>
            <p>Loading posts...</p>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="posts">
      <div className="container">
        <div className="posts-header">
          <h1>EcoForum Posts 🌍</h1>
          <p>Discover and share environmental insights</p>
        </div>

        {error && <div className="error-message">{error}</div>}

        <div className="posts-controls">
          <div className="search-box">
            <input
              type="text"
              placeholder="Search posts..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              className="form-input"
            />
          </div>
          <Link to="/posts/create" className="btn btn-primary">
            Create New Post
          </Link>
        </div>

        {filteredPosts.length === 0 ? (
          <div className="empty-state">
            <h3>{searchTerm ? 'No posts found' : 'No posts yet'}</h3>
            <p>
              {searchTerm 
                ? 'Try adjusting your search terms'
                : 'Be the first to share your eco-friendly ideas!'
              }
            </p>
            {!searchTerm && (
              <Link to="/posts/create" className="btn btn-primary">
                Create First Post
              </Link>
            )}
          </div>
        ) : (
          <div className="posts-grid">
            {filteredPosts.map(post => (
              <div key={post.id} className="post-card">
                <div className="post-header">
                  <h3>{post.title}</h3>
                  <div className="post-meta">
                    <span className="post-author">by {post.author}</span>
                    {user?.role === 'Admin' && (
                      <span className="admin-badge">Admin</span>
                    )}
                  </div>
                </div>
                
                <div className="post-content">
                  <p>
                    {post.content.length > 150 
                      ? `${post.content.substring(0, 150)}...` 
                      : post.content}
                  </p>
                </div>

                <div className="post-actions">
                  <Link 
                    to={`/posts/${post.id}`} 
                    className="btn btn-secondary btn-sm"
                  >
                    Read More
                  </Link>
                  
                  {(user?.id === post.authorId || user?.role === 'Admin') && (
                    <>
                      <Link 
                        to={`/posts/${post.id}/edit`} 
                        className="btn btn-primary btn-sm"
                      >
                        Edit
                      </Link>
                      <button
                        onClick={() => handleDeletePost(post.id, post.authorId)}
                        className="btn btn-danger btn-sm"
                      >
                        Delete
                      </button>
                    </>
                  )}
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
};

export default Posts;
