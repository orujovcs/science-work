import { Button, Stack } from "@mui/material";
import { ButtonGroupProps } from "../types";

export default function ButtonGroup({
  buttons,
  active,
  handleChange,
}: ButtonGroupProps) {
  return (
    <Stack direction="row" spacing={1.5}>
      {buttons.map((button) => (
        <Button
          key={button.id}
          variant="outlined"
          color={active === button.id ? "primary" : "secondary"}
          onClick={() => handleChange(button.id)}
          size="small"
        >
          {button.title}
        </Button>
      ))}
    </Stack>
  );
}
