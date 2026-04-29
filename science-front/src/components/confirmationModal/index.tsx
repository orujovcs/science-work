import {
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogContentText,
  DialogTitle,
  IconButton,
} from "@mui/material";
import { ReactComponent as Close } from "src/assets/icons/close.svg";
import variables from "src/styles/variables.module.scss";
import { ConfirmationModalProps } from "../types";

export default function ConfirmationModal({
  title,
  content,
  onConfirm,
  onClose,
  ...props
}: ConfirmationModalProps) {
  return (
    <Dialog onClose={onClose} PaperProps={{ sx: { maxWidth: 456 } }} {...props}>
      <DialogTitle
        sx={{
          fontSize: "22px",
          lineHeight: "34px",
          height: "80px",
          color: variables.primary,
        }}
      >
        {title}
        <IconButton size="small" onClick={onClose}>
          <Close />
        </IconButton>
      </DialogTitle>
      <DialogContent>
        <DialogContentText>{content}</DialogContentText>
      </DialogContent>
      <DialogActions
        sx={{
          backgroundColor: "transparent",
          justifyContent: "center",
          padding: "8px 24px 24px",
        }}
      >
        <Button variant="outlined" color="error" onClick={onClose}>
          Ləğv Et
        </Button>
        <Button
          variant="contained"
          onClick={() => {
            onConfirm();
            onClose();
          }}
        >
          Təsdiqlə
        </Button>
      </DialogActions>
    </Dialog>
  );
}
