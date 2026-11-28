// Contracts of the FSPBook API (v1). Property names match the server's camelCase JSON.

export interface PostDto {
  id: number;
  content: string;
  dateTimePosted: string;
  authorId: number;
  authorName: string;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPrevious: boolean;
  hasNext: boolean;
  firstItemNumber: number;
  lastItemNumber: number;
}

export interface CreatePostRequest {
  profileId: number;
  content: string;
}

export interface ProfileDto {
  id: number;
  fullName: string;
  jobTitle: string;
}

export interface ProfileDetailsDto extends ProfileDto {
  posts: PostDto[];
}

export interface NewsHeadlineDto {
  title: string;
  url: string;
  source: string | null;
  description: string | null;
  publishedAt: string | null;
}

export interface NewsFeedDto {
  succeeded: boolean;
  error: string | null;
  headlines: NewsHeadlineDto[];
}
