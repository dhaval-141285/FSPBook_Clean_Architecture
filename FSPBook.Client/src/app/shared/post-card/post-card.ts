import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PostDto } from '../../core/models/api.models';
import { Avatar } from '../avatar/avatar';

@Component({
  selector: 'app-post-card',
  imports: [RouterLink, DatePipe, Avatar],
  templateUrl: './post-card.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PostCard {
  readonly post = input.required<PostDto>();
}
