import { AxiosInstance } from 'axios';
import { 
  Post, 
  CreatePostRequest, 
  UpdatePostRequest, 
  PostResponse, 
  CreatePostResponse,
  UpdatePostResponse,
  DeletePostResponse 
} from '../types/post';

export class PostService {
  constructor(private api: AxiosInstance) {}

  async getPosts(): Promise<Post[]> {
    const response = await this.api.get<Post[]>('/posts');
    return response.data;
  }

  async getPost(id: number): Promise<Post> {
    const response = await this.api.get<Post>(`/posts/${id}`);
    return response.data;
  }

  async createPost(postData: CreatePostRequest): Promise<CreatePostResponse> {
    const response = await this.api.post<CreatePostResponse>('/posts', postData);
    return response.data;
  }

  async updatePost(id: number, postData: UpdatePostRequest): Promise<UpdatePostResponse> {
    const response = await this.api.put<UpdatePostResponse>(`/posts/${id}`, postData);
    return response.data;
  }

  async deletePost(id: number): Promise<DeletePostResponse> {
    const response = await this.api.delete<DeletePostResponse>(`/posts/${id}`);
    return response.data;
  }
}
