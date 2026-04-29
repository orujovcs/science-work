import { Controller, useFormContext } from "react-hook-form";
import { TimePickerUseFormProps } from "../types";
import TimePicker from "../timePicker";

export default function TimePickerUseForm({
  name,
  validation,
  inputFormat = "HH:mm",
  ...props
}: TimePickerUseFormProps) {
  const { register } = useFormContext();

  const validateTime = (value: any) => {
    const parsedDate = new Date(value);
    if (isNaN(parsedDate.getTime()) && value !== undefined) {
      return "Saat formatı düzgün deyil";
    } else {
      return true;
    }
  };
  const { ref, ...registerProps } = {
    ...register(name, {
      validate: validateTime,
      ...validation,
    }),
  };

  return (
    <Controller
      {...registerProps}
      render={({ field, fieldState: { error } }) => (
        <TimePicker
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
