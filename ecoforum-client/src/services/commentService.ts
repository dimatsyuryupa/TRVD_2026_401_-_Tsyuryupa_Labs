import { AxiosInstance } from 'axios';
import { 
  Comment, 
  CreateCommentRequest, 
  UpdateCommentRequest, 
  CreateCommentResponse,
  UpdateCommentResponse,
  DeleteCommentResponse 
} from '../types/comment';

export class CommentService {
  constructor(private api: AxiosInstance) {}

  async getCommentsByPost(postId: number): Promise<Comment[]> {
    const response = await this.api.get<Comment[]>(`/comments/post/${postId}`);
    return response.data;
  }

  async getComment(id: number): Promise<Comment> {
    const response = await this.api.get<Comment>(`/comments/${id}`);
    return response.data;
  }

  async createComment(commentData: CreateCommentRequest): Promise<CreateCommentResponse> {
    const response = await this.api.post<CreateCommentResponse>('/comments', {
      content: commentData.content,
      postId: commentData.postId,
      parentId: commentData.parentId
    });
    return response.data;
  }

  async updateComment(id: number, commentData: UpdateCommentRequest): Promise<UpdateCommentResponse> {
    const response = await this.api.put<UpdateCommentResponse>(`/comments/${id}`, commentData);
    return response.data;
  }

  async deleteComment(id: number): Promise<DeleteCommentResponse> {
    const response = await this.api.delete<DeleteCommentResponse>(`/comments/${id}`);
    return response.data;
  }
}
