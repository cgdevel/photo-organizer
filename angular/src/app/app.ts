import { Component } from '@angular/core';
import { PhotoOrganizerComponent } from './photo-organizer/photo-organizer.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [PhotoOrganizerComponent],
  template: `<app-photo-organizer />`,
})
export class App {}
