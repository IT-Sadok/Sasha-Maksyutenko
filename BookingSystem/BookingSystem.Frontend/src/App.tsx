import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import { CssBaseline } from "@mui/material";
import { AuthProvider } from "./hooks/useAuth";
import { ProtectedRoute } from "./components/ProtectedRoute";
import { Layout } from "./components/Layout";
import { LoginPage } from "./pages/Auth/LoginPage";
import { RegisterPage } from "./pages/Auth/RegisterPage";
import { ApartmentsPage } from "./pages/Apartments/ApartmentsPage";
import { BookApartmentPage } from "./pages/Apartments/BookApartmentPage";
import { BookingsPage } from "./pages/Bookings/BookingsPage";
import { AccountPage } from "./pages/Account/AccountPage";

function App() {
  return (
    <BrowserRouter>
      <CssBaseline />
      <AuthProvider>
        <Routes>
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />
          <Route
            element={
              <ProtectedRoute>
                <Layout />
              </ProtectedRoute>
            }
          >
            <Route path="/" element={<Navigate to="/apartments" replace />} />
            <Route path="/apartments" element={<ApartmentsPage />} />
            <Route
              path="/apartments/:id/book"
              element={<BookApartmentPage />}
            />
            <Route path="/bookings" element={<BookingsPage />} />
            <Route path="/account" element={<AccountPage />} />
          </Route>
        </Routes>
      </AuthProvider>
    </BrowserRouter>
  );
}

export default App;
