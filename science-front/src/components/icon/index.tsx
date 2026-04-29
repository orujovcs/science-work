import { IconProps } from "../types";

export default function Icon({
  children,
  margin,
  padding,
  style,
  ...props
}: IconProps) {
  return (
    <i {...props} style={{ margin, padding, ...style }}>
      {children}
    </i>
  );
}
