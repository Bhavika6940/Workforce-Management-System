import React from "react";
import MuiCard from "@mui/material/Card";
import CardContent from "@mui/material/CardContent";
import CardMedia from "@mui/material/CardMedia";
import Typography from "@mui/material/Typography";
import { CardActions } from "@mui/material";

export interface CardProps {
  title: string;
  description: string;
  image?: string;
  actions?: React.ReactNode;
}

const Card: React.FC<CardProps> = ({ title, description, image, actions }) => (
  <MuiCard sx={{ maxWidth: 345 }}>
    {image && (
      <CardMedia
        component="img"
        height="140"
        image={image}
        alt={title}
      />
    )}
    <CardContent>
      <Typography gutterBottom variant="h6" component="div">
        {title}
      </Typography>
      <Typography variant="body2" color="text.secondary">
        {description}
      </Typography>
    </CardContent>
    {actions && <CardActions>{actions}</CardActions>}
  </MuiCard>
);

export default Card;
