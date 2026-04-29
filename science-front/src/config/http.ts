import axios, {
  AxiosError,
  AxiosInstance,
  AxiosRequestConfig,
  AxiosResponse,
} from "axios";
import { $api } from "src/config/environment";
import { mainApi } from "src/redux/rtkquery/main";
import { store } from "src/redux/store";
import { 
  buildSecurityHeaders, 
  configureSecurity
} from "request-security";

const configureSecurityLibrary = () => {
  const securitySecret = import.meta.env.VITE_SECURITY_SECRET || "default-secret";
  const allowedHeadersEnv = import.meta.env.VITE_ALLOWED_HEADERS;
  const allowedHeaders = allowedHeadersEnv 
    ? allowedHeadersEnv.split(',').map(h => h.trim().toLowerCase())
    : ["accept", "authorization", "user-agent"];

  configureSecurity({
    secretKey: securitySecret,
    allowedHeaders: allowedHeaders,
  });
};

configureSecurityLibrary();

const createAxiosInstance = (): AxiosInstance => {
  const instance = axios.create({
    baseURL: $api,
    headers: {
      "Content-Type": "application/json-patch+json",
    },
  });

  const requestInterceptor = async (
    config: AxiosRequestConfig,
  ): Promise<any> => {
    const accessToken = localStorage.getItem("accessToken");

    const headersForSecurity: Record<string, string | string[]> = {
      accept: config.headers?.Accept || config.headers?.accept || "application/json, text/plain, */*",
      "user-agent": typeof navigator !== "undefined" ? navigator.userAgent : "node",
    };
    
    if (accessToken) {
      headersForSecurity.authorization = `Bearer ${accessToken}`;
    }

    const pathname = getPathname(config.url);

    const securityHeaders = await buildSecurityHeaders({
      method: config.method?.toUpperCase() ?? "GET",
      url: pathname,
      headers: headersForSecurity,
      body: config.data,
      params: config.params,
    });

    config.headers = {
      ...config.headers,
      ...securityHeaders,
    };

    if (accessToken) {
      config.headers = {
        ...config.headers,
        Authorization: `Bearer ${accessToken}`,
      };
    }

    return config;
  };

  const responseInterceptor = (response: AxiosResponse): AxiosResponse =>
    response;

  const errorInterceptor = (error: AxiosError): Promise<never> => {
    if (error.response?.status === 401) {
      localStorage.clear();
      store.dispatch({ type: "REVERT_ALL" });
      store.dispatch(mainApi.util.resetApiState());
    }

    return Promise.reject(error);
  };

  instance.interceptors.request.use(requestInterceptor);
  instance.interceptors.response.use(responseInterceptor, errorInterceptor);

  return instance;
};

const loadingApi: AxiosInstance = createAxiosInstance();
const baseApi: AxiosInstance = createAxiosInstance();

export { loadingApi, baseApi };

const getPathname = (url?: string): string => {
  if (!url) return "/";
  try {
    if (url.startsWith("http")) {
      if (typeof window !== "undefined") {
        return new URL(url, window.location.origin).pathname;
      }
      const urlObj = new URL(url);
      return urlObj.pathname;
    }
    return url.startsWith("/") ? url : `/${url}`;
  } catch {
    return url.startsWith("/") ? url : `/${url}`;
  }
};