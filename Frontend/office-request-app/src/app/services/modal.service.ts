import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

export interface ModalConfig {
  isVisible: boolean;
  title: string;
  message: string;
  type: 'success' | 'error' | 'info' | 'warning';
}

@Injectable({
  providedIn: 'root'
})
export class ModalService {
  private modalSubject = new BehaviorSubject<ModalConfig>({
    isVisible: false,
    title: '',
    message: '',
    type: 'info'
  });

  modal$ = this.modalSubject.asObservable();

  showSuccess(message: string, title: string = 'Success') {
    this.modalSubject.next({
      isVisible: true,
      title,
      message,
      type: 'success'
    });
  }

  showError(message: string, title: string = 'Error') {
    this.modalSubject.next({
      isVisible: true,
      title,
      message,
      type: 'error'
    });
  }

  showInfo(message: string, title: string = 'Information') {
    this.modalSubject.next({
      isVisible: true,
      title,
      message,
      type: 'info'
    });
  }

  showWarning(message: string, title: string = 'Warning') {
    this.modalSubject.next({
      isVisible: true,
      title,
      message,
      type: 'warning'
    });
  }

  close() {
    this.modalSubject.next({
      isVisible: false,
      title: '',
      message: '',
      type: 'info'
    });
  }
}
