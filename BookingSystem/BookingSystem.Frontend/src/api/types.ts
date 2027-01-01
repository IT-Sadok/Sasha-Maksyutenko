export interface AuthResponse {
  jwtToken: string;
  userId: string;
  role: string;
}

export interface Apartment {
  id: string;
  name: string;
  price: number;
  numberOfRooms: number;
  status: number;
  hostId: string;
  metadata?: string;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface Booking {
  id: string;
  apartmentId: string;
  apartmentName: string;
  userId: string;
  startDate: string;
  endDate: string;
  totalPrice: number;
}

export interface User {
  userId: string;
  role: string;
  name?: string;
  email?: string;
}
