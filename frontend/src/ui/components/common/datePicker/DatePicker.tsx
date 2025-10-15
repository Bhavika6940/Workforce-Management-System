// src/components/DatePicker/DatePicker.tsx
import React from 'react';
import { DatePicker as MuiDatePicker } from '@mui/x-date-pickers/DatePicker';
import { Box, Typography } from '@mui/material';
import { LocalizationProvider } from '@mui/x-date-pickers/LocalizationProvider';
import { AdapterDateFns } from '@mui/x-date-pickers/AdapterDateFns';

interface DatePickerProps {
  label?: string;
  value: Date | null;
  onChange: (date: Date | null) => void;
  disableFuture?: boolean;
  disablePast?: boolean;
  error?: boolean | undefined;
  helperText?: string | undefined;
  minDate?: Date;
  maxDate?: Date;
  disabled?: boolean | undefined;
  required?: boolean | undefined;
}

const DatePicker: React.FC<DatePickerProps> = ({
  label = 'Select Date',
  value,
  onChange,
  disableFuture = false,
  disablePast = false,
  error = false, 
  helperText = "", 
  minDate,
  maxDate,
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
        <MuiDatePicker
          value={value}
          onChange={onChange}
          disableFuture={disableFuture}
          disablePast={disablePast}
          {...(minDate ? { minDate } : {})}
          {...(maxDate ? { maxDate } : {})}
          disabled={disabled}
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
        />
      </LocalizationProvider>
    </Box>
  );
};

export default DatePicker;