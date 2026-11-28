import { ChangeDetectionStrategy, Component, effect, inject, input, numberAttribute } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { Title } from '@angular/platform-browser';
import { RouterLink } from '@angular/router';
import { switchMap } from 'rxjs';
import { ProfileDetailsDto } from '../../core/models/api.models';
import { ProfilesService } from '../../core/services/profiles.service';
import { loading, toLoadState } from '../../core/utils/load-state';
import { Avatar } from '../../shared/avatar/avatar';
import { PostCard } from '../../shared/post-card/post-card';

@Component({
  selector: 'app-profile',
  imports: [RouterLink, Avatar, PostCard],
  templateUrl: './profile.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Profile {
  private readonly profilesApi = inject(ProfilesService);
  private readonly title = inject(Title);

  /** Bound from the :id route parameter. */
  readonly id = input.required({ transform: numberAttribute });

  protected readonly state = toSignal(
    toObservable(this.id).pipe(switchMap((id) => toLoadState(this.profilesApi.get(id)))),
    { initialValue: loading<ProfileDetailsDto>() },
  );

  constructor() {
    effect(() => {
      const state = this.state();
      if (state.status === 'ready') {
        this.title.setTitle(`${state.data.fullName} · FSPBook`);
      }
    });
  }
}
