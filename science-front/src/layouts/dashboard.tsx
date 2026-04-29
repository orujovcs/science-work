import { Outlet } from "react-router-dom";
import { Box, Container } from "@mui/material";

const DashboardLayout = () => {
  return (
    <Container sx={{ minHeight: "100%", backgroundColor: "#f8f8f8" }}>
      <Box padding="20px 36px">
        <Outlet />
      </Box>
    </Container>
  );
};

export default DashboardLayout;
