// NOTICE - Incomplete code excerpt for academic reference only. See DISCLAIMER.md
﻿using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using Serilog;
using REDACTED.Hr.Business;
using REDACTED.Hr.Models;
using REDACTED.Hr.Models.Configuration;
using REDACTED.Hr.Services;
using REDACTED.Hr.Services.Interfaces;
using REDACTED.Hr.ViewModels;

namespace REDACTED.Hr.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {
        private readonly ILogger _logger;
        private readonly IUserService _userService;
        private readonly IWageService _wageService;
        private readonly IWordResumeService _wordResumeService;
        private readonly IRelativeService _relativeService;
        private readonly IAppraisalService _appraisalService;
        private readonly IViewModelFactory _viewModelFactory;
        private readonly IAuthorizationService _authorizationService;
        private readonly ITechpoolService _techpoolService;
        private readonly IFollowupAnswerService _followupAnswerService;
        private readonly IChildService _childService;
        private readonly IAssignmentService _assignmentService;
        private readonly IEducationService _educationService;
        private readonly ISkillService _skillService;
        private readonly IQualificationService _qualificationService;
        private readonly ILanguageService _languageService;
        private readonly IFreeTextService _freeTextService;
        private readonly IResumeTitleService _resumeTitleService;
        private readonly AzureAdOptions _azureAdOptions;
        private readonly ISessionService _sessionService;
        private readonly IHttpClientFactory _clientFactory;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly AppSettings _appSettings;

        public UsersController(
            IUserService userService,
            IAppraisalService appraisalService,
            IRelativeService relativeService,
            IViewModelFactory viewModelFactory,
            IAuthorizationService authorizationService,
            IWageService wageService,
            IWordResumeService wordResumeService,
            ITechpoolService techpoolService,
            IFollowupAnswerService followupAnswerService,
            IChildService childService,
            IAssignmentService assignmentService,
            IEducationService educationService,
            ISkillService skillService,
            IQualificationService qualificationService,
            ILanguageService languageService,
            IFreeTextService freeTextService,
            IResumeTitleService resumeTitleService,
            IOptions<AzureAdOptions> azureAdOptions,
            ISessionService sessionService,
            IHttpClientFactory clientFactory,
            IHostingEnvironment hostingEnvironment,
            IOptions<AppSettings> appSettings)
        {
            /*REDACTED*/
        }

        public IActionResult Index()
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> Details(string name)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> Skills(string name)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> Wage(string name)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> ManageWage(string name, int id = 0)
        {
            /*REDACTED*/
        }

        /// <summary>
        /// Returns an consultant resume word document stream.
        /// </summary>
        /// <param name="name">consultant name.</param>
        /// <param name="company">Company name.</param>
        /// <returns>Returns a word docmument file stream.</returns>
        public async Task<IActionResult> ExportWordResume(string name, string company)
        {
            /*REDACTED*/
        }

        /// <summary>
        /// Get assignments by username.
        /// </summary>
        /// <param name="name">The name of the user to get assignments for.</param>
        /// <returns>The retrieved assignments.</returns>
        public async Task<IActionResult> Assignments(string name)
        {
            /*REDACTED*/
        }


        /// <summary>
        /// Get educations by username.
        /// </summary>
        /// <param name="name">The name of the user to get educations for.</param>
        /// <returns>The retrieved educations.</returns>
        public async Task<IActionResult> Educations(string name)
        {
            /*REDACTED*/
        }

        /// <summary>
        /// Get qualifications by username.
        /// </summary>
        /// <param name="name">The name of the user to get qualifications for.</param>
        /// <returns>The retrieved assignments.</returns>
        public async Task<IActionResult> Qualifications(string name)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> Languages(string name)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> FreeText(string name)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> ResumeTitle(string name)
        {
            /*REDACTED*/
        }


        public async Task<PartialViewResult> EditAssignment(int id, string name, bool saveToSession)
        {

/*REDACTED*/
        }


        /// <summary>
        /// Delete a Assignment by id.
        /// </summary>
        /// <param name="id">The id of the assignment to delete.</param>
        /// <returns>Redirects user to consultantprofile</returns>
        public async Task<IActionResult> DeleteAssignment(string name, int id)
        {
            /*REDACTED*/
        }

