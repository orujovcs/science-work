import { Box, Button, Typography } from "@mui/material";
import Grid from "@mui/material/Grid2";
import { FormProvider, useForm } from "react-hook-form";
import InputUseForm from "src/components/inputUseForm";
import { yupResolver } from "@hookform/resolvers/yup";
import { loginFormSchema, LoginFormType } from "./schemas";
import { useAppDispatch } from "src/redux/store";
import { login } from "src/redux/actions/authAction";

const Login = () => {
  const methods = useForm<LoginFormType>({
    resolver: yupResolver(loginFormSchema),
  });
  const dispatch = useAppDispatch();
  const handleSubmit = methods.handleSubmit(async (data) => {
    const formatted = {
      ...data,
      phoneNumber: normalizePhone(data.phoneNumber),
    };
    await dispatch(login(formatted));
  });
  const normalizePhone = (phone: string) => {
    if (phone.startsWith("0")) return "+994" + phone.slice(1);
    if (!phone.startsWith("+994")) return "+994" + phone;
    return phone;
  };
  return (
    <Grid container height="100%">
      <Grid
        size={12}
        display="flex"
        justifyContent="center"
        alignItems="center"
      >
        <Box
          width="90%"
          maxWidth={490}
          sx={{
            backgroundColor: "#F8F8F8",
            padding: "20px",
            borderRadius: "15px",
          }}
        >
          <Typography variant="h2" component="h2" marginBottom={2}>
            Daxil olun
          </Typography>
          <FormProvider {...methods}>
            <form>
              <Box mb={2.5}>
                <InputUseForm name="phoneNumber" label="Nömrə" size="large" type="tel" />
              </Box>
              <InputUseForm
                name="password"
                label="Şifrə"
                size="large"
                type="password"
              />
              <Button
                variant="contained"
                size="large"
                type="submit"
                sx={{ marginTop: 5, width: "100%" }}
                onClick={handleSubmit}
              >
                Daxil Ol
              </Button>
            </form>
          </FormProvider>
        </Box>
      </Grid>
    </Grid>
  );
};

export default Login;
