export interface Request {
  id: number;
  userId: number;
  userName: string;
  userFullName: string;
  title: string;
  description?: string;
  category?: string;
  quantity: number;
  status: string;
  requestedAt: Date;
  reviewedAt?: Date;
  reviewedBy?: number;
  reviewerName?: string;
  reviewComments?: string;
  updatedAt: Date;
}

export interface CreateRequest {
  title: string;
  description?: string;
  category?: string;
  quantity: number;
}

export interface UpdateRequest {
  title?: string;
  description?: string;
  category?: string;
  quantity?: number;
}

export interface ReviewRequest {
  status: string; // 'Approved' or 'Rejected'
  reviewComments?: string;
}

export enum RequestStatus {
  Pending = 'Pending',
  Approved = 'Approved',
  Rejected = 'Rejected'
}

export enum RequestCategory {
  Electronics = 'Electronics',
  Furniture = 'Furniture',
  Stationery = 'Stationery',
  Other = 'Other'
}
