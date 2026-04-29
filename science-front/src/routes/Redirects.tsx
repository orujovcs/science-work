import { useEffect } from "react";
import { Outlet, useLocation, useNavigate } from "react-router-dom";
import { useAppSelector } from "src/redux/store";

export const ProtectedRoute = () => {
  const { isAuth } = useAppSelector((state) => state.auth);
  const navigate = useNavigate();
  const location = useLocation();

  useEffect(() => {
    if (isAuth === false) {
      navigate("/login", { state: location.pathname });
    }
  }, [isAuth]);

  return isAuth === true ? <Outlet /> : null;
};

export const PublicRoute = () => {
  const { isAuth } = useAppSelector((state) => state.auth);
  const navigate = useNavigate();
  const location = useLocation();

  useEffect(() => {
    if (isAuth === true) {
      if (location.state) {
        navigate(location.state);
        return;
      }
      navigate("/product");
    }
  }, [isAuth]);

  return isAuth === false ? <Outlet /> : null;
};
