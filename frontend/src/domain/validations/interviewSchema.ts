import z from "zod";
import { MAX_INTERVIEW_SCHEDULE_TIME } from "../shared/constants";

export const interviewEditSchema = z.object({
    id: z.number().min(1, "ID is required"),
    interviewerId: z.number().min(1, "Interviewer ID is required"),
    interviewStart: z.date(),                                           //Do not check date validation
    interviewEnd: z.date(),                                              //Do not check date validation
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
    interviewStart: z.date().refine(date => date > new Date(), { message: "Interview start date must be in the future" }),
    interviewEnd: z.date().refine(date => date > new Date(), { message: "Interview enddate must be in the future" }),
    interviewDetails: z.string()
        .min(3, "Interview details are required")
        .max(500, "Interview details must be at most 500 characters")
})
.superRefine((data, ctx) => {
  const { interviewStart, interviewEnd } = data;

  // Check if endDate is within 4 hours of startDate
  const maxEndDate = new Date(interviewStart.getTime() + MAX_INTERVIEW_SCHEDULE_TIME);
  if (interviewEnd > maxEndDate) {
    ctx.addIssue({
      path: ['interviewEnd'],
      code: 'custom',
      message: "End date must be within 4 hours of start date"
    });
  }
});

export type InterviewAddFormData = z.infer<typeof interviewAddSchema>;

export const interviewFeedbackSchema = z.object({
    id: z.number().min(1, "Interview round  id is required"),
    feedback: z.string()
        .nonempty("Interview feedback is required")
        .min(1, "Interview feedback must be atleast 1 character")
        .max(500, "Interview feedback must be at most 500 characters"),
    rating: z.string()
        .nonempty("Rating is required")
        .regex(/^[1-5]$/, { message: 'Rating must be a number between 1 and 5' })
});

export type InterviewFeedbackFormData = z.infer<typeof interviewFeedbackSchema>;