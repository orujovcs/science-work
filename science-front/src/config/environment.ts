enum GATEWAY {
  AUTH = `/api/User`,
  API = `/api`,
}

export const API = {
  AUTH_PATH: `${GATEWAY.AUTH}`,
  USER_PATH: `${GATEWAY.AUTH}/User`,
  PRODUCTS_PATH: `${GATEWAY.API}/Products`,
} as const;

export const $api = import.meta.env.VITE_MAIN_API_URL;
