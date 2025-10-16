import { ROUTES } from "./routes";
import { PERMISSIONSCONSTANT } from "../../domain/shared/constants";
import MasterCodesListPage from '../../ui/pages/masterCodes/MasterCodeListPage';
import MasterCodeAddPage from '../../ui/pages/masterCodes/MasterCodeAddPage';
import MasterCodeEditPage from '../../ui/pages/masterCodes/MasterCodeEditPage';
import MasterCodeViewPage from '../../ui/pages/masterCodes/MasterCodeViewPage';
import UsersListPage from '../../ui/pages/users/UserListPage';
import UserViewPage from '../../ui/pages/users/UserViewPage';
import UserEditPage from '../../ui/pages/users/UserEditPage';
import UserAddPage from '../../ui/pages/users/UserAddPage';
import JobsListPage from '../../ui/pages/jobs/JobListPage';
import JobViewPage from '../../ui/pages/jobs/JobViewPage';
import JobEditPage from '../../ui/pages/jobs/JobEditPage';
import JobAddPage from '../../ui/pages/jobs/JobAddPage';
import ApplicantsListPage from '../../ui/pages/applicants/ApplicantListPage';
import ApplicantAddPage from '../../ui/pages/applicants/ApplicantAddPage';
import ApplicantEditPage from '../../ui/pages/applicants/ApplicantEditPage';
import ApplicantViewPage from '../../ui/pages/applicants/ApplicantViewPage';
import EducationAddPage from '../../ui/pages/educations/EducationAddPage';
import EducationEditPage from '../../ui/pages/educations/EducationEditPage';
import EducationViewPage from '../../ui/pages/educations/EducationViewPage';
import RolesListPage from '../../ui/pages/roles/RoleListPage';
import RoleAddPage from '../../ui/pages/roles/RoleAddPage';
import RoleEditPage from '../../ui/pages/roles/RoleEditPage';
import RoleViewPage from '../../ui/pages/roles/RoleViewPage';
import ApplicantEvaluationAddPage from '../../ui/pages/applicantEvaluations/ApplicantEvaluationAddPage';
import ApplicantEvaluationEditPage from '../../ui/pages/applicantEvaluations/ApplicantEvaluationEditPage';
import ApplicantEvaluationsListPage from '../../ui/pages/applicantEvaluations/ApplicantEvaluationListPage';
import ApplicantEvaluationViewPage from '../../ui/pages/applicantEvaluations/ApplicantEvaluationViewPage';
import InterviewAddPage from '../../ui/pages/interviews/InterviewAddPage';
import InterviewEditPage from '../../ui/pages/interviews/InterviewEditPage';
import InterviewsListPage from '../../ui/pages/interviews/InterviewListPage';
import InterviewViewPage from '../../ui/pages/interviews/InterviewViewPage';
import Dashboard from "../../ui/components/dashboard/Dashboard";
import ProfilePage from "../../ui/pages/profile/ProfilePage";
import ErrorPage from "../../ui/pages/errors/ErrorPage";
import UnauthorizedPage from "../../ui/pages/unauthorized/UnauthorizedPage";

export interface AppRoute {
  path: string;
  element: React.ReactNode;
  permission?: string;
}

