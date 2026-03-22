import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useApi } from '../context/ApiContext';
import { CreatePostRequest } from '../types/post';
import { PostService } from '../services/postService';
import './PostForm.css';

const CreatePost: React.FC = () => {
  const [formData, setFormData] = useState<CreatePostRequest>({
    title: '',
    content: '',
  });
  const [error, setError] = useState<string>('');
  const [isLoading, setIsLoading] = useState<boolean>(false);

  const api = useApi();
  const navigate = useNavigate();
  const postService = new PostService(api);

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

    if (!validateForm()) {
      return;
    }

    setIsLoading(true);
    setError('');

    try {
      await postService.createPost(formData);
      navigate('/posts', { 
        state: { message: 'Post created successfully!' } 
      });
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to create post');
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="post-form">
      <div className="container">
        <div className="form-header">
          <h1>Create New Post 🌍</h1>
          <p>Share your eco-friendly ideas with the community</p>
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
                onClick={() => navigate('/posts')}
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
                {isLoading ? 'Creating...' : 'Create Post'}
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
};

export default CreatePost;
