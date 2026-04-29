import { Loading } from "./components";
import { useAxiosLoader } from "./hooks/useAxiosLoader";
import MainRoutes from "./routes";
import { ToastContainer } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';

const App = () => {
  return (
    <>
      <ApiLoader />
      <ToastContainer />
      <MainRoutes />
    </>
  );
};

export default App;

const ApiLoader = () => {
  const loading = useAxiosLoader();
  return <Loading show={loading} />;
};
