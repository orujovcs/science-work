import { createApi } from "@reduxjs/toolkit/query/react";
import { axiosBaseQuery } from "../api";
import { API } from "src/config/environment";
import { UserInfoResponse } from "../types";

export const mainApi = createApi({
  reducerPath: "mainApi",
  baseQuery: axiosBaseQuery(),
  keepUnusedDataFor: 120,
  tagTypes: ["Products"],
  endpoints: (builder) => ({
    getUserInfo: builder.query<UserInfoResponse, void>({
      query: () => `${API.USER_PATH}/GetUserInfo`,
    }),
  }),
});

export const { useGetUserInfoQuery } = mainApi;
