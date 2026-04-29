import { MessageProps } from "../types";
import "./style.scss";

export default function Message({
  text,
  status,
  style,
  className,
}: MessageProps) {
  return text ? (
    <p className={`message ${status} ${className}`} style={style}>
      {text}
    </p>
  ) : null;
}
