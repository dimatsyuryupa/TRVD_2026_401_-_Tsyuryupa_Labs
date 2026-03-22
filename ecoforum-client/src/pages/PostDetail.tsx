import React, { useState, useEffect } from 'react';
import { useParams, Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useApi } from '../context/ApiContext';
import { Post } from '../types/post';
import { PostService } from '../services/postService';
import Comments from '../components/Comments';
import './PostDetail.css';

const PostDetail: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const { user } = useAuth();
  const api = useApi();
  const navigate = useNavigate();
  const postService = new PostService(api);

  const [post, setPost] = useState<Post | null>(null);
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string>('');

  useEffect(() => {
    if (id) {
      fetchPost(parseInt(id));
    }
  }, [id]);

  const fetchPost = async (postId: number) => {
    try {
      setLoading(true);
      const fetchedPost = await postService.getPost(postId);
      setPost(fetchedPost);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to fetch post');
    } finally {
      setLoading(false);
    }
  };

  const handleDeletePost = async () => {
    if (!post) return;
    
    if (post.authorId !== user?.id && user?.role !== 'Admin') {
      setError('You can only delete your own posts');
      return;
    }

    if (!window.confirm('Are you sure you want to delete this post? This action cannot be undone.')) {
      return;
    }

    try {
      await postService.deletePost(post.id);
      navigate('/posts', { 
        state: { message: 'Post deleted successfully!' } 
      });
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to delete post');
    }
  };

  const canEdit = () => {
    return post && (user?.id === post.authorId || user?.role === 'Admin');
  };

  const canDelete = () => {
    return post && (user?.id === post.authorId || user?.role === 'Admin');
  };

  if (loading) {
    return (
      <div className="post-detail">
        <div className="container">
          <div className="loading">
            <div className="spinner"></div>
            <p>Loading post...</p>
          </div>
        </div>
      </div>
    );
  }

  if (error || !post) {
    return (
      <div className="post-detail">
        <div className="container">
          <div className="error-container">
            <h2>Post Not Found</h2>
            <p>{error || 'The post you are looking for does not exist.'}</p>
            <Link to="/posts" className="btn btn-primary">
              Back to Posts
            </Link>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="post-detail">
      <div className="container">
        <div className="post-header">
          <div className="post-breadcrumb">
            <Link to="/posts">Posts</Link>
            <span>›</span>
            <span>{post.title}</span>
          </div>
          
          <h1>{post.title}</h1>
          
          <div className="post-meta">
            <div className="post-author-info">
              <span className="post-author">by {post.author}</span>
              {user?.role === 'Admin' && (
                <span className="admin-badge">Admin</span>
              )}
            </div>
            
            {canEdit() && (
              <div className="post-actions">
                <Link 
                  to={`/posts/${post.id}/edit`} 
                  className="btn btn-primary btn-sm"
                >
                  Edit
                </Link>
                <button
                  onClick={handleDeletePost}
                  className="btn btn-danger btn-sm"
                >
                  Delete
                </button>
              </div>
            )}
          </div>
        </div>

        <div className="post-content">
          <div className="post-body">
            {post.content.split('\n').map((paragraph, index) => (
              <p key={index}>{paragraph}</p>
            ))}
          </div>
        </div>

        {/* Comments Section */}
        {post && (
          <Comments postId={post.id} />
        )}

        <div className="post-footer">
          <div className="post-navigation">
            <Link to="/posts" className="btn btn-secondary">
              ← Back to Posts
            </Link>
            {canEdit() && (
              <Link 
                to={`/posts/${post.id}/edit`} 
                className="btn btn-primary"
              >
                Edit Post
              </Link>
            )}
          </div>
        </div>
      </div>
    </div>
  );
};

export default PostDetail;
