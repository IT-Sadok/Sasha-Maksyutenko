import { useState, useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import {
  Box,
  Typography,
  TextField,
  Button,
  Paper,
  Alert,
} from "@mui/material";
import { apartmentsApi } from "../../api/apartments";
import { bookingsApi } from "../../api/bookings";
import type { Apartment } from "../../api/types";

export function BookApartmentPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [apartment, setApartment] = useState<Apartment | null>(null);
  const [startDate, setStartDate] = useState("");
  const [endDate, setEndDate] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (id) {
      apartmentsApi.getById(id).then(({ data }) => setApartment(data));
    }
  }, [id]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!id) return;
    setError("");
    setLoading(true);
    try {
      await bookingsApi.create({
        apartmentId: id,
        startDate,
        endDate,
      });
      navigate("/bookings");
    } catch (err: unknown) {
      const msg =
        (err as { response?: { data?: { error?: string } } })?.response?.data
          ?.error || "Booking failed";
      setError(msg);
    } finally {
      setLoading(false);
    }
  };

  if (!apartment) return <Typography>Loading...</Typography>;

  return (
    <Box sx={{ display: "flex", justifyContent: "center", mt: 4 }}>
      <Paper sx={{ p: 4, maxWidth: 500, width: "100%" }}>
        <Typography variant="h5" sx={{ mb: 1 }}>
          Book: {apartment.name}
        </Typography>
        <Typography color="text.secondary" sx={{ mb: 3 }}>
          ${apartment.price}/night - {apartment.numberOfRooms} rooms
        </Typography>
        {error && (
          <Alert severity="error" sx={{ mb: 2 }}>
            {error}
          </Alert>
        )}
        <form onSubmit={handleSubmit}>
          <TextField
            label="Start date"
            type="date"
            fullWidth
            required
            slotProps={{ inputLabel: { shrink: true } }}
            value={startDate}
            onChange={(e) => setStartDate(e.target.value)}
            sx={{ mb: 2 }}
          />
          <TextField
            label="End date"
            type="date"
            fullWidth
            required
            slotProps={{ inputLabel: { shrink: true } }}
            value={endDate}
            onChange={(e) => setEndDate(e.target.value)}
            sx={{ mb: 3 }}
          />
          <Box sx={{ display: "flex", gap: 2 }}>
            <Button
              variant="outlined"
              onClick={() => navigate("/apartments")}
            >
              Cancel
            </Button>
            <Button
              type="submit"
              variant="contained"
              disabled={loading}
            >
              {loading ? "Booking..." : "Book"}
            </Button>
          </Box>
        </form>
      </Paper>
    </Box>
  );
}
