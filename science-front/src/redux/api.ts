import { BaseQueryFn } from "@reduxjs/toolkit/query/react";
import type { AxiosError, AxiosRequestConfig } from "axios";
import { loadingApi as $api } from "src/config/http";

type HttpMethod = "get" | "post" | "put" | "delete";
export interface AxiosType {
  url?: string;
  method?: HttpMethod;
  data?: AxiosRequestConfig["data"];
  params?: AxiosRequestConfig["params"];
}

export const axiosBaseQuery =
  (): BaseQueryFn<AxiosType | string, unknown, unknown, unknown> =>
  async (args) => {
    try {
      const config: AxiosType =
        typeof args === "string" ? { url: args, method: "get" } : args;
      const result = await $api(config);
      return result.data;
    } catch (axiosError) {
      const err = axiosError as AxiosError;
      return {
        error: {
          status: err.response?.status,
          data: err.response?.data || err.message,
        },
      };
    }
  };
