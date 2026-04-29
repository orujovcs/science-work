import { createSlice } from "@reduxjs/toolkit";
import { login } from "../actions/authAction";

interface AuthState {
  isAuth: boolean | null;
}

const initialState: AuthState = {
  isAuth: !!localStorage.getItem("accessToken"),
};

const authSlice = createSlice({
  name: "auth",
  initialState,
  reducers: {},
  extraReducers: (builder) => {
    builder.addCase("REVERT_ALL", () => ({ ...initialState, isAuth: false }));
    // Login
    builder.addCase(login.fulfilled, (state) => {
      state.isAuth = true;
    });
    builder.addCase(login.rejected, (state) => {
      state.isAuth = false;
    });
  },
});

export const {} = authSlice.actions;

export default authSlice.reducer;
