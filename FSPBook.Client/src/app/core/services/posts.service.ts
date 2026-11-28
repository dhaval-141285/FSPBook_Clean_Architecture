import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreatePostRequest, PagedResult, PostDto } from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class PostsService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiBaseUrl}/posts`;

  list(page: number, pageSize: number): Observable<PagedResult<PostDto>> {
    return this.http.get<PagedResult<PostDto>>(this.url, { params: { page, pageSize } });
  }

  create(request: CreatePostRequest): Observable<PostDto> {
    return this.http.post<PostDto>(this.url, request);
  }
}
