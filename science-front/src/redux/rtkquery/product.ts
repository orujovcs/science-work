import { API } from "src/config/environment";
import { mainApi } from "./main";
import {
  ProductListRequest,
  ProductListResponse,
  InsertProductRequest,
  DeleteProductRequest,
} from "../types";

const productApi = mainApi.injectEndpoints({
  endpoints: (builder) => ({
    getProducts: builder.query<ProductListResponse, ProductListRequest>({
      query: ({ page, pageSize }) =>
        `${API.PRODUCTS_PATH}/GetProducts?PageIndex=${page+1}&PageCount=${pageSize}`,
      providesTags: ["Products"],
    }),
    createProduct: builder.mutation<void, InsertProductRequest>({
      query: (data) => ({
        url: `${API.PRODUCTS_PATH}/AddProduct`,
        method: "post",
        data,
      }),
      invalidatesTags: ["Products"],
    }),
    updateProduct: builder.mutation<void, InsertProductRequest>({
      query: (data) => ({
        url: `${API.PRODUCTS_PATH}/UpdateProduct`,
        method: "put",
        data,
      }),
      invalidatesTags: ["Products"],
    }),
    deleteProduct: builder.mutation<void, DeleteProductRequest>({
      query: (data) => ({
        url: `${API.PRODUCTS_PATH}/DeleteProduct`,
        method: "delete",
        data,
      }),
      invalidatesTags: ["Products"],
    }),
  }),
});

export const {
  useGetProductsQuery,
  useCreateProductMutation,
  useUpdateProductMutation,
  useDeleteProductMutation,
} = productApi;
