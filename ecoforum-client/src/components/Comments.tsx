import React, { useState, useEffect } from 'react';
import { useAuth } from '../context/AuthContext';
import { useApi } from '../context/ApiContext';
import { Comment } from '../types/comment';
import { CommentService } from '../services/commentService';
import './Comments.css';

interface CommentsProps {
  postId: number;
}

const Comments: React.FC<CommentsProps> = ({ postId }) => {
  const { user } = useAuth();
  const api = useApi();
  const commentService = new CommentService(api);

  const [comments, setComments] = useState<Comment[]>([]);
  const [newComment, setNewComment] = useState<string>('');
  const [editingComment, setEditingComment] = useState<number | null>(null);
  const [editContent, setEditContent] = useState<string>('');
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string>('');

  useEffect(() => {
    fetchComments();
  }, [postId]);

  const fetchComments = async () => {
    try {
      setLoading(true);
      const fetchedComments = await commentService.getCommentsByPost(postId);
      
      // Build comment tree with nested replies
      const commentTree = buildCommentTree(fetchedComments);
      setComments(commentTree);
    } catch (err: any) {
      setError('Failed to fetch comments');
      console.error('Error fetching comments:', err);
    } finally {
      setLoading(false);
    }
  };

  const buildCommentTree = (flatComments: Comment[]): Comment[] => {
    const commentMap = new Map<number, Comment>();
    const rootComments: Comment[] = [];

    // Create map of all comments
    flatComments.forEach(comment => {
      commentMap.set(comment.id, { ...comment, replies: [] });
    });

    // Build tree structure
    flatComments.forEach(comment => {
      if (comment.parentId) {
        const parent = commentMap.get(comment.parentId);
        if (parent && parent.replies) {
          parent.replies.push(commentMap.get(comment.id)!);
        }
      } else {
        const commentData = commentMap.get(comment.id);
        if (commentData) {
          rootComments.push(commentData);
        }
      }
    });

    return rootComments;
  };

  const handleCreateComment = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!newComment.trim()) {
      setError('Comment cannot be empty');
      return;
    }

    if (newComment.length > 2000) {
      setError('Comment cannot exceed 2000 characters');
      return;
    }

    try {
      setError('');
      const response = await commentService.createComment({
        content: newComment.trim(),
        postId
      });
      
      // Refetch comments to rebuild tree
      await fetchComments();
      setNewComment('');
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to create comment');
    }
  };

  const handleEditComment = async (comment: Comment) => {
    setEditingComment(comment.id);
    setEditContent(comment.content);
  };

  const handleSaveEdit = async (commentId: number) => {
    if (!editContent.trim()) {
      setError('Comment cannot be empty');
      return;
    }

    if (editContent.length > 2000) {
      setError('Comment cannot exceed 2000 characters');
      return;
    }

    try {
      setError('');
      const response = await commentService.updateComment(commentId, {
        content: editContent.trim()
      });
      
      await fetchComments();
      setEditingComment(null);
      setEditContent('');
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to update comment');
    }
  };

  const handleDeleteComment = (commentId: number, authorId: number) => {
    if (authorId !== user?.id && user?.role !== 'Admin') {
      setError('You can only delete your own comments');
      return;
    }

    if (!window.confirm('Are you sure you want to delete this comment?')) {
      return;
    }

    try {
      setError('');
      commentService.deleteComment(commentId).then(() => {
        fetchComments();
      });
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to delete comment');
    }
  };

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleString();
  };

  if (loading) {
    return (
      <div className="comments">
        <div className="loading">
          <div className="spinner"></div>
          <p>Loading comments...</p>
        </div>
      </div>
    );
  }

  return (
    <div className="comments">
      <div className="comments-header">
        <h3>Comments ({comments.length})</h3>
      </div>

      {error && <div className="error-message">{error}</div>}

      {/* Comments List */}
      <div className="comments-list">
        {comments.length === 0 ? (
          <div className="no-comments">
            <p>No comments yet. Be the first to comment!</p>
          </div>
        ) : (
          comments.map(comment => (
            <CommentItem
              key={comment.id}
              comment={comment}
              onEdit={handleEditComment}
              onSaveEdit={handleSaveEdit}
              onDelete={handleDeleteComment}
              editingComment={editingComment}
              editContent={editContent}
            />
          ))
        )}
      </div>

      {/* Create Comment Form */}
      <div className="create-comment">
          <form onSubmit={handleCreateComment} className="comment-form">
              <textarea
                  value={newComment}
                  onChange={(e) => setNewComment(e.target.value)}
                  placeholder="Write a comment..."
                  className="comment-textarea"
                  rows={3}
                  maxLength={2000}
              />
              <div className="comment-actions">
                  <span className="character-count">{newComment.length}/2000</span>
                  <button type="submit" className="btn btn-primary" disabled={!newComment.trim()}>
                      Post Comment
                  </button>
              </div>
          </form>
      </div>
    </div>
  );
};

interface CommentItemProps {
  comment: Comment;
  onEdit: (comment: Comment) => void;
  onSaveEdit: (commentId: number) => void;
  onDelete: (commentId: number, authorId: number) => void;
  level?: number;
  editingComment?: number | null;
  editContent?: string;
}

const CommentItem: React.FC<CommentItemProps> = ({ 
  comment, 
  onEdit, 
  onSaveEdit,
  onDelete, 
  level = 0,
  editingComment,
  editContent
}) => {
  const { user } = useAuth();

  const handleEdit = (comment: Comment) => {
    onEdit(comment);
  };

  const handleDelete = (commentId: number, authorId: number) => {
    onDelete(commentId, authorId);
  };

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleString();
  };

  const marginLeft = level * 20;

  return (
    <div className={`comment ${level > 0 ? 'comment-reply' : ''}`} style={{ marginLeft: `${marginLeft}px` }}>
      <div className="comment-header">
        <div className="comment-author">
          <strong>{comment.author}</strong>
          {user?.role === 'Admin' && (
            <span className="admin-badge">Admin</span>
          )}
        </div>
        <div className="comment-date">
          {formatDate(comment.createdAt)}
        </div>
      </div>
      
      {editingComment === comment.id ? (
        <div className="edit-comment">
          <form onSubmit={(e) => { e.preventDefault(); onSaveEdit(comment.id); }} className="comment-form">
            <textarea
              value={editContent || ''}
              onChange={(e) => onEdit({ ...comment, content: e.target.value })}
              placeholder="Edit your comment..."
              className="comment-textarea"
              rows={3}
              maxLength={2000}
            />
            <div className="edit-actions">
              <span className="character-count">{(editContent || '').length}/2000</span>
              <button type="submit" className="btn btn-primary btn-sm">
                Save
              </button>
              <button
                type="button"
                onClick={() => onEdit({ ...comment, content: comment.content })}
                className="btn btn-secondary btn-sm"
              >
                Cancel
              </button>
            </div>
          </form>
        </div>
      ) : (
        <>
          <div className="comment-content">
            <p>{comment.content}</p>
          </div>

          <div className="comment-actions">
            {(user?.id === comment.authorId || user?.role === 'Admin') && (
              <>
                <button
                  onClick={() => handleEdit(comment)}
                  className="btn btn-secondary btn-sm"
                >
                  Edit
                </button>
                <button
                  onClick={() => handleDelete(comment.id, comment.authorId)}
                  className="btn btn-danger btn-sm"
                >
                  Delete
                </button>
              </>
            )}
          </div>
        </>
      )}
    </div>
  );
};

export default Comments;
