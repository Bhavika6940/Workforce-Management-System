import z from "zod";
import { MasterCodeIdConstant } from "../shared/constants";

const nameRegex = /^[a-zA-Z]+$/;
const phoneRegex = /^\+?[0-9]{8,15}$/;
const panRegex = /^[A-Z]{5}[0-9]{4}[A-Z]{1}$/;
const technologyStackRegex = /^([a-zA-Z0-9.#+\- ]+,)*[a-zA-Z0-9.#+\- ]+$/;
const totalExperienceRegex = /^\d+(\.\d+)?$/;
const aadhaarRegex = /^\d{12}$/;
const uanRegex = /^\d{12}$/;
const passportRegex = /^[A-PR-WYa-pr-wy][1-9]\d\s?\d{4}[1-9]$/;
const pinCodeRegex = /^[1-9][0-9]{5}$/;

export const applicantEditSchema = z.object({
    id: z.number().min(1, "Applicant ID is required"),

    firstName: z.string()
        .nonempty("Firstname is required")
        .min(2, "Firstname  must be at least 2 characters")
        .max(100, "Firstname must be at most 100 characters")
        .regex(nameRegex, "Firstname must contain only letters"),

    middleName: z.string().optional(),

    lastName: z.string()
        .nonempty("Lastname is required")
        .min(2, "Lastname must be at least 2 charcter")
        .max(100, "Lastname must be at most 100 characters")
        .regex(nameRegex, "Lastname must contain only letters"),

    email: z.string()
        .nonempty("Email is required")
        .transform((val) => val.trim().toLowerCase())
        .refine((val) => /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(val), { message: "Invalid email format" }),

    phone: z.string()
        .nonempty("Phone number is required")
        .regex(phoneRegex, "Phone number must be valid and atleast 8 charcters, contain only digits (optionally starting with +)"),
    
    alternatePhone: z.string().optional(),

    dob: z.date({ error: issue => issue.input === undefined ? "Date of Birth field is Required" : "Invalid date" }),

    pan: z.string().nonempty("PAN is required").regex(panRegex, "Invalid PAN format"),

    identificationId: z.number().min(1, "Identification ID is required"),

    identificationNumber: z.string().nonempty("Identification Number is required"),

    addressLine1: z.string()
        .nonempty("Address Line 1 is required")
        .min(2, "Address Line 1 must be at least 2 characters")
        .max(500, "Address Line 1 max length must be at most 500 characters"),

    addressLine2: z.string().optional()
        .refine(val => !val || val.length >= 2, { message: "Address Line 2 must be at least 2 characters" })
        .refine(val => !val || val.length <= 500, { message: "Address Line 2 max length must be at most 500 characters" }),

    cityId: z.number().min(1, "City is required"),

    otherCity: z.string().optional()
        .refine(val => !val || val.length >= 2, { message: "Other City must be at least 2 characters" })
        .refine(val => !val || val.length <= 200, { message: "Other City max length must be at most 200 characters" }),   

    pinCode: z.string().nonempty("Pin Code is required").regex(pinCodeRegex, "Invalid Indian PIN Code format"),

    stateId: z.number().min(1, "State is required"),

    otherState: z.string().optional()
        .refine(val => !val || val.length >= 2, { message: "Other State must be at least 2 characters" })
        .refine(val => !val || val.length <= 200, { message: "Other State max length must be at most 200 characters" }),  

    countryId: z.number().min(1, "Country is required"),

    otherCountry:  z.string().optional()
        .refine(val => !val || val.length >= 2, { message: "Other Country must be at least 2 characters" })
        .refine(val => !val || val.length <= 200, { message: "Other Country max length must be at most 200 characters" }), 

    technologyStack: z.string()
        .nonempty("Technology stack is required")
        .min(2, "Technology stack must be at least 2 characters")
        .regex(technologyStackRegex, "Technology stack must be a comma-separated list of valid items"),

    totalExperience: z.string().min(0, "Total Experience must be a positive number").regex(totalExperienceRegex, "Total Experience be a valid number"),

    isActive: z.boolean()

}).superRefine((data, ctx) => {
    const { alternatePhone ,identificationId, identificationNumber } = data;

    // Alternate Phone Validation
    if(alternatePhone){
        if (!phoneRegex.test(alternatePhone)) {
        ctx.addIssue({
            path: ["alternatePhone"],
            code: 'custom', 
            message: "Alternate Phone number must be valid and atleast 8 charcters, contain only digits (optionally starting with +)",
        });
        }
    }

    // Identifcation Number Aadhar Validation
    if (identificationId === MasterCodeIdConstant.IDENTIFICATION_AADHAR && identificationNumber) {
        if (!aadhaarRegex.test(identificationNumber)) {
        ctx.addIssue({
            path: ["identificationNumber"],
            code: 'custom', 
            message: "Aadhar number must be a 12-digit numeric value",
        });
        }
    }   
    
    // Identifcation Number UAN validation
    if (identificationId === MasterCodeIdConstant.IDENTIFICATION_UAN && identificationNumber) {
        if (!uanRegex.test(identificationNumber)) {
        ctx.addIssue({
            path: ["identificationNumber"],
            code: "custom",
            message: "UAN must be a 12-digit numeric value",
        });
        }
    }

    // Identifcation Number Passport validation
    if (identificationId === MasterCodeIdConstant.IDENTIFICATION_PASSPORT && identificationNumber) {
        if (!passportRegex.test(identificationNumber)) {
        ctx.addIssue({
            path: ["identificationNumber"],
            code: "custom",
            message: "Passport number format is invalid",
        });
        }
    }   
});

export type ApplicantEditFormData = z.infer<typeof applicantEditSchema>;

//Add Page Schema
export const applicantAddSchema = z.object({
    firstName: z.string()
        .nonempty("Firstname is required")
        .min(2, "Firstname  must be at least 2 characters")
        .max(100, "Firstname must be at most 100 characters")
        .regex(nameRegex, "Firstname must contain only letters"),

    middleName: z.string().optional(),

    lastName: z.string()
        .nonempty("Lastname is required")
        .min(2, "Lastname must be at least 2 charcter")
        .max(100, "Lastname must be at most 100 characters")
        .regex(nameRegex, "Lastname must contain only letters"),

    email: z.string()
        .nonempty("Email is required")
        .transform((val) => val.trim().toLowerCase())
        .refine((val) => /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(val), {
            message: "Invalid email format",
        }),

    phone: z.string()
        .nonempty("Phone number is required")
        .regex(phoneRegex, "Phone number must be valid and atleast 8 charcters, contain only digits (optionally starting with +)"),

    alternatePhone: z.string().optional(),

    dob: z.date({error: issue => issue.input === undefined ? "Date of Birth field is Required" : "Invalid date"}),

    pan: z.string().nonempty("PAN is required").regex(panRegex, "Invalid PAN format"),

    identificationId: z.number().min(1, "Identification ID is required"),

    identificationNumber: z.string().nonempty("Identification Number is required"),

    addressLine1: z.string()
        .nonempty("Address Line 1 is required")
        .min(2, "Address Line 1 must be at least 2 characters")
        .max(500, "Address Line 1 max length must be at most 500 characters"),

    addressLine2: z.string().optional()
        .refine(val => !val || val.length >= 2, { message: "Address Line 2 must be at least 2 characters" })
        .refine(val => !val || val.length <= 500, { message: "Address Line 2 max length must be at most 500 characters" }), 

    cityId: z.number().min(1, "City is required"),

    otherCity: z.string().optional()
        .refine(val => !val || val.length >= 2, { message: "Other City must be at least 2 characters" })
        .refine(val => !val || val.length <= 200, { message: "Other City max length must be at most 200 characters" }), 

    pinCode: z.string().nonempty("Pin Code is required").regex(pinCodeRegex, "Invalid Indian PIN Code format"),

    stateId: z.number().min(1, "State is required"),

    otherState: z.string().optional()
        .refine(val => !val || val.length >= 2, { message: "Other State must be at least 2 characters" })
        .refine(val => !val || val.length <= 200, { message: "Other State max length must be at most 200 characters" }),  

    countryId: z.number().min(1, "Country is required"),

    otherCountry:  z.string().optional()
        .refine(val => !val || val.length >= 2, { message: "Other Country must be at least 2 characters" })
        .refine(val => !val || val.length <= 200, { message: "Other Country max length must be at most 200 characters" }), 

    technologyStack: z.string()
        .nonempty("Technology stack is required")
        .min(2, "Technology stack must be at least 2 characters")
        .regex(technologyStackRegex, "Technology stack must be a comma-separated list of valid items"),

    totalExperience: z.string()
        .min(0, "Total Experience must be a positive number")
        .regex(totalExperienceRegex, "Total Experience be a valid number"),

    resume: z.any().refine((file: File | File [] | null) => {return file !== null && file !== undefined}, "Resume file is required"),

    coverLetter: z.any().optional()
}).superRefine((data, ctx) => {
    const { alternatePhone, identificationId, identificationNumber } = data;

    // Alternate Phone Validation
    if(alternatePhone){
        if (!phoneRegex.test(alternatePhone)) {
        ctx.addIssue({
            path: ["alternatePhone"],
            code: 'custom', 
            message: "Alternate Phone number must be valid and atleast 8 charcters, contain only digits (optionally starting with +)",
        });
        }
    }

    // Identifcation Number Aadhar Validation
    if (identificationId === MasterCodeIdConstant.IDENTIFICATION_AADHAR && identificationNumber) {
        if (!aadhaarRegex.test(identificationNumber)) {
        ctx.addIssue({
            path: ["identificationNumber"],
            code: 'custom', 
            message: "Aadhar number must be a 12-digit numeric value",
        });
        }
    }   
    
    // Identifcation Number UAN validation
    if (identificationId === MasterCodeIdConstant.IDENTIFICATION_UAN && identificationNumber) {
        if (!uanRegex.test(identificationNumber)) {
        ctx.addIssue({
            path: ["identificationNumber"],
            code: "custom",
            message: "UAN must be a 12-digit numeric value",
        });
        }
    }

    // Identifcation Number Passport validation
    if (identificationId === MasterCodeIdConstant.IDENTIFICATION_PASSPORT && identificationNumber) {
        if (!passportRegex.test(identificationNumber)) {
        ctx.addIssue({
            path: ["identificationNumber"],
            code: "custom",
            message: "Passport number format is invalid",
        });
        }
    }
});

export type ApplicantAddFormData = z.infer<typeof applicantAddSchema>;

export const applicantLinkSchema = z.object({
    applicantId: z.number().min(1, "Applicant ID is required"),
    jobId: z.number().min(1, "Job ID is required")
});

export type ApplicantLinkFormData = z.infer<typeof applicantLinkSchema>;

export const applicantChangeStatusSchema = z.object({
    applicantId: z.number().min(1, "Applicant ID is required"),
    statusCodeId: z.number().min(1, "Status Code ID is required")
});

export type ApplicantChangeStatusFormData = z.infer<typeof applicantChangeStatusSchema>;