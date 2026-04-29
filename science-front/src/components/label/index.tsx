import "./style.scss";
import { LabelProps } from "../types";

export default function Label({ children, className, disabled }: LabelProps) {
  return (
    <label
      className={`input-label ${!!className ? className : ""} ${
        !!disabled ? "disabled" : ""
      }`}
    >
      {children}
    </label>
  );
}
