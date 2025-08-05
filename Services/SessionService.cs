// NOTICE - Incomplete code excerpt for academic reference only. See DISCLAIMER.md
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Serilog;
using REDACTED.Hr.Business;
using REDACTED.Hr.Helpers;
using REDACTED.Hr.Models;
using REDACTED.Hr.ViewModels;

namespace REDACTED.Hr.Services
{
    public class SessionService : ISessionService
    {
        private ISession Session => _httpContextAccessor.HttpContext.Session;
        private const string SessionData = "ConsultantResumeModel";

        private readonly ILogger _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IViewModelFactory _viewModelFactory;




        public SessionService(IHttpContextAccessor httpContextAccessor, IViewModelFactory viewModelFactory)
        {
            /*REDACTED*/
        }


        public List<ConsultantResumeViewModel> GetConsultantResumeSessionData() => Session.Get<List<ConsultantResumeViewModel>>(SessionData);

        public bool SaveConsultantResumeSession(List<ConsultantResumeViewModel> sessionModelList)
        {

/*REDACTED*/
        }

        public void ClearSession()
        {
            /*REDACTED*/
        }

        public ConsultantResumeViewModel InitSessionData(User user)
        {

/*REDACTED*/
        }


        //*********************ASSIGNMENT*************************

        public AssignmentViewModel GetAssignment(int userId, int assignmentId)
        {

/*REDACTED*/
        }


        public bool DeleteAssignment(int userId, int assignmentId)
        {

/*REDACTED*/
        }

        public bool SaveOrUpdateAssignment(int userId, int assignmentId, string title, string client, int yearFrom, int? yearTo, string description, bool update, bool saveToSession)
        {
            /*REDACTED*/
        }

        //*********************SKILLS*************************

        public bool ShowSkillLevels(int userId, bool showSkillLevel, bool showExperience, int skillLevel)
        {
            /*REDACTED*/
        }

        //*********************QUALIFICATIONS*************************

        public QualificationViewModel GetQualification(int userId, int qualId)
        {

/*REDACTED*/
        }


        public bool DeleteQualification(int userId, int qualId)
        {

/*REDACTED*/
        }

        public bool DeleteAllQualifications(int userId)
        {

/*REDACTED*/
        }

        public bool SaveOrUpdateQualification(int userId, int qualId, string title, int skillLevel, string yearsExperience, bool isIndustryExperience, bool update, bool saveToSession)
        {
            var sessionModelList = GetConsultantResumeSessionData();

            if (sessionModelList != null)
            {
                if (update && qualId > 0)
                {

                    var qualificationToEdit = sessionModelList.Where(x => x.User.Id == userId)
                        .Select(q => q.Qualifications.Where(qual => qual.Qualification.Id == qualId)
                        .Select(qualification => qualification.Qualification).FirstOrDefault()).FirstOrDefault();

                    qualificationToEdit.Title = title;
                    qualificationToEdit.Value = skillLevel;
                    qualificationToEdit.YearsOfExperience = yearsExperience;
                    qualificationToEdit.IsIndustryExperience = isIndustryExperience;
                }
                else
                {
                    var qualificationViewModel = new QualificationViewModel
                    {
                        Qualification = new Qualification
                        {
                            Title = title,
                            UserId = userId,
                            Value = skillLevel,
                            YearsOfExperience = yearsExperience,
                            IsIndustryExperience = isIndustryExperience,
                            //If qualification should be saved to session only, sets temporary id to highest id in the session model list+100(+100 to not get in the way of qualifications later added to the db while in session)
                            //else to the id of the qualification saved to the db
                            Id = saveToSession ? sessionModelList.Where(x => x.User.Id == userId).FirstOrDefault()
                                  .Qualifications.DefaultIfEmpty().Max(x => x == null ? 0 : x.Qualification.Id) + 1 : qualId,
                        },
                    };

                    var qualifications = sessionModelList.Where(x => x.User.Id == userId).FirstOrDefault().Qualifications.ToList();
                    qualifications.Add(qualificationViewModel);
                    sessionModelList.Where(x => x.User.Id == userId).FirstOrDefault().Qualifications = qualifications;
                }

                SaveConsultantResumeSession(sessionModelList);

                _logger.Information("SaveOrUpdateQualification - Qualification added/updated to session");

                return true;
            }
            else
            {
                /*REDACTED*/
            }
        }






        //*********************EDUCATION*************************


        public EducationViewModel GetEducation(int userId, int edId)
        {

/*REDACTED*/
        }

        public bool DeleteEducation(int userId, int edId)
        {

/*REDACTED*/
        }

        public bool SaveOrUpdateEducation(int userId, int edId, string title, int yearFrom, int? yearTo, string description, string institution, bool update, bool toSessionOnly)
        {
            /*REDACTED*/
        }






        //*********************LANGUAGES*************************


        public LanguageViewModel GetLanguage(int userId, int langId)
        {

/*REDACTED*/
        }

        public bool DeleteLanguage(int userId, int langId)
        {

/*REDACTED*/
        }

        public bool SaveOrUpdateLanguage(int userId, int langId, string title, bool update, bool saveToSession)
        {
            /*REDACTED*/
        }



        //*********************FREE TEXT*************************

        public FreeTextViewModel GetFreeText(int userId)
        {

/*REDACTED*/
        }



        public bool SaveOrUpdateFreeText(int userId, int textId, string text)
        {
            /*REDACTED*/
        }



        //*********************RESUME TITLE*************************

        public ResumeTitleViewModel GetResumeTitle(int userId)
        {

/*REDACTED*/
        }

        public bool SaveOrUpdateResumeTitle(int userId, int titleId, string title)
        {
            /*REDACTED*/
        }
    }
}
