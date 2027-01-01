import api from "./axios";
import type { Apartment, PagedResult } from "./types";

export const apartmentsApi = {
  getAll: (page = 1, pageSize = 10) =>
    api.get<PagedResult<Apartment>>("/apartments", {
      params: { page, pageSize },
    }),

  getById: (id: string) => api.get<Apartment>(`/apartments/${id}`),

  create: (data: {
    name: string;
    price: number;
    numberOfRooms: number;
    status: number;
  }) => api.post<Apartment>("/apartments", data),

  upsert: (
    id: string,
    data: {
      name: string;
      price: number;
      numberOfRooms: number;
      status: number;
      metadata?: string;
    }
  ) => api.put<Apartment>(`/apartments/${id}`, data),

  delete: (id: string) => api.delete(`/apartments/${id}`),
};
