export const ROUTES = {
    //Common
    ROOT :"/",
    UNAUTHORIZED :"/unauthorized",
    ERROR :"/error",
    LOGIN : "/login",
    FORGOT_PASSWORD : "/forgot-password",
    RESET_PASSWORD : "/reset-password",
    LOGOUT : "/logout",
    DASHBAORD: "/dashboard",
    PROFILE: "/profile",
    //Roles
    ROLES: "/roles",
    ROLEVIEW:"/roles/view/:id",
    ROLEADD:"/roles/add",
    ROLEEDIT:"/roles/edit/:id",
    //Master Codes
    MASTERCODES: "/mastercodes",
    MASTERCODEVIEW:"/mastercodes/view/:id",
    MASTERCODEADD:"/mastercodes/add",
    MASTERCODEEDIT:"/mastercodes/edit/:id",
    //Users
    USERS: "/users",
    USERVIEW:"/users/view/:id",
    USERADD:"/users/add",
    USEREDIT:"/users/edit/:id",
    //Jobs
    JOBS: "/jobs",
    JOBVIEW:"/jobs/view/:id",
    JOBADD:"/jobs/add",
    JOBEDIT:"/jobs/edit/:id",
    //Applicants
    APPLICANTS: "/applicants",
    APPLICANTVIEW:"/applicants/view/:id",
    APPLICANTADD:"/applicants/add",
    APPLICANTEDIT:"/applicants/edit/:id",
    //Educations
    EDUCATIONVIEW:"/education/view/:id",
    EDUCATIONADD:"/education/add/:id",
    EDUCATIONEDIT:"/education/edit/:id",
    //Applicant Evaluations
    APPLICANTEVALUATIONS: "/applicantevaluations",
    APPLICANTEVALUATIONVIEW:"/applicantevaluations/view/:id",
    APPLICANTEVALUATIONASSIGN:"/applicantevaluations/assign",
    APPLICANTEVALUATIONEDIT:"/applicantevaluations/edit/:id",
    //Interview
    INTERVIEWS: "/interviews",
    INTERVIEWVIEW:"/interviews/view/:id/:roundNumber",
    INTERVIEWADD:"/interviews/add",
    INTERVIEWEDIT:"/interviews/edit/:id/:roundNumber",
}