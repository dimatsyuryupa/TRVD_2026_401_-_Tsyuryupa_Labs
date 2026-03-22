export interface Comment {
  id: number;
  content: string;
  author: string;
  authorId: number;
  createdAt: string;
  postId: number;
  parentId?: number;
  replies?: Comment[];
}

export interface CreateCommentRequest {
  content: string;
  postId: number;
  parentId?: number;
}

export interface UpdateCommentRequest {
  content: string;
}

export interface CreateCommentResponse {
  message: string;
  comment: Comment;
}

export interface UpdateCommentResponse {
  message: string;
  comment: Comment;
}

export interface DeleteCommentResponse {
  message: string;
}