export const protectedRoutes: AppRoute[] = [
    //Dasboard
    { path: ROUTES.DASHBAORD, element: <Dashboard /> },
    { path: ROUTES.PROFILE, element: <ProfilePage />  },
    //Unthorize and error
    { path: ROUTES.UNAUTHORIZED, element: <UnauthorizedPage />},
    { path: ROUTES.ERROR, element: <ErrorPage />},
    //Roles Route
    { path: ROUTES.ROLES, element:  <RolesListPage />, permission: PERMISSIONSCONSTANT.ROLE.VIEWALL },
    { path: ROUTES.ROLEVIEW, element:  <RoleViewPage />, permission: PERMISSIONSCONSTANT.ROLE.VIEW },
    { path: ROUTES.ROLEADD, element:  <RoleAddPage />, permission: PERMISSIONSCONSTANT.ROLE.CREATE },
    { path: ROUTES.ROLEEDIT, element:  <RoleEditPage />, permission: PERMISSIONSCONSTANT.ROLE.UPDATE },
    //Master Codes Route
    { path: ROUTES.MASTERCODES, element:  <MasterCodesListPage />, permission: PERMISSIONSCONSTANT.MASTERCODE.VIEWALL },
    { path: ROUTES.MASTERCODEVIEW, element:  <MasterCodeViewPage />, permission: PERMISSIONSCONSTANT.MASTERCODE.VIEW },
    { path: ROUTES.MASTERCODEADD, element:  <MasterCodeAddPage />, permission: PERMISSIONSCONSTANT.MASTERCODE.CREATE },
    { path: ROUTES.MASTERCODEEDIT, element:  <MasterCodeEditPage />, permission: PERMISSIONSCONSTANT.MASTERCODE.UPDATE },
    //Users Route
    { path: ROUTES.USERS, element:  <UsersListPage />, permission: PERMISSIONSCONSTANT.USER.VIEWALL },
    { path: ROUTES.USERVIEW, element:  <UserViewPage />, permission: PERMISSIONSCONSTANT.USER.VIEW },
    { path: ROUTES.USERADD, element:  <UserAddPage />, permission: PERMISSIONSCONSTANT.USER.CREATE },
    { path: ROUTES.USEREDIT, element:  <UserEditPage />, permission: PERMISSIONSCONSTANT.USER.EDIT },
    //Jobs Route
    { path: ROUTES.JOBS, element:  <JobsListPage />, permission: PERMISSIONSCONSTANT.JOB.VIEWALL },
    { path: ROUTES.JOBVIEW, element:  <JobViewPage />, permission: PERMISSIONSCONSTANT.JOB.VIEW },
    { path: ROUTES.JOBADD, element:  <JobAddPage />, permission: PERMISSIONSCONSTANT.JOB.CREATE },
    { path: ROUTES.JOBEDIT, element:  <JobEditPage />, permission: PERMISSIONSCONSTANT.JOB.EDIT },
    //Applicants Route
    { path: ROUTES.APPLICANTS, element:  <ApplicantsListPage />, permission: PERMISSIONSCONSTANT.APPLICANT.VIEWALL },
    { path: ROUTES.APPLICANTVIEW, element:  <ApplicantViewPage />, permission: PERMISSIONSCONSTANT.APPLICANT.VIEW },
    { path: ROUTES.APPLICANTADD, element:  <ApplicantAddPage />, permission: PERMISSIONSCONSTANT.APPLICANT.CREATE },
    { path: ROUTES.APPLICANTEDIT, element:  <ApplicantEditPage />, permission: PERMISSIONSCONSTANT.APPLICANT.EDIT },
    //Educations Route
    { path: ROUTES.EDUCATIONVIEW, element:  <EducationViewPage />, permission: PERMISSIONSCONSTANT.APPLICANT.VIEW },
    { path: ROUTES.EDUCATIONADD, element:  <EducationAddPage />, permission: PERMISSIONSCONSTANT.APPLICANT.CREATE },
    { path: ROUTES.EDUCATIONEDIT, element:  <EducationEditPage />, permission: PERMISSIONSCONSTANT.APPLICANT.EDIT },
    //Applicant Evaluation Routes
    { path: ROUTES.APPLICANTEVALUATIONS, element:  <ApplicantEvaluationsListPage />, permission: PERMISSIONSCONSTANT.APPLICANTEVALUATION.VIEWALL },
    { path: ROUTES.APPLICANTEVALUATIONVIEW, element:  <ApplicantEvaluationViewPage />, permission: PERMISSIONSCONSTANT.APPLICANTEVALUATION.VIEW },
    { path: ROUTES.APPLICANTEVALUATIONASSIGN, element:  <ApplicantEvaluationAddPage />, permission: PERMISSIONSCONSTANT.APPLICANTEVALUATION.ASSIGN },
    { path: ROUTES.APPLICANTEVALUATIONEDIT, element:  <ApplicantEvaluationEditPage />, permission: PERMISSIONSCONSTANT.APPLICANTEVALUATION.UPDATE },
    //Interviews
    { path: ROUTES.INTERVIEWS, element:  <InterviewsListPage />, permission: PERMISSIONSCONSTANT.INTERVIEWSCHEDULE.VIEWALL },
    { path: ROUTES.INTERVIEWVIEW, element:  <InterviewViewPage />, permission: PERMISSIONSCONSTANT.INTERVIEWSCHEDULE.VIEW },
    { path: ROUTES.INTERVIEWADD, element:  <InterviewAddPage />, permission: PERMISSIONSCONSTANT.INTERVIEWSCHEDULE.CREATE },
    { path: ROUTES.INTERVIEWEDIT, element:  <InterviewEditPage />, permission: PERMISSIONSCONSTANT.INTERVIEWSCHEDULE.UPDATE },
];