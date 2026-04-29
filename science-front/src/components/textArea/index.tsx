import React from "react";
import "./style.scss";
import Label from "../label";
import Message from "../message";
import { TextAreaProps } from "../types";

export default function TextArea({
  name,
  label,
  error,
  message,
  value = "",
  ...props
}: TextAreaProps) {
  const textArea = React.useRef<HTMLTextAreaElement>(null);

  React.useEffect(() => {
    if (textArea.current) {
      textArea.current.style.height = "0px";
      const scrollHeight = textArea.current.scrollHeight;
      textArea.current.style.height = scrollHeight + "px";
    }
  }, [textArea.current, value]);

  return (
    <div className="textarea-container">
      {/* label */}
      {!!label && <Label disabled={props.disabled}>{label}</Label>}

      {/* input */}
      <div className={`textarea ${error ? "error" : ""}`}>
        <textarea ref={textArea} name={name} value={value} {...props} />
      </div>

      {/* message */}
      {!!message && <Message text={message} status="error" />}
    </div>
  );
}
