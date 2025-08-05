// NOTICE - Incomplete code excerpt for academic reference only. See DISCLAIMER.md
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using REDACTED.Hr.Models;
using REDACTED.Hr.ViewModels;

namespace REDACTED.Hr.Services
{
    public interface ISessionService
    {
        List<ConsultantResumeViewModel> GetConsultantResumeSessionData();
        bool SaveConsultantResumeSession(List<ConsultantResumeViewModel> sessionModelList);
        ConsultantResumeViewModel InitSessionData(User user);
        AssignmentViewModel GetAssignment(int userId, int assignmentId);
        bool DeleteAssignment(int userId, int assignmentId);
        bool SaveOrUpdateAssignment(int userId, int assignmentId, string title, string client, int yearFrom, int? yearTo, string description, bool update, bool saveToSession);
        bool ShowSkillLevels(int userId, bool showSkillLevel, bool showExperience, int skillLevel);
        QualificationViewModel GetQualification(int userId, int qualId);
        bool DeleteQualification(int userId, int qualId);
        bool DeleteAllQualifications(int userId);
        bool SaveOrUpdateQualification(int userId, int qualId, string title, int skillLevel, string yearsExperience, bool isIndustryExperience, bool update, bool saveToSession);
        EducationViewModel GetEducation(int userId, int edId);
        bool DeleteEducation(int userId, int edId);
        bool SaveOrUpdateEducation(int userId, int edId, string title, int yearFrom, int? yearTo, string description, string institution, bool update, bool toSessionOnly);
        LanguageViewModel GetLanguage(int userId, int langId);
        bool DeleteLanguage(int userId, int langId);
        bool SaveOrUpdateLanguage(int userId, int langId, string title, bool update, bool saveToSession);
        FreeTextViewModel GetFreeText(int userId);
        bool SaveOrUpdateFreeText(int userId, int textId, string text);
        ResumeTitleViewModel GetResumeTitle(int userId);
        bool SaveOrUpdateResumeTitle(int userId, int titleId, string title);
        void ClearSession();

    }
}
