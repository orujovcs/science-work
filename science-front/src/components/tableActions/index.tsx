import { IconButton, Stack } from "@mui/material";
import { ReactComponent as Edit } from "src/assets/icons/edit.svg";
import { ReactComponent as Delete } from "src/assets/icons/delete.svg";
import { TableActionsProps } from "../types";

export default function TableActions({
  isEdit,
  isDelete,
  onEdit,
  onDelete,
}: TableActionsProps) {
  return (
    <Stack direction="row" mr={-1}>
      
      {!!isEdit && (
        <IconButton onClick={onEdit} color="info">
          <Edit />
        </IconButton>
      )}
      {!!isDelete && (
        <IconButton onClick={onDelete} color="error">
          <Delete />
        </IconButton>
      )}
    </Stack>
  );
}
