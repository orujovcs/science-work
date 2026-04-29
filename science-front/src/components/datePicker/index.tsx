import { LocalizationProvider, DesktopDatePicker } from "@mui/x-date-pickers";
import { AdapterDayjs } from "@mui/x-date-pickers/AdapterDayjs";
import dayjs from "dayjs";
import { ReactComponent as DatePickerIcon } from "src/assets/icons/datepicker.svg";
import Label from "../label";
import Message from "../message";
import { DatePickerProps } from "../types";

export default function DatePicker({
  name,
  label,
  value,
  onChange,
  error,
  message,
  disabled,
  className,
  width,
  margin,
  minDate,
  maxDate,
  inputFormat = "DD-MM-YYYY",
  readOnly = false,
  placeholder,
  ...props
}: DatePickerProps) {
  return (
    <div className="picker-container" style={{ width, margin }}>
      <LocalizationProvider dateAdapter={AdapterDayjs}>
        {label && <Label disabled={disabled}>{label}</Label>}
        <DesktopDatePicker
          format={inputFormat}
          minDate={minDate ? dayjs(minDate) : null}
          maxDate={maxDate ? dayjs(maxDate) : null}
          value={!value || value?.includes("0001") ? null : dayjs(value)}
          onChange={(date: any) => {
            if (date !== null) {
              onChange(dayjs(date).format("YYYY-MM-DDTHH:mm:ss"));
            } else {
              onChange(null);
            }
          }}
          disabled={disabled}
          slotProps={{
            textField: {
              name,
              error,
              placeholder: "",
            },
          }}
          slots={{
            openPickerIcon: () => <DatePickerIcon />,
          }}
          readOnly={readOnly}
          {...props}
        />
        {!!message && <Message text={message} status="error" />}
      </LocalizationProvider>
    </div>
  );
}
