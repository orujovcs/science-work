import { createAsyncThunk } from "@reduxjs/toolkit";
import { AxiosError } from "axios";
import { toast } from "react-toastify";
import { $api, API } from "src/config/environment";
import { loadingApi } from "src/config/http";
import { mainApi } from "../rtkquery/main";
import { LoginRequest } from "../types";

export const login = createAsyncThunk(
  "auth/login",
  async (body: LoginRequest, thunkAPI) => {
    try {
      const response = await loadingApi.post(
        `${$api}${API.AUTH_PATH}/Login`,
        body,
      );

      const { data } = response.data;
      localStorage.setItem("accessToken", data.accessToken);
      localStorage.setItem("userId", data.userId);

      return response.data.data;
    } catch (e) {
      const error = e as AxiosError;
      if (error.status === 400) {
        toast.error("İstifadəçi adı və ya Şifrə yanlışdır!");
      } else if (error.status === 403) {
        toast.error("İstifadəçinin bu tətbiqə icazəsi yoxdur!");
      } else {
        toast.error("Xəta baş verdi!");
      }
      return thunkAPI.rejectWithValue("An error occurred.");
    }
  },
);

export const logout = createAsyncThunk("auth/logout", async (_, thunkAPI) => {
  try {
    await loadingApi.post(`${API.AUTH_PATH}/Logout`);
    localStorage.clear();
    thunkAPI.dispatch({ type: "REVERT_ALL" });
    thunkAPI.dispatch(mainApi.util.resetApiState());
  } catch (e) {
    return thunkAPI.rejectWithValue("An error occurred.");
  }
});
