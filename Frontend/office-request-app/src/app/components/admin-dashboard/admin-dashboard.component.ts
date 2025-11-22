import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { RequestService } from '../../services/request.service';
import { Request, RequestStatus } from '../../models/request.model';
import { ModalService } from '../../services/modal.service';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-dashboard.component.html',
  styleUrls: ['./admin-dashboard.component.css']
})
export class AdminDashboardComponent implements OnInit {
  requests: Request[] = [];
  filteredRequests: Request[] = [];
  loading = true;
  error = '';
  userName = '';
  selectedFilter = 'all';

  constructor(
    private authService: AuthService,
    private requestService: RequestService,
    private router: Router,
    private modalService: ModalService
  ) {}

  ngOnInit(): void {
    this.userName = this.authService.currentUserValue?.fullName || '';
    this.loadRequests();
  }

  loadRequests(): void {
    this.loading = true;
    this.requestService.getRequests().subscribe({
      next: (requests) => {
        this.requests = requests;
        this.applyFilter();
        this.loading = false;
      },
      error: (error) => {
        this.error = 'Failed to load requests';
        this.loading = false;
      }
    });
  }

  applyFilter(): void {
    if (this.selectedFilter === 'all') {
      this.filteredRequests = this.requests;
    } else {
      this.filteredRequests = this.requests.filter(r => r.status === this.selectedFilter);
    }
  }

  filterRequests(status: string): void {
    this.selectedFilter = status;
    this.applyFilter();
  }

  approveRequest(request: Request): void {
    this.requestService.reviewRequest(request.id, {
      status: RequestStatus.Approved,
      reviewComments: 'Request approved by admin'
    }).subscribe({
      next: () => {
        this.modalService.showSuccess(`Request "${request.title}" has been approved successfully.`);
        this.loadRequests();
      },
      error: (error) => {
        this.modalService.showError('Failed to approve request. Please try again.');
      }
    });
  }

  rejectRequest(request: Request): void {
    // For now, using default message - can be enhanced with a custom input modal later
    const comments = 'Request rejected by admin';
    this.requestService.reviewRequest(request.id, {
      status: RequestStatus.Rejected,
      reviewComments: comments
    }).subscribe({
      next: () => {
        this.modalService.showSuccess(`Request "${request.title}" has been rejected.`);
        this.loadRequests();
      },
      error: (error) => {
        this.modalService.showError('Failed to reject request. Please try again.');
      }
    });
  }

  getStatusClass(status: string): string {
    switch (status) {
      case RequestStatus.Pending:
        return 'status-pending';
      case RequestStatus.Approved:
        return 'status-approved';
      case RequestStatus.Rejected:
        return 'status-rejected';
      default:
        return '';
    }
  }

  logout(): void {
    this.authService.logout();
  }

  get pendingCount(): number {
    return this.requests.filter(r => r.status === RequestStatus.Pending).length;
  }

  get approvedCount(): number {
    return this.requests.filter(r => r.status === RequestStatus.Approved).length;
  }

  get rejectedCount(): number {
    return this.requests.filter(r => r.status === RequestStatus.Rejected).length;
  }
}
