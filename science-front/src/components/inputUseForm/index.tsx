import { Controller, useFormContext } from "react-hook-form";
import Input from "../input";
import { InputUseFormProps } from "../types";

export default function InputUseForm({
  name,
  validation,
  ...props
}: InputUseFormProps) {
  const { register } = useFormContext();

  const { ref, ...registerProps } = {
    ...register(name, validation),
  };

  return (
    <Controller
      {...registerProps}
      render={({ field, fieldState: { error } }) => (
        <Input
          {...props}
          name={field.name}
          value={field.value || ""}
          onChange={field.onChange}
          error={!!error?.message}
          message={error?.message}
        />
      )}
    />
  );
}
