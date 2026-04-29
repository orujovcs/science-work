import { Suspense } from "react";
import { BrowserRouter, Navigate, Route, Routes } from "react-router-dom";
import Loading from "../components/loading";
import { ProtectedRoute, PublicRoute } from "./Redirects";
import Login from "src/pages/login";
import DashboardLayout from "src/layouts/dashboard";
import Product from "src/pages/product";

const MainRoutes = () => {
  return (
    <BrowserRouter>
      <Suspense fallback={<Loading />}>
        <Routes>
          {/* Public Routes */}
          <Route element={<PublicRoute />}>
            <Route index element={<Navigate to="/login" />} />
            <Route path="login" element={<Login />} />
            <Route path="*" element={<Navigate to="/login" />} />
          </Route>

          {/* Protected Routes */}
          <Route element={<ProtectedRoute />}>
            <Route index element={<Navigate to="/product" />} />
            <Route path="product" element={<DashboardLayout />}>
              <Route index element={<Product />} />
            </Route>
          </Route>
        </Routes>
      </Suspense>
    </BrowserRouter>
  );
};

export default MainRoutes;
