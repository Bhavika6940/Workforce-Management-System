import React from "react";
import { DateTimePicker as MuiDateTimePicker} from "@mui/x-date-pickers/DateTimePicker";
import { Box, Typography } from "@mui/material";
import { LocalizationProvider } from "@mui/x-date-pickers/LocalizationProvider";
import { AdapterDateFns } from "@mui/x-date-pickers/AdapterDateFns";

interface DateTimePickerProps {
  label: string;
  value: Date | null;
  ampm?: boolean;
  onChange: (date: Date | null) => void;
  error?: boolean | undefined;
  helperText?: string | undefined;
  minDateTime?: Date | undefined;
  maxDateTime?: Date | undefined;
  disabled?: boolean | undefined;
  required?: boolean | undefined;
}

const DateTimePicker: React.FC<DateTimePickerProps> = ({
  label,
  value = null,
  ampm = false,
  onChange,
  error = false, 
  helperText = "", 
  minDateTime = new Date(),
  maxDateTime,
  disabled = false,
  required = false
}) => {
  return (
    <Box>
      {label && (
          <Typography variant="body1" gutterBottom>
            {label} {required && <span style={{ color: "red" }}>*</span>}
          </Typography>
      )}
      <LocalizationProvider dateAdapter={AdapterDateFns}>
        <MuiDateTimePicker
          value={value}
          onChange={onChange}
          minDateTime={minDateTime}
          disabled={disabled}
          ampm={ampm} 
          slotProps={{
            textField: {
              error: Boolean(error),
              helperText: helperText,
              fullWidth: true,
              sx: { 
                  '& .MuiPickersInputBase-sectionsContainer': {
                    padding: '8px 16px',
                },
              }
            },
          }}
          {...(maxDateTime ? { maxDateTime } : {})}    
        />
      </LocalizationProvider>
    </Box>
  );
};

export default DateTimePicker;
