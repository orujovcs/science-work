import { createTheme } from "@mui/material/styles";
import variables from "src/styles/variables.module.scss";

const theme = createTheme({
  // !Palette
  palette: {
    primary: {
      main: variables.primary,
      contrastText: variables.white,
    },
    secondary: {
      main: variables.secondary,
      contrastText: variables.text_secondary,
    },
    background: {
      default: variables.background,
    },
    text: {
      primary: variables.text_primary,
      secondary: variables.text_secondary,
    },
    info: {
      main: variables.info,
      light: variables.info_light,
      contrastText: variables.white,
    },
    warning: {
      main: variables.warning,
      light: variables.warning_light,
      contrastText: variables.white,
    },
    error: {
      main: variables.danger,
      light: variables.danger_light,
      contrastText: variables.white,
    },
    action: {
      focus: variables.primary,
      // hover: variables.primary_light,
      disabledBackground: variables.disable_background,
    },
  },

  // !Typography
  typography: {
    fontFamily:
      '"Poppins", Inter, system-ui, Avenir, Helvetica, Arial, sans-serif',
    h2: {
      fontSize: "40px",
      lineHeight: "60px",
      fontWeight: 600,
    },
    h3: {
      fontSize: "32px",
      lineHeight: "48px",
      fontWeight: 600,
    },
    h4: {
      fontSize: "24px",
      lineHeight: "36px",
      fontWeight: 500,
    },
    h5: {
      fontSize: "16px",
      lineHeight: "24px",
      fontWeight: 500,
    },
  },

  components: {
    // !Container
    MuiContainer: {
      defaultProps: {
        maxWidth: false,
        disableGutters: true,
      },
    },

    // !Button
    MuiButton: {
      styleOverrides: {
        root: {
          borderRadius: 4,
          textTransform: "initial",
          fontWeight: 600,
          minWidth: "auto",
          padding: "0 16px",
          boxShadow: "none",
        },
        sizeLarge: {
          fontSize: 16,
          lineHeight: "24px",
          fontWeight: 600,
          height: "56px",
        },
        sizeMedium: {
          fontSize: 14,
          fontWeight: 600,
          lineHeight: "20px",
          height: "44px",
        },
        sizeSmall: {
          fontSize: 14,
          fontWeight: 500,
          lineHeight: "20px",
          height: "36px",
        },
        outlinedSecondary: {
          color: variables.text_secondary,
          borderColor: variables.stroke,
        },
      },
    },

    // !Dialog (Modal)
    MuiDialog: {
      styleOverrides: {
        paper: {
          width: "100%",
          boxShadow: "0px 1px 8px 0px #12C9A81F",
        },
      },
    },
    MuiDialogTitle: {
      styleOverrides: {
        root: {
          fontSize: 16,
          lineHeight: "24px",
          fontWeight: 500,
          backgroundColor: variables.background,
          color: variables.primary,
          height: "48px",
          paddingInline: "12px 6px",
          display: "flex",
          justifyContent: "space-between",
          alignItems: "center",
        },
      },
    },
    MuiDialogContent: {
      styleOverrides: {
        root: {
          padding: "12px 16px !important",
        },
      },
    },
    MuiDialogContentText: {
      styleOverrides: {
        root: {
          fontSize: 14,
          lineHeight: "20px",
          textAlign: "center",
          maxWidth: 328,
          margin: "0 auto",
          color: variables.text_primary,
        },
      },
    },
    MuiDialogActions: {
      defaultProps: {
        disableSpacing: true,
      },
      styleOverrides: {
        root: {
          backgroundColor: variables.background,
          padding: "16px 12px",
          gap: 12,
        },
      },
    },

    // !TextField
    MuiTextField: {
      defaultProps: {
        variant: "outlined",
        size: "small",
      },
    },
    MuiInputBase: {
      styleOverrides: {
        root: {
          outline: "none",
          fontSize: 12,
          height: "48px",
          overflow: "hidden",

          "& .MuiOutlinedInput-notchedOutline": {
            transition: "0.2s",
            border: variables.inputBorder,
          },
          "&:hover .MuiOutlinedInput-notchedOutline, &.Mui-focused .MuiOutlinedInput-notchedOutline":
            {
              borderColor: `${variables.black_secondary} !important`,
            },
          "&.Mui-focused fieldset": {
            borderWidth: "1px !important",
          },
          "&:has(> input:read-only)": {
            backgroundColor: variables.background,
            input: {
              cursor: "default",
            },
          },
          "&:has(> input:read-only) > fieldset": {
            borderColor: `${variables.stroke} !important`,
          },
        },
        sizeSmall: {
          height: "28px",
        },
      },
    },
    MuiFormHelperText: {
      styleOverrides: {
        root: {
          fontSize: 10,
          lineHeight: "16px",
          marginLeft: 0,
        },
      },
    },

    // !Autocomplete
    MuiAutocomplete: {
      styleOverrides: {
        option: {
          fontSize: 12,
        },
        noOptions: {
          fontSize: 12,
        },
      },
    },

    // !Checkbox
    MuiCheckbox: {
      styleOverrides: {
        root: {
          padding: 0,
        },
      },
    },

    // !Chip
    MuiChip: {
      styleOverrides: {
        root: {
          fontSize: 12,
          lineHeight: "12px",
          height: 16,
          borderRadius: 6,
          gap: 4,
        },
        label: {
          padding: "0 4px",
        },
        deleteIcon: {
          width: 16,
          height: 16,
        },
      },
    },
  },
});

export default theme;
