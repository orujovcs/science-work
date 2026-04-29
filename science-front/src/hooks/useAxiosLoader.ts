import { useEffect, useState } from "react";
import { loadingApi } from "src/config/http";

export const useAxiosLoader = () => {
  const [counter, setcounter] = useState(0);

  useEffect(() => {
    const inc = (mod: number) => setcounter((c) => c + mod);

    const handlerequest = (config: any) => (inc(1), config);
    const handleresponse = (response: any) => (inc(-1), response);
    const handleerror = (error: any) => (inc(-1), Promise.reject(error));

    // add request interceptors
    const reqinterceptor = loadingApi.interceptors.request.use(
      handlerequest,
      handleerror
    );
    // add response interceptors
    const resinterceptor = loadingApi.interceptors.response.use(
      handleresponse,
      handleerror
    );
    return () => {
      // remove all intercepts when done
      loadingApi.interceptors.request.eject(reqinterceptor);
      loadingApi.interceptors.response.eject(resinterceptor);
    };
  }, []);

  return counter > 0;
};
