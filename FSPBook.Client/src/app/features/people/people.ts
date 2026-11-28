import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { ProfileDto } from '../../core/models/api.models';
import { ProfilesService } from '../../core/services/profiles.service';
import { loading, toLoadState } from '../../core/utils/load-state';
import { Avatar } from '../../shared/avatar/avatar';

/** Directory of everyone in FSPBook - every card links to that person's profile page. */
@Component({
  selector: 'app-people',
  imports: [RouterLink, Avatar],
  templateUrl: './people.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class People {
  private readonly profilesApi = inject(ProfilesService);

  protected readonly people = toSignal(toLoadState(this.profilesApi.list()), {
    initialValue: loading<ProfileDto[]>(),
  });

  protected readonly placeholders = [1, 2, 3, 4, 5, 6];
}
