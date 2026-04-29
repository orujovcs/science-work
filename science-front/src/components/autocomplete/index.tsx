import {
  Checkbox,
  Chip,
  Autocomplete as MuiAutocomplete,
  TextField,
} from "@mui/material";
import Label from "../label";
import Message from "../message";
import { ReactComponent as DownIcon } from "src/assets/icons/chevron-down.svg";
import { AutocompleteProps } from "../types";
import { useMemo } from "react";

export default function Autocomplete({
  label,
  name = "",
  keys = ["id", "name"],
  options = [],
  message,
  disabled,
  multiple = false,
  readOnly,
  value = multiple ? [] : null,
  defaultValue = multiple ? [] : null,
  onChange,
  placeholder = "",
  error = false,
  ...props
}: AutocompleteProps) {
  const extractValue = (item: any) =>
    keys[2] ? item?.[keys[2]] : item?.[keys[0]];

  const findMatch = (opt: any) => {
    const v = extractValue(opt);
    return multiple ? value?.includes(v) : value === v;
  };

  const selectedOption = useMemo(() => {
    if (multiple) {
      return options.filter(findMatch);
    } else {
      return options.find(findMatch) || null;
    }
  }, [value, options, keys]);

  const handleChange = (_: any, val: any) => {
    if (multiple) {
      const mapped = (val ?? []).map(extractValue);
      onChange?.(mapped);
    } else {
      onChange?.(val ? extractValue(val) : null);
    }
  };

  return (
    <div className={`autocomplete`}>
      {!!label && <Label disabled={disabled}>{label}</Label>}
      <MuiAutocomplete
        {...props}
        disabled={disabled}
        readOnly={readOnly}
        multiple={multiple}
        value={selectedOption}
        defaultValue={defaultValue}
        disableCloseOnSelect={multiple}
        noOptionsText="Nəticə tapılmadı"
        onChange={handleChange}
        options={options}
        size="small"
        getOptionLabel={(option) => option?.[keys[1]] ?? ""}
        renderInput={(params: any) => (
          <TextField {...params} placeholder={placeholder} error={error} />
        )}
        renderOption={(props, option) => (
          <li {...props} key={extractValue(option)}>
            {multiple && (
              <Checkbox
                size="small"
                checked={findMatch(option)}
                sx={{ mr: 1 }}
              />
            )}
            {option[keys[1]]}
          </li>
        )}
        renderTags={(value, getTagProps) => {
          const numTags = value.length;
          const limitTags = 1;

          return (
            <>
              {value.slice(0, limitTags).map((option, index) => (
                <Chip
                  {...getTagProps({ index })}
                  key={index}
                  label={option.name}
                />
              ))}

              {numTags > limitTags && ` +${numTags - limitTags}`}
            </>
          );
        }}
        popupIcon={<DownIcon />}
      />
      {error && <Message text={message} status="error" />}
    </div>
  );
}
