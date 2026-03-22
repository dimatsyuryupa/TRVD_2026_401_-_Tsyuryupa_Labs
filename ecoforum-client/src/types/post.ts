export interface Post {
  id: number;
  title: string;
  content: string;
  author: string;
  authorId: number;
}

export interface CreatePostRequest {
  title: string;
  content: string;
}

export interface UpdatePostRequest {
  title: string;
  content: string;
}

export interface PostResponse {
  id: number;
  title: string;
  content: string;
  author: string;
  authorId: number;
}

export interface CreatePostResponse {
  message: string;
}

export interface UpdatePostResponse {
  message: string;
  post: Post;
}

export interface DeletePostResponse {
  message: string;
}
