import React from "react";
import Link from "@mui/material/Link";

export interface ButtonLinkProps {
  label: string;
  onClick: () => void;
  variant?: "body1" | "body2" | "inherit";
  underline?: "none" | "hover" | "always";
  sx?: object;
}

const ButtonLink: React.FC<ButtonLinkProps> = ({
  label,
  onClick,
  variant = "body2",
  underline = "hover",
  sx = {},
}) => {
  return (
    <Link
      component="button"
      variant={variant}
      underline={underline}
      onClick={onClick}
      sx={sx}
    >
      {label}
    </Link>
  );
};

export default ButtonLink;
