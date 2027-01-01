import { useState } from "react";
import { useNavigate } from "react-router-dom";
import {
  Box,
  Typography,
  TextField,
  Button,
  Paper,
  Alert,
  Divider,
} from "@mui/material";
import { authApi } from "../../api/auth";
import { useAuth } from "../../hooks/useAuth";

export function AccountPage() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const [name, setName] = useState("");
  const [email, setEmail] = useState("");
  const [message, setMessage] = useState("");
  const [error, setError] = useState("");

  const handleUpdate = async (e: React.FormEvent) => {
    e.preventDefault();
    setError("");
    setMessage("");
    const data: { name?: string; email?: string } = {};
    if (name.trim()) data.name = name.trim();
    if (email.trim()) data.email = email.trim();
    if (!data.name && !data.email) {
      setError("Fill at least one field.");
      return;
    }
    try {
      await authApi.updateAccount(data);
      setMessage("Account updated.");
      setName("");
      setEmail("");
    } catch (err: unknown) {
      setError(
        (err as { response?: { data?: { error?: string } } })?.response?.data
          ?.error || "Update failed"
      );
    }
  };

  const handleDelete = async () => {
    if (!confirm("Are you sure you want to delete your account? This cannot be undone."))
      return;
    try {
      await authApi.deleteAccount();
      await logout();
      navigate("/login");
    } catch (err: unknown) {
      setError(
        (err as { response?: { data?: { error?: string } } })?.response?.data
          ?.error || "Delete failed"
      );
    }
  };

  return (
    <Box sx={{ display: "flex", justifyContent: "center", mt: 4 }}>
      <Paper sx={{ p: 4, maxWidth: 500, width: "100%" }}>
        <Typography variant="h5" sx={{ mb: 1 }}>
          Account
        </Typography>
        <Typography color="text.secondary" sx={{ mb: 3 }}>
          Role: {user?.role}
        </Typography>

        {error && (
          <Alert severity="error" sx={{ mb: 2 }}>
            {error}
          </Alert>
        )}
        {message && (
          <Alert severity="success" sx={{ mb: 2 }}>
            {message}
          </Alert>
        )}

        <form onSubmit={handleUpdate}>
          <TextField
            label="New name"
            fullWidth
            value={name}
            onChange={(e) => setName(e.target.value)}
            sx={{ mb: 2 }}
          />
          <TextField
            label="New email"
            type="email"
            fullWidth
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            sx={{ mb: 3 }}
          />
          <Button type="submit" variant="contained" fullWidth>
            Update
          </Button>
        </form>

        <Divider sx={{ my: 4 }} />

        <Button
          variant="outlined"
          color="error"
          fullWidth
          onClick={handleDelete}
        >
          Delete Account
        </Button>
      </Paper>
    </Box>
  );
}
