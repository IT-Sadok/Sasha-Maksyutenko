import { useEffect, useState } from "react";
import {
  Box,
  Card,
  CardContent,
  Typography,
  Button,
  Grid,
  Chip,
  IconButton,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
} from "@mui/material";
import DeleteIcon from "@mui/icons-material/Delete";
import EditIcon from "@mui/icons-material/Edit";
import AddIcon from "@mui/icons-material/Add";
import { apartmentsApi } from "../../api/apartments";
import type { Apartment } from "../../api/types";
import { useAuth } from "../../hooks/useAuth";
import { useNavigate } from "react-router-dom";

const statusLabels: Record<number, string> = {
  0: "Available",
  1: "Unavailable",
};

export function ApartmentsPage() {
  const [apartments, setApartments] = useState<Apartment[]>([]);
  const [loading, setLoading] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingApartment, setEditingApartment] = useState<Apartment | null>(
    null
  );
  const [form, setForm] = useState({
    name: "",
    price: 0,
    numberOfRooms: 1,
    status: 0,
  });
  const { user } = useAuth();
  const navigate = useNavigate();

  const fetchApartments = async () => {
    setLoading(true);
    try {
      const { data } = await apartmentsApi.getAll(1, 50);
      setApartments(data.items);
    } catch {
      /* empty */
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchApartments();
  }, []);

  const handleDelete = async (id: string) => {
    if (!confirm("Delete this apartment?")) return;
    try {
      await apartmentsApi.delete(id);
      setApartments((prev) => prev.filter((a) => a.id !== id));
    } catch (err: unknown) {
      alert(
        (err as { response?: { data?: { error?: string } } })?.response?.data
          ?.error || "Failed to delete"
      );
    }
  };

  const openCreateDialog = () => {
    setEditingApartment(null);
    setForm({ name: "", price: 0, numberOfRooms: 1, status: 0 });
    setDialogOpen(true);
  };

  const openEditDialog = (apt: Apartment) => {
    setEditingApartment(apt);
    setForm({
      name: apt.name,
      price: apt.price,
      numberOfRooms: apt.numberOfRooms,
      status: apt.status,
    });
    setDialogOpen(true);
  };

  const handleSave = async () => {
    try {
      if (editingApartment) {
        await apartmentsApi.upsert(editingApartment.id, form);
      } else {
        await apartmentsApi.create(form);
      }
      setDialogOpen(false);
      fetchApartments();
    } catch (err: unknown) {
      alert(
        (err as { response?: { data?: { error?: string } } })?.response?.data
          ?.error || "Failed to save"
      );
    }
  };

  if (loading) return <Typography>Loading...</Typography>;

  return (
    <Box>
      <Box sx={{ display: "flex", justifyContent: "space-between", alignItems: "center", mb: 3 }}>
        <Typography variant="h4">Apartments</Typography>
        {user?.role === "Host" && (
          <Button
            variant="contained"
            startIcon={<AddIcon />}
            onClick={openCreateDialog}
          >
            Add Apartment
          </Button>
        )}
      </Box>

      <Grid container spacing={2}>
        {apartments.map((apt) => (
          <Grid size={{ xs: 12, sm: 6, md: 4 }} key={apt.id}>
            <Card>
              <CardContent>
                <Typography variant="h6">{apt.name}</Typography>
                <Typography color="text.secondary">
                  ${apt.price}/night - {apt.numberOfRooms} rooms
                </Typography>
                <Chip
                  label={statusLabels[apt.status] || "Unknown"}
                  color={apt.status === 0 ? "success" : "default"}
                  size="small"
                  sx={{ mt: 1 }}
                />
                <Box sx={{ mt: 2, display: "flex", gap: 1 }}>
                  {user?.role === "Client" && apt.status === 0 && (
                    <Button
                      size="small"
                      variant="outlined"
                      onClick={() => navigate(`/apartments/${apt.id}/book`)}
                    >
                      Book
                    </Button>
                  )}
                  {user?.role === "Host" && user.userId === apt.hostId && (
                    <>
                      <IconButton
                        size="small"
                        onClick={() => openEditDialog(apt)}
                      >
                        <EditIcon />
                      </IconButton>
                      <IconButton
                        size="small"
                        color="error"
                        onClick={() => handleDelete(apt.id)}
                      >
                        <DeleteIcon />
                      </IconButton>
                    </>
                  )}
                </Box>
              </CardContent>
            </Card>
          </Grid>
        ))}
      </Grid>

      {apartments.length === 0 && (
        <Typography color="text.secondary" sx={{ mt: 2 }}>
          No apartments found.
        </Typography>
      )}

      <Dialog
        open={dialogOpen}
        onClose={() => setDialogOpen(false)}
        maxWidth="sm"
        fullWidth
      >
        <DialogTitle>
          {editingApartment ? "Edit Apartment" : "New Apartment"}
        </DialogTitle>
        <DialogContent>
          <TextField
            label="Name"
            fullWidth
            value={form.name}
            onChange={(e) => setForm({ ...form, name: e.target.value })}
            sx={{ mt: 1, mb: 2 }}
          />
          <TextField
            label="Price per night"
            type="number"
            fullWidth
            value={form.price}
            onChange={(e) =>
              setForm({ ...form, price: Number(e.target.value) })
            }
            sx={{ mb: 2 }}
          />
          <TextField
            label="Number of rooms"
            type="number"
            fullWidth
            value={form.numberOfRooms}
            onChange={(e) =>
              setForm({ ...form, numberOfRooms: Number(e.target.value) })
            }
            sx={{ mb: 2 }}
          />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setDialogOpen(false)}>Cancel</Button>
          <Button variant="contained" onClick={handleSave}>
            Save
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
}
