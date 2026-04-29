import { forwardRef, Ref } from "react";
import "./style.scss";
import Label from "../label";
import Message from "../message";
import Icon from "../icon";
import { InputProps } from "../types";

const Input = forwardRef<HTMLInputElement, InputProps>(
  (
    {
      name,
      label,
      error,
      message,
      icon,
      onClickIcon,
      iconRight,
      size = "small",
      ...props
    },
    ref: Ref<HTMLInputElement>
  ) => {
    return (
      <div className="input-container">
        {!!label && <Label disabled={props.disabled}>{label}</Label>}

        <div
          className={`input ${error ? "error" : ""} ${
            iconRight ? "icon-right" : ""
          } ${size}`}
        >
          {icon && (
            <Icon
              className="input-icon"
              onClick={() => {
                onClickIcon && onClickIcon();
              }}
            >
              {icon}
            </Icon>
          )}
          <input {...props} ref={ref} name={name} />
        </div>

        {/* message */}
        {!!message && <Message text={message} status="error" />}
      </div>
    );
  }
);

export default Input;
