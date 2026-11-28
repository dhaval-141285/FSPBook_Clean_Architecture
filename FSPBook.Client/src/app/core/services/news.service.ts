import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { NewsFeedDto } from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class NewsService {
  private readonly http = inject(HttpClient);

  technology(): Observable<NewsFeedDto> {
    return this.http.get<NewsFeedDto>(`${environment.apiBaseUrl}/news/technology`);
  }
}
