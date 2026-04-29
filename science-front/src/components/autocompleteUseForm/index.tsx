import { Controller, useFormContext } from "react-hook-form";
import Autocomplete from "../autocomplete";
import { AutocompleteUseFormProps } from "../types";

export default function AutocompleteUseForm({
  name = "",
  validation,
  ...props
}: AutocompleteUseFormProps) {
  const { register } = useFormContext();

  const { ref, ...registerProps } = {
    ...register(name, validation),
  };

  return (
    <Controller
      {...registerProps}
      render={({ field, fieldState: { error } }) => (
        <Autocomplete
          {...props}
          name={field.name}
          value={field.value}
          onChange={(val) => {
            field.onChange(val);
            props.onChange?.(val);
          }}
          error={!!error?.message}
          message={error?.message}
        />
      )}
    />
  );
}
