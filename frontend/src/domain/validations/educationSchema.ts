import z from "zod";

const specializationRegex = /^[a-zA-Z0-9 ]+$/;
const schoolOrInstituteNameRegex = /^[a-zA-Z0-9 ]+$/;
const boardOrUniversityRegex = /^[a-zA-Z0-9 ]+$/;
const percentageRegex = /^100(\.00)?$|^\d{1,2}(\.\d{1,2})?$/;
const cgpaRegex = /^10(\.00)?$|^\d{1,2}(\.\d{1,2})?$/;
const gradeRegex = /^[a-zA-Z0-9+ ]+$/;

export const educationEditSchema = z.object({
    education: z.array(
        z.object({
            id: z.number().min(1, "Education ID is required"),

            educationType: z.string().optional(),

            specialization: z.string()
                .nonempty("Specialization is required") 
                .min(2, "Specialization must be at least 2 characters")
                .max(200, "Specialization must be at most 200 characters")
                .regex(specializationRegex, "Specialization can only contain letters, numbers, and spaces"),

            schoolOrInstituteName: z.string()
                .nonempty("School/Institute Name is required") 
                .min(2, "School / Institute Name must be at least 2 characters")
                .max(200, "School / Institute must be at most 200 characters")
                .regex(schoolOrInstituteNameRegex, "School / Institute can only contain letters, numbers, and spacces"),

            boardOrUniversity: z.string()
                .nonempty("Board / University is required") 
                .min(2, "Board / University must be at least 2 characters")
                .max(200, "Board / University must be at most 200 characters")
                .regex(boardOrUniversityRegex, "Board / University can only contain letters, numbers, and spaces"),

            percentage: z.string().optional()
                .refine((val) => {return !val || percentageRegex.test(val); }, { message: "Percentage must be a valid number up to 100.00" }),

            cgpa: z.string().optional()
                .refine((val) => { return !val || cgpaRegex.test(val); }, { message: "CGPA must be a valid number e.g. 10.00" }),

            grade: z.string().optional()
                .refine((val) => {return !val || gradeRegex.test(val); }, { message: "Grade can only contain letters, numbers, and plus" })
                .refine(val => !val || val.length <= 200, { message: "Grade max length must be at most 100 characters" }), 

            startDate: z.date(),
            
            endDate: z.date(),
        }).refine(
            (data) => data.endDate >= data.startDate,
            {
                message: "End date must be after or equal to start date",
                path: ["endDate"],
            }
        )
    ),
});

export type EducationEditFormData = z.infer<typeof educationEditSchema>;

export const educationAddSchema = z.object({
    applicantId: z.number().min(0, "Applicant id is required."),

    educationCodeId: z.number().min(0, "Education Code ID is required."),

    specialization: z.string()
        .nonempty("Specialization is required") 
        .min(2, "Specialization must be at least 2 characters")
        .max(200, "Specialization must be at most 200 characters")
        .regex(specializationRegex, "Specialization can only contain letters, numbers, and spaces"),

    schoolOrInstituteName: z.string()
        .nonempty("School/Institute Name is required") 
        .min(2, "School / Institute Name must be at least 2 characters")
        .max(200, "School / Institute must be at most 200 characters")
        .regex(schoolOrInstituteNameRegex, "School / Institute can only contain letters, numbers, and spaces"),

    boardOrUniversity: z.string()
        .nonempty("Board / University is required") 
        .min(2, "Board / University must be at least 2 characters")
        .max(200, "Board / University must be at most 200 characters")
        .regex(boardOrUniversityRegex, "Board / University can only contain letters, numbers, and spaces"),

    percentage: z.string().optional()
        .refine((val) => {return !val || percentageRegex.test(val); }, { message: "Percentage must be a valid number up to 100.00" }),

    cgpa: z.string().optional()
        .refine((val) => { return !val || cgpaRegex.test(val); }, { message: "CGPA must be a valid number e.g. 10.00" }),

    grade: z.string().optional()
        .refine((val) => {return !val || gradeRegex.test(val); }, { message: "Grade can only contain letters, numbers, and plus" })
        .refine(val => !val || val.length <= 200, { message: "Grade max length must be at most 100 characters" }), 

    startDate: z.date(),
    
    endDate: z.date(),
}).refine(
    (data) => data.endDate >= data.startDate,
    {
        message: "End date must be after or equal to start date",
        path: ["endDate"], 
    }
);

export type EducationAddFormData = z.infer<typeof educationAddSchema>;