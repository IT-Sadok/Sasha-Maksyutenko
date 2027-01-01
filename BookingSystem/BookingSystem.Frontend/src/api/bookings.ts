import api from "./axios";
import type { Booking } from "./types";

export const bookingsApi = {
  getMy: () => api.get<Booking[]>("/bookings"),

  getById: (id: string) => api.get<Booking>(`/bookings/${id}`),

  create: (data: {
    apartmentId: string;
    startDate: string;
    endDate: string;
  }) => api.post<Booking>("/bookings", data),

  update: (id: string, data: { startDate: string; endDate: string }) =>
    api.put(`/bookings/${id}`, data),

  delete: (id: string) => api.delete(`/bookings/${id}`),
};
