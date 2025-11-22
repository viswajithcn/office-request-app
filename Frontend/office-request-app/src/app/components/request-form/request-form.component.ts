import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { RequestService } from '../../services/request.service';
import { RequestCategory } from '../../models/request.model';
import { ModalService } from '../../services/modal.service';

@Component({
  selector: 'app-request-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './request-form.component.html',
  styleUrls: ['./request-form.component.css']
})
export class RequestFormComponent {
  requestForm: FormGroup;
  loading = false;
  error = '';
  categories = [
    RequestCategory.Electronics,
    RequestCategory.Furniture,
    RequestCategory.Stationery,
    RequestCategory.Other
  ];

  constructor(
    private formBuilder: FormBuilder,
    private requestService: RequestService,
    private router: Router,
    private modalService: ModalService
  ) {
    this.requestForm = this.formBuilder.group({
      title: ['', [Validators.required, Validators.maxLength(200)]],
      description: [''],
      category: [''],
      quantity: [1, [Validators.required, Validators.min(1), Validators.max(1000)]]
    });
  }

  get f() { return this.requestForm.controls; }

  onSubmit(): void {
    if (this.requestForm.invalid) {
      return;
    }

    this.loading = true;
    this.error = '';

    this.requestService.createRequest(this.requestForm.value).subscribe({
      next: () => {
        this.modalService.showSuccess('Your request has been submitted successfully!');
        setTimeout(() => {
          this.router.navigate(['/user']);
        }, 1500);
      },
      error: (error) => {
        this.error = error.error?.message || 'Failed to create request';
        this.modalService.showError(this.error);
        this.loading = false;
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/user']);
  }
}
