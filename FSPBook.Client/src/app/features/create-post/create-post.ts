import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ProfileDto } from '../../core/models/api.models';
import { PostsService } from '../../core/services/posts.service';
import { ProfilesService } from '../../core/services/profiles.service';
import { describeError } from '../../core/utils/http-error';
import { loading, toLoadState } from '../../core/utils/load-state';

const MAX_LENGTH = 2000;

@Component({
  selector: 'app-create-post',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './create-post.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CreatePost {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly postsApi = inject(PostsService);
  private readonly profilesApi = inject(ProfilesService);

  protected readonly maxLength = MAX_LENGTH;
  protected readonly profiles = toSignal(toLoadState(this.profilesApi.list()), {
    initialValue: loading<ProfileDto[]>(),
  });

  protected readonly form = this.fb.group({
    profileId: [0, [Validators.min(1)]],
    content: ['', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(MAX_LENGTH)]],
  });

  protected readonly submitted = signal(false);
  protected readonly saving = signal(false);
  protected readonly success = signal(false);
  protected readonly submitError = signal<string | null>(null);

  protected submit(): void {
    this.submitted.set(true);
    this.submitError.set(null);

    if (this.form.invalid || this.saving()) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    this.postsApi.create(this.form.getRawValue()).subscribe({
      next: () => {
        this.saving.set(false);
        this.success.set(true);
        this.submitted.set(false);
        this.form.controls.content.reset('');
        setTimeout(() => this.success.set(false), 5000);
      },
      error: (error: unknown) => {
        this.saving.set(false);
        this.submitError.set(describeError(error));
      },
    });
  }
}
