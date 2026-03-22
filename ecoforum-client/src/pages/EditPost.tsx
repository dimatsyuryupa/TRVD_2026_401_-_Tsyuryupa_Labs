import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useApi } from '../context/ApiContext';
import { Post, UpdatePostRequest } from '../types/post';
import { PostService } from '../services/postService';
import './PostForm.css';

const EditPost: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const { user } = useAuth();
  const api = useApi();
  const navigate = useNavigate();
  const postService = new PostService(api);

  const [post, setPost] = useState<Post | null>(null);
  const [formData, setFormData] = useState<UpdatePostRequest>({
    title: '',
    content: '',
  });
  const [error, setError] = useState<string>('');
  const [isLoading, setIsLoading] = useState<boolean>(false);
  const [isFetching, setIsFetching] = useState<boolean>(true);

  useEffect(() => {
    if (id) {
      fetchPost(parseInt(id));
    }
  }, [id]);

  const fetchPost = async (postId: number) => {
    try {
      setIsFetching(true);
      const fetchedPost = await postService.getPost(postId);
      
      // Check if user can edit this post
      if (fetchedPost.authorId !== user?.id && user?.role !== 'Admin') {
        setError('You can only edit your own posts');
        return;
      }
      
      setPost(fetchedPost);
      setFormData({
        title: fetchedPost.title,
        content: fetchedPost.content,
      });
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to fetch post');
    } finally {
      setIsFetching(false);
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
    const { name, value } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: value,
    }));
    if (error) setError('');
  };

  const validateForm = (): boolean => {
    if (!formData.title.trim()) {
      setError('Please enter a title');
      return false;
    }

    if (formData.title.length < 3) {
      setError('Title must be at least 3 characters long');
      return false;
    }

    if (!formData.content.trim()) {
      setError('Please enter content');
      return false;
    }

    if (formData.content.length < 10) {
      setError('Content must be at least 10 characters long');
      return false;
    }

    return true;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!validateForm() || !post) {
      return;
    }

    setIsLoading(true);
    setError('');

    try {
      await postService.updatePost(post.id, formData);
      navigate(`/posts/${post.id}`, { 
        state: { message: 'Post updated successfully!' } 
      });
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to update post');
    } finally {
      setIsLoading(false);
    }
  };

  if (isFetching) {
    return (
      <div className="post-form">
        <div className="container">
          <div className="loading">
            <div className="spinner"></div>
            <p>Loading post...</p>
          </div>
        </div>
      </div>
    );
  }

  if (error && !post) {
    return (
      <div className="post-form">
        <div className="container">
          <div className="error-container">
            <h2>Access Denied</h2>
            <p>{error}</p>
            <button 
              onClick={() => navigate('/posts')} 
              className="btn btn-primary"
            >
              Back to Posts
            </button>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="post-form">
      <div className="container">
        <div className="form-header">
          <h1>Edit Post ✏️</h1>
          <p>Update your eco-friendly content</p>
        </div>

        <div className="form-container">
          <form onSubmit={handleSubmit} className="post-form-form">
            <div className="form-group">
              <label htmlFor="title" className="form-label">
                Title *
              </label>
              <input
                type="text"
                id="title"
                name="title"
                value={formData.title}
                onChange={handleChange}
                className="form-input"
                placeholder="Enter an engaging title for your post"
                disabled={isLoading}
                minLength={3}
                required
              />
            </div>

            <div className="form-group">
              <label htmlFor="content" className="form-label">
                Content *
              </label>
              <textarea
                id="content"
                name="content"
                value={formData.content}
                onChange={handleChange}
                className="form-textarea"
                placeholder="Share your environmental insights, tips, or ideas..."
                disabled={isLoading}
                minLength={10}
                rows={10}
                required
              />
              <div className="character-count">
                {formData.content.length} characters
              </div>
            </div>

            {error && <div className="error">{error}</div>}

            <div className="form-actions">
              <button
                type="button"
                onClick={() => navigate(`/posts/${post?.id}`)}
                className="btn btn-secondary"
                disabled={isLoading}
              >
                Cancel
              </button>
              <button
                type="submit"
                className="btn btn-primary"
                disabled={isLoading}
              >
                {isLoading ? 'Updating...' : 'Update Post'}
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
};

export default EditPost;
