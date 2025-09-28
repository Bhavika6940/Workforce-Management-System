import z from "zod";

export const interviewEditSchema = z.object({
    id: z.number().min(1, "ID is required"),
    interviewerId: z.number().min(1, "Interviewer ID is required"),
    interviewDate: z.date()
        .refine(date => date > new Date(), {
            message: "Interview date must be in the future",
        }),
    interviewDetails: z.string()
        .min(3, "Interview details are required")
        .max(500, "Interview details must be at most 500 characters"),
    statusCodeId: z.number().min(1, "Status Code is required"),
});

export type InterviewEditFormData = z.infer<typeof interviewEditSchema>;

export const interviewAddSchema = z.object({
    applicantId: z.number().min(1, "Applicant is required"),
    jobId: z.number().min(1, "Job is required"),
    interviewerId: z.number().min(1, "Interviewer is required"),
    interviewDate: z.date()
        .refine(date => date > new Date(), {
            message: "Interview date must be in the future",
        }),
    interviewDetails: z.string()
        .min(3, "Interview details are required")
        .max(500, "Interview details must be at most 500 characters")
});

export type InterviewAddFormData = z.infer<typeof interviewAddSchema>;