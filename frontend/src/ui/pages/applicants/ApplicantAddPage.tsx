import React, { useState } from "react";
import ApplicantAdd from "../../components/applicants/ApplicantAdd";
import CustomTabs from "../../components/common/customTabs/customTabs";
import EducationAdd from "../../components/educations/EducationAdd";

const tabs = {
  APPLICANT: "applicant",
  EDUCATION: "education"
}

const ApplicantAddPage = () => {
    const [activeTab, setActiveTab] = useState<string>(tabs.APPLICANT);
    const [applicantId, setApplicantId] = useState<number>(0);

    const tabItems = [
        { 
          label: 'Applicant Details', 
          value: 'applicant', 
          disabled: activeTab !== tabs.APPLICANT, 
          content:( 
            <ApplicantAdd onSuccess={(id) => { 
                setApplicantId(id); 
                setActiveTab(tabs.EDUCATION);
              }} 
            />
          )
        },
        { 
          label: 'Education Details', 
          value: 'education', 
          disabled: activeTab !== tabs.EDUCATION, 
          content: (<EducationAdd applicantId={applicantId} />)
        }
    ];

  return <CustomTabs activeTab={activeTab} tabs={tabItems} onTabChange={setActiveTab} />;
};

export default ApplicantAddPage;