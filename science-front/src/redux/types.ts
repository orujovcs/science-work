export type LoginResponse = {
  accessToken: string;
  userId: string;
};

export type UserInfoResponse = {
  firstName: string;
  lastName: string;
};

export type LoginRequest = {
  phoneNumber: string;
  password: string;
};

// Product
export type Parameter = {
  id: number;
  name: string;
};
export type ParameterWithType = {
  id: number;
  name: string;
  typeId: number;
  type: Parameter;
};


export type ProductListRequest = {
  page: number;
  pageSize: number;
};

export type ProductType = {
  id: number;
  name: string;
  description: string;
  price: number;
};

export type ProductListResponse = {
  id: number;
  totalPages: number;
  totalCount: number;
  items: ProductType[];
};

export type InsertProductRequest = {
  id?: number;
  name: string;
  description: string;
  price: number;
};

export type DeleteProductRequest = {
  id: number;
};
