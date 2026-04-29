import { combineReducers } from "@reduxjs/toolkit";
import authReducer from "./reducers/authReducer";
import { mainApi } from "./rtkquery/main";

export const rootReducer = combineReducers({
  auth: authReducer,
  [mainApi.reducerPath]: mainApi.reducer,
});