        public async Task<PartialViewResult> EditEducation(int id, string name, bool saveToSession)
        {

/*REDACTED*/
        }

        public async Task<PartialViewResult> EditQualification(int id, string name, bool saveToSession)
        {

/*REDACTED*/
        }

        public async Task<PartialViewResult> EditLanguage(int id, string name, bool saveToSession)
        {

/*REDACTED*/
        }

        public async Task<PartialViewResult> EditFreeText(int id, string name, bool saveToSession)
        {

/*REDACTED*/
        }

        public async Task<PartialViewResult> EditResumeTitle(int id, string name, bool saveToSession)
        {

/*REDACTED*/
        }

        public async Task<IActionResult> ConsultantProfile(string name, string action)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> ConsultantResume(string name, string action)
        {
            /*REDACTED*/
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageWage(string name, WagePostData postData)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> DeleteWage(string name, int id)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> Appraisals(string name)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> ManageAppraisal(string name, int id)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> DeleteAppraisal(string name, int id)
        {
            /*REDACTED*/
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageAppraisal(string name, AppraisalPostData postData)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> Relatives(string name)
        {
            /*REDACTED*/
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageUserRelative(string name, RelativePostData postData)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> DeleteRelative(string name, int id)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> ManageUserRelative(string name, int id = 0)
        {
            /*REDACTED*/
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddUserChild(string userName, string childName, DateTime childBirthDate)
        {
            /*REDACTED*/
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUserChild(string name, Child child)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> DeleteChild(string name, int id)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> ManageUserChild(string name, int id = 0)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> EditDetails(string name)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> Employment(string name)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> EditEmployment(string name)
        {
            /*REDACTED*/
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEmployment(string name, UserEmploymentViewModel postData)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> TerminateEmployment(string name)
        {
            /*REDACTED*/
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TerminateEmployment(string name, User user)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> EditSkills(string name)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> Techpool(string name, string years)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> EditTechpoolPrivateRefill(string name)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> AddTechpool(string name, int years, int id)
        {
            /*REDACTED*/
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddTechpoolPrivateRefill(string name, TechpoolPrivateRefill postData)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> DeleteTechpoolRefill(string name, int id)
        {
            /*REDACTED*/
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddTechpool(string name, TechpoolPostData postData, int years)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> DeleteTechpool(string name, int id, int years)
        {
            /*REDACTED*/
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTechpool(string name, TechpoolPostData postData, int years)
        {
            /*REDACTED*/
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDetails(string name, UserDetailsViewModel postData)
        {
            /*REDACTED*/
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSkills(string name, SkillsPostData postData)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> Followup(string name)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> Introduction(string name)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> EditIntroduction(string name)
        {
            /*REDACTED*/
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditIntroduction(string name, UserIntroductionViewModel postData)
        {
            /*REDACTED*/
        }

        /// <summary>
        /// Save an assignment.
        /// </summary>
        /// <param name="name">The name of the assignments belonging user.</param>
        /// <param name="title">The title of the assignment.</param>
        /// <param name="client">The client of the assignment.</param>
        /// <param name="yearFrom">The starting year of the assignment.</param>
        /// <param name="yearTo">The end year of the assignment.</param>
        /// <param name="description">Description of the assignment</param>
        /// <param name="id">The id of the assignment to save, null if it is a new assignment.</param>
        /// <param name="saveToSession">True if the assignment should be saved to session false otherwise</param>
        /// <returns>Redirects user to consultantprofile</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveAssignment(string name, string title, string client, int yearFrom, int? yearTo, string description, int id, bool saveToSession)
        {

/*REDACTED*/
        }

        /// <summary>
        /// Save an eduaction.
        /// </summary>
        /// <param name="name">The name of the educations belonging user.</param>
        /// <param name="title">The education title.</param>
        /// <param name="yearFrom">The year of the education.</param>
        /// <param name="yearTo">The end-year of the education.</param>
        /// <param name="description">Description of the education</param>
        /// <param name="id">The id of the education to save, null if it is a new education.</param>
        /// <param name="saveToSession">True if the education should be saved to session false otherwise</param>
        /// <returns>Redirects user to consultantprofile</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveEducation(string name, string title, int yearFrom, int? yearTo, string description, string institution, int id, bool saveToSession)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> DeleteEducation(string name, int id)
        {
            /*REDACTED*/
        }

        [HttpPost]
        public async Task<IActionResult> ShowSkillLevels(string name, bool showSkillLevel, bool showExperience, int skillLevel)
        {
            /*REDACTED*/
        }

        /// <summary>
        /// Save a qualification.
        /// </summary>
        /// <param name="name">The name of the qualifications belonging user.</param>
        /// <param name="title">The qualification title.</param>
        /// <param name="id">The id of the qualification to save, null if it is a new qualification.</param>
        /// <param name="skillLevel">The skill level of the qualification from 1 - 5 where 5 is highest</param>
        /// <param name="yearsExperience">The years of experience the user has</param>
        /// <param name="isIndustryExperience">True if the experience is of the type industry experience</param>
        /// <param name="saveToSession">True if the qualification should be saved to session false otherwise</param>
        /// <returns>Redirects user to consultantprofile</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveQualification(string name, string title, int id, int skillLevel, string yearsExperience, bool isIndustryExperience, bool saveToSession)
        {
            _logger.Information("Edit Qualification - Post");
            var update = id > 0;
            
            if (saveToSession)
            {

/*REDACTED*/
            }
            else
            {
                if (string.IsNullOrWhiteSpace(title)) 
                {
                    /*REDACTED*/
                }
                
                var init = await Initialize(name, PolicyNames.EditConsultantProfile);

                if (init.ActionResult != null)
                {
                    /*REDACTED*/
                }
                
                if (id > 0)
                {
                    var qualificationToEdit = _qualificationService.GetQualificationById(id);
                    var titleChanged = qualificationToEdit.Title != title;
                    
                    if (titleChanged)
                    {
                        /*REDACTED*/
                    }
                    
                    qualificationToEdit.Title = title;
                    qualificationToEdit.Value = skillLevel;
                    qualificationToEdit.YearsOfExperience = yearsExperience;
                    qualificationToEdit.IsIndustryExperience = isIndustryExperience;

                    _qualificationService.Update(qualificationToEdit);

                    _logger.Information("Update Qualification - Qualification updated");
                }
                else
                {
                    /*REDACTED*/
                }

                if (_sessionService.GetConsultantResumeSessionData() != null)
                {
                    _sessionService.SaveOrUpdateQualification(init.User.Id, id, title, skillLevel, yearsExperience, isIndustryExperience, update, saveToSession);
                }

                return RedirectToAction("ConsultantProfile");
            }
        }

        public async Task<IActionResult> GetQualificationsFromSkills(string name)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> DeleteQualification(string name, int id)
        {
            /*REDACTED*/
        }

        /// <summary>
        /// This one gets called from the "Clear" qualifications on the consultant profile page
        /// </summary>
        /// <param name="name">The user on the url-segment, ex. /users/kalle-anka</param>
        /// <returns></returns>
        public async Task<IActionResult> DeleteAllQualifications(string name)
        {
            /*REDACTED*/
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveLanguage(string name, string title, int id, bool saveToSession)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> DeleteLanguage(string name, int id)
        {
            /*REDACTED*/
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveFreeText(string name, string text, int id, bool saveToSession)
        {
            /*REDACTED*/
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveResumeTitle(string name, string title, int id, bool saveToSession)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> DeleteFreeText(string name, int id)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> ResetSession(string name)
        {
            /*REDACTED*/
        }

        public async Task<IActionResult> Personnel(string name, string action)
        {
            /*REDACTED*/
        }

        private async Task<(User User, IActionResult ActionResult)> Initialize(string name, bool includeInactiveUsers = false)
        {
            /*REDACTED*/
        }

        private async Task<(User User, IActionResult ActionResult)> Initialize(string name, string policyName, bool includeInactiveUsers = false)
        {
            /*REDACTED*/
        }

        private async Task<AuthenticationResult> GetAuthToken()
        {
            /*REDACTED*/
        }
    }
}
