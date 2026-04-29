import { InferType, string, object } from "yup";

export const loginFormSchema = object().shape({
  phoneNumber: string()
    .required("Nömrə məcburidir")
    .matches(
      /^(?:\+994|0)?(50|51|55|70|77|99)[0-9]{7}$/,
      "Düzgün Azərbaycan nömrəsi daxil edin"
    ),
  password: string()
    .required("Şifrə məcburidir")
    .min(8, "Minimum 8 simvol olmalıdır"),
});

export type LoginFormType = InferType<typeof loginFormSchema>;