import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CommonModule, AsyncPipe } from '@angular/common';
import { ModalComponent } from './components/modal/modal.component';
import { ModalService } from './services/modal.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, ModalComponent, CommonModule, AsyncPipe],
  template: `
    <router-outlet></router-outlet>
    <app-modal 
      [isVisible]="(modalService.modal$ | async)?.isVisible || false"
      [title]="(modalService.modal$ | async)?.title || ''"
      [message]="(modalService.modal$ | async)?.message || ''"
      [type]="(modalService.modal$ | async)?.type || 'info'"
      (close)="modalService.close()"
    ></app-modal>
  `
})
export class AppComponent {
  title = 'Office Request Portal';
  
  constructor(public modalService: ModalService) {}
}
