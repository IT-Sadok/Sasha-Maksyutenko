import { AppBar, Toolbar, Typography, Button, Box } from "@mui/material";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../hooks/useAuth";

export function Navbar() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = async () => {
    await logout();
    navigate("/login");
  };

  return (
    <AppBar position="static">
      <Toolbar>
        <Typography
          variant="h6"
          sx={{ cursor: "pointer" }}
          onClick={() => navigate("/")}
        >
          BookingSystem
        </Typography>
        <Box sx={{ flexGrow: 1 }} />
        {user && (
          <>
            {user.role === "Host" && (
              <Button color="inherit" onClick={() => navigate("/apartments")}>
                My Apartments
              </Button>
            )}
            {user.role === "Client" && (
              <>
                <Button
                  color="inherit"
                  onClick={() => navigate("/apartments")}
                >
                  Apartments
                </Button>
                <Button color="inherit" onClick={() => navigate("/bookings")}>
                  My Bookings
                </Button>
              </>
            )}
            <Button color="inherit" onClick={() => navigate("/account")}>
              Account
            </Button>
            <Button color="inherit" onClick={handleLogout}>
              Logout
            </Button>
          </>
        )}
      </Toolbar>
    </AppBar>
  );
}
