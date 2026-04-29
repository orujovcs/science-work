import { Controller, useFormContext } from "react-hook-form";
import { DatePickerUseFormProps } from "../types";
import DatePicker from "../datePicker";

export default function DatePickerUseForm({
  name = "",
  validation,
  inputFormat = "DD-MM-YYYY",
  ...props
}: DatePickerUseFormProps) {
  const { register } = useFormContext();

  const validateDate = (value: any) => {
    const parsedDate = new Date(value);
    if (isNaN(parsedDate.getTime()) && value !== undefined) {
      return "Tarix formatı düzgün deyil";
    } else {
      return true;
    }
  };

  const { ref, ...registerProps } = {
    ...register(name, {
      validate: validateDate,
      ...validation,
    }),
  };
  return (
    <Controller
      {...registerProps}
      render={({ field, fieldState: { error } }) => (
        <DatePicker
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
