import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { RequestService } from '../../services/request.service';
import { Request, RequestStatus } from '../../models/request.model';

@Component({
  selector: 'app-user-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './user-dashboard.component.html',
  styleUrls: ['./user-dashboard.component.css']
})
export class UserDashboardComponent implements OnInit {
  requests: Request[] = [];
  loading = true;
  error = '';
  userName = '';

  constructor(
    private authService: AuthService,
    private requestService: RequestService,
    private router: Router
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
        this.loading = false;
      },
      error: (error) => {
        this.error = 'Failed to load requests';
        this.loading = false;
      }
    });
  }

  createNewRequest(): void {
    this.router.navigate(['/user/new-request']);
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
}
