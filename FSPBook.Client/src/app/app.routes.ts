import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    title: 'Home · FSPBook',
    loadComponent: () => import('./features/home/home').then((m) => m.Home),
  },
  {
    path: 'people',
    title: 'People · FSPBook',
    loadComponent: () => import('./features/people/people').then((m) => m.People),
  },
  {
    path: 'profile/:id',
    title: 'Profile · FSPBook',
    loadComponent: () => import('./features/profile/profile').then((m) => m.Profile),
  },
  {
    path: 'create',
    title: 'Create post · FSPBook',
    loadComponent: () => import('./features/create-post/create-post').then((m) => m.CreatePost),
  },
  {
    path: '**',
    title: 'Not found · FSPBook',
    loadComponent: () => import('./features/not-found/not-found').then((m) => m.NotFound),
  },
];
