import * as React from 'react';
import { styled } from '@mui/material/styles';
import Button from '@mui/material/Button';
import CloudUploadIcon from '@mui/icons-material/CloudUpload';
import { FormControl, FormHelperText } from '@mui/material';

const VisuallyHiddenInput = styled('input')({
  clip: 'rect(0 0 0 0)',
  clipPath: 'inset(50%)',
  height: 1,
  overflow: 'hidden',
  position: 'absolute',
  bottom: 0,
  left: 0,
  whiteSpace: 'nowrap',
  width: 1,
});

export interface InputFileUploadProps {
  label?: string | undefined;
  multiple?: boolean | undefined;
  accept?: string | undefined;
  onFileSelect?: ((files: FileList | null) => void) | undefined;
  disabled?: boolean | undefined;
  variant?: 'text' | 'outlined' | 'contained' | undefined;
  error?: boolean | undefined;
  helperText?: string | undefined;
}

const InputFileUpload: React.FC<InputFileUploadProps> = ({
  label = 'Upload files',
  multiple = true,
  accept = '*',
  onFileSelect,
  disabled = false,
  variant = 'contained',
  error=false,
  helperText
}) => {
  return (
  <FormControl error={error}>
    <Button
      component="label"
      role={undefined}
      variant={variant}
      tabIndex={-1}
      startIcon={<CloudUploadIcon />}
      disabled={disabled}
    >
      {label}
      <VisuallyHiddenInput
        type="file"
        multiple={multiple}
        accept={accept}
        onChange={(event) => {
          const files = event.target.files;
          if (onFileSelect) {
            onFileSelect(files);
          }
        }}
      />
    </Button>
    {helperText && (
        <FormHelperText>{helperText}</FormHelperText>
    )}
  </FormControl>
  );
};

export default InputFileUpload;
