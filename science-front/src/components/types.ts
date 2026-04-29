import { DialogProps } from "@mui/material";
import React, { HTMLAttributes } from "react";
import { RegisterOptions } from "react-hook-form";

export type AutocompleteProps = {
  label?: string;
  name?: string;
  keys?: string[];
  options?: any[];
  value?: any;
  onChange?: (val: any) => void;
  message?: any;
  disabled?: boolean;
  multiple?: boolean;
  defaultValue?: any;
  placeholder?: string;
  error?: boolean;
  readOnly?: boolean;
};

export interface AutocompleteUseFormProps extends AutocompleteProps {
  validation?: RegisterOptions;
}

export type ButtonGroupProps = {
  buttons: { id: number; title: string }[];
  active: number;
  handleChange: (id: number) => void;
};

export type DatePickerProps = {
  name?: string;
  label?: string;
  error?: boolean;
  message?: string;
  value?: any;
  onChange?: any;
  disabled?: boolean;
  className?: string;
  width?: string;
  margin?: string;
  minDate?: string;
  maxDate?: string;
  inputFormat?: string;
  readOnly?: boolean;
  placeholder?: string;
};

export interface DatePickerUseFormProps extends DatePickerProps {
  validation?: RegisterOptions;
}

export interface IconProps extends HTMLAttributes<HTMLElement> {
  margin?: string;
  padding?: string;
}

export interface InputProps
  extends Omit<React.InputHTMLAttributes<HTMLInputElement>, "size"> {
  name: string;
  label?: string;
  error?: boolean;
  message?: string;
  value?: string | number;
  icon?: React.ReactNode;
  onClickIcon?: () => void;
  iconRight?: boolean;
  size?: "small" | "large" | "";
}

export interface InputUseFormProps extends InputProps {
  validation?: RegisterOptions;
}

export type LabelProps = {
  children: React.ReactNode;
  className?: string;
  disabled?: boolean;
};

export type LoadingProps = {
  show?: boolean;
  variant?: "linear" | "circular";
  height?: string;
};

export type MessageProps = {
  text: string | undefined;
  status?: "error" | "warning" | "success" | "";
  style?: React.CSSProperties;
  className?: string;
};

export interface ModalProps extends DialogProps {
  title: string;
  mainButton?: string;
  secondaryButton?: string;
  onClickMainButton?: () => void;
  onClickSecondaryButton?: () => void;
  onClose: () => void;
  width?: number;
}

export interface ConfirmationModalProps extends DialogProps {
  title: string;
  content: string;
  onConfirm: () => void;
  onClose: () => void;
}

export interface TextAreaProps
  extends React.TextareaHTMLAttributes<HTMLTextAreaElement> {
  name: string;
  label?: string;
  error?: boolean;
  message?: string;
  value?: string;
  onChange?: (e: React.ChangeEvent<HTMLTextAreaElement>) => void;
}

export interface TextAreaUseFormProps extends TextAreaProps {
  validation?: RegisterOptions;
}

export interface TimePickerProps {
  name: string;
  label?: string;
  error?: boolean;
  message?: string;
  value?: any;
  onChange?: any;
  disabled?: boolean;
  className?: string;
  width?: string;
  margin?: string;
  minTime?: string;
  maxTime?: string;
  inputFormat?: string;
  readOnly?: boolean;
}

export interface TimePickerUseFormProps extends TimePickerProps {
  validation?: RegisterOptions;
}

export type TableActionsProps = {
  isEdit?: boolean;
  isDelete?: boolean;
  onEdit?: () => void;
  onDelete?: () => void;
};
