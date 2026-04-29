import { Controller, useFormContext } from "react-hook-form";
import TextArea from "../textArea";
import { TextAreaUseFormProps } from "../types";

export default function TextAreaUseForm({
  name,
  validation,
  ...props
}: TextAreaUseFormProps) {
  const { register } = useFormContext();

  const { ref, ...registerProps } = {
    ...register(name, validation),
  };

  return (
    <Controller
      {...registerProps}
      render={({ field, fieldState: { error } }) => (
        <TextArea
          {...props}
          name={field.name}
          value={field.value}
          onChange={field.onChange}
          error={!!error?.message}
          message={error?.message}
        />
      )}
    />
  );
}
