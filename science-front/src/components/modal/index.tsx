import {
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  IconButton,
} from "@mui/material";
import { ReactComponent as Close } from "src/assets/icons/close.svg";
import { ModalProps } from "../types";

export default function Modal({
  children,
  title,
  mainButton,
  secondaryButton,
  onClickMainButton,
  onClickSecondaryButton,
  width = 450,
  onClose,
  ...props
}: ModalProps) {
  return (
    <Dialog scroll="paper" PaperProps={{ sx: { maxWidth: width } }} {...props}>
      <DialogTitle>
        {title}
        <IconButton size="small" onClick={() => onClose()}>
          <Close />
        </IconButton>
      </DialogTitle>
      <DialogContent>{children}</DialogContent>
      <DialogActions>
        {secondaryButton && (
          <Button
            variant="outlined"
            size="small"
            onClick={onClickSecondaryButton}
          >
            {secondaryButton}
          </Button>
        )}
        {mainButton && (
          <Button variant="contained" size="small" onClick={onClickMainButton}>
            {mainButton}
          </Button>
        )}
      </DialogActions>
    </Dialog>
  );
}
