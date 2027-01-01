import api from "./axios";
import type { AuthResponse } from "./types";

export const authApi = {
  register: (name: string, email: string, password: string, role: string) =>
    api.post<AuthResponse>("/auth/register", { name, email, password, role }),

  login: (email: string, password: string) =>
    api.post<AuthResponse>("/auth/login", { email, password }),

  logout: () => api.post("/auth/logout"),

  updateAccount: (data: { name?: string; email?: string }) =>
    api.put("/auth/account", data),

  deleteAccount: () => api.delete("/auth/account"),
};
