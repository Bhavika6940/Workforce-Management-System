import z from "zod";
import { MasterCodeIdConstant } from "../shared/constants";

export const applicantEvaluationChangeStatusSchema = z.object({
    id: z.number().min(1, "Applicant Evaluation ID is required"),
    statusCodeId: z.number().min(1, "Status is required"),
    rejectionReason: z.string().optional(),
}).superRefine((data, ctx) => {
  if (data.statusCodeId === MasterCodeIdConstant.REJECTED_STATUS_ID && !data.rejectionReason?.trim()) {
    ctx.addIssue({
      path: ['rejectionReason'],
      code: 'custom',
      message: 'Rejection reason is required when status is Rejected',
    });
  }
});

export type ApplicantEvaluationChangeStatusFormData = z.infer<typeof applicantEvaluationChangeStatusSchema>;


export const applicantEvaluationEditSchema = z.object({
    id: z.number().min(1, "Applicant Evaluation ID is required"),
    hiringManagerId:  z.number().min(1, "Hiring Mananger ID is required"),
    statusCodeId: z.number().min(1, "Status is required"),
    isActive: z.boolean(),
});

export type ApplicantEvaluationEditFormData = z.infer<typeof applicantEvaluationEditSchema>;

export const applicantEvaluationAddSchema = z.object({
    hiringManagerId:  z.number().min(1, "Hiring Mananger ID is required"),
    applicantId:  z.number().min(1, "Applicant ID is required"),
    jobId:  z.number().min(1, "Job ID is required"),
});

export type ApplicantEvaluationAddFormData = z.infer<typeof applicantEvaluationAddSchema>;