import { Box, CircularProgress, LinearProgress } from "@mui/material";
import { LoadingProps } from "../types";

export default function Loading({
  show = true,
  variant = "circular",
  height = "100vh",
}: LoadingProps) {
  if (!show) return null;

  return variant === "linear" ? (
    <LinearProgress
      sx={{ position: "fixed", inset: 0, width: "100%", zIndex: 9999 }}
    />
  ) : (
    <Box
      sx={{
        height,
        display: "flex",
        justifyContent: "center",
        alignItems: "center",
        position: "fixed",
        inset: 0,
        zIndex: 9999,
        backgroundColor: "rgba(255, 255, 255, 0.5)",
      }}
    >
      <CircularProgress />
    </Box>
  );
}
