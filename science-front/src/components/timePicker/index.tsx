import {
  LocalizationProvider,
  TimePicker as MUITimePicker,
  renderTimeViewClock,
} from "@mui/x-date-pickers";
import { AdapterDayjs } from "@mui/x-date-pickers/AdapterDayjs";
import dayjs from "dayjs";
import { ReactComponent as Clock } from "src/assets/icons/clockpicker.svg";
import Label from "../label";
import Message from "../message";
import { TimePickerProps } from "../types";

export default function TimePicker({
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
  minTime,
  maxTime,
  inputFormat = "HH:mm",
  ...props
}: TimePickerProps) {
  return (
    <div className="picker-container" style={{ width, margin }}>
      <LocalizationProvider dateAdapter={AdapterDayjs}>
        {label && <Label disabled={disabled}>{label}</Label>}
        <MUITimePicker
          format={inputFormat}
          minTime={minTime ? dayjs(minTime) : undefined}
          maxTime={maxTime ? dayjs(maxTime) : undefined}
          value={!value ? null : dayjs(value)}
          onChange={(date) => {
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
          ampm={false}
          viewRenderers={{
            hours: renderTimeViewClock,
            minutes: renderTimeViewClock,
          }}
          slots={{
            openPickerIcon: Clock,
          }}
          {...props}
        />
        {!!message && <Message text={message} status="error" />}
      </LocalizationProvider>
    </div>
  );
}
