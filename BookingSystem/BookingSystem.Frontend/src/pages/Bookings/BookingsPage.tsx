import { useEffect, useState } from "react";
import {
  Box,
  Typography,
  Card,
  CardContent,
  Button,
  IconButton,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  Grid,
} from "@mui/material";
import DeleteIcon from "@mui/icons-material/Delete";
import EditIcon from "@mui/icons-material/Edit";
import { bookingsApi } from "../../api/bookings";
import type { Booking } from "../../api/types";

export function BookingsPage() {
  const [bookings, setBookings] = useState<Booking[]>([]);
  const [loading, setLoading] = useState(true);
  const [editDialogOpen, setEditDialogOpen] = useState(false);
  const [editingBooking, setEditingBooking] = useState<Booking | null>(null);
  const [startDate, setStartDate] = useState("");
  const [endDate, setEndDate] = useState("");

  const fetchBookings = async () => {
    setLoading(true);
    try {
      const { data } = await bookingsApi.getMy();
      setBookings(data);
    } catch {
      /* empty */
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchBookings();
  }, []);

  const handleDelete = async (id: string) => {
    if (!confirm("Delete this booking?")) return;
    try {
      await bookingsApi.delete(id);
      setBookings((prev) => prev.filter((b) => b.id !== id));
    } catch (err: unknown) {
      alert(
        (err as { response?: { data?: { error?: string } } })?.response?.data
          ?.error || "Failed to delete"
      );
    }
  };

  const openEditDialog = (booking: Booking) => {
    setEditingBooking(booking);
    setStartDate(booking.startDate.split("T")[0]);
    setEndDate(booking.endDate.split("T")[0]);
    setEditDialogOpen(true);
  };

  const handleUpdate = async () => {
    if (!editingBooking) return;
    try {
      await bookingsApi.update(editingBooking.id, { startDate, endDate });
      setEditDialogOpen(false);
      fetchBookings();
    } catch (err: unknown) {
      alert(
        (err as { response?: { data?: { error?: string } } })?.response?.data
          ?.error || "Failed to update"
      );
    }
  };

  const formatDate = (dateStr: string) =>
    new Date(dateStr).toLocaleDateString();

  if (loading) return <Typography>Loading...</Typography>;

  return (
    <Box>
      <Typography variant="h4" sx={{ mb: 3 }}>
        My Bookings
      </Typography>

      <Grid container spacing={2}>
        {bookings.map((booking) => (
          <Grid size={{ xs: 12, sm: 6, md: 4 }} key={booking.id}>
            <Card>
              <CardContent>
                <Typography variant="h6">{booking.apartmentName}</Typography>
                <Typography color="text.secondary">
                  {formatDate(booking.startDate)} -{" "}
                  {formatDate(booking.endDate)}
                </Typography>
                <Typography sx={{ fontWeight: "bold", mt: 1 }}>
                  Total: ${booking.totalPrice}
                </Typography>
                <Box sx={{ mt: 2, display: "flex", gap: 1 }}>
                  <IconButton
                    size="small"
                    onClick={() => openEditDialog(booking)}
                  >
                    <EditIcon />
                  </IconButton>
                  <IconButton
                    size="small"
                    color="error"
                    onClick={() => handleDelete(booking.id)}
                  >
                    <DeleteIcon />
                  </IconButton>
                </Box>
              </CardContent>
            </Card>
          </Grid>
        ))}
      </Grid>

      {bookings.length === 0 && (
        <Typography color="text.secondary" sx={{ mt: 2 }}>
          No bookings yet.
        </Typography>
      )}

      <Dialog
        open={editDialogOpen}
        onClose={() => setEditDialogOpen(false)}
        maxWidth="sm"
        fullWidth
      >
        <DialogTitle>Edit Booking Dates</DialogTitle>
        <DialogContent>
          <TextField
            label="Start date"
            type="date"
            fullWidth
            slotProps={{ inputLabel: { shrink: true } }}
            value={startDate}
            onChange={(e) => setStartDate(e.target.value)}
            sx={{ mt: 1, mb: 2 }}
          />
          <TextField
            label="End date"
            type="date"
            fullWidth
            slotProps={{ inputLabel: { shrink: true } }}
            value={endDate}
            onChange={(e) => setEndDate(e.target.value)}
          />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setEditDialogOpen(false)}>Cancel</Button>
          <Button variant="contained" onClick={handleUpdate}>
            Save
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
}
