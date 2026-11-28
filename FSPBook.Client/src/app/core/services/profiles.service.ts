import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ProfileDetailsDto, ProfileDto } from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class ProfilesService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiBaseUrl}/profiles`;

  list(): Observable<ProfileDto[]> {
    return this.http.get<ProfileDto[]>(this.url);
  }

  get(id: number): Observable<ProfileDetailsDto> {
    return this.http.get<ProfileDetailsDto>(`${this.url}/${id}`);
  }
}
