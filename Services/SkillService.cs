// NOTICE - Incomplete code excerpt for academic reference only. See DISCLAIMER.md
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Serilog;
using REDACTED.Hr.Business;
using REDACTED.Hr.Data;
using REDACTED.Hr.Extensions;
using REDACTED.Hr.Models;
using REDACTED.Hr.ViewModels;

namespace REDACTED.Hr.Services
{
    public class SkillService : ISkillService
    {
        private readonly ISkillRepository _skillRepository;
        private readonly ISkillValueRepository _skillValueRepository;
        private readonly ISkillCategoryRepository _skillCategoryRepository;
        private readonly ILogger _logger;

        public SkillService(
            ISkillRepository skillRepository,
            ISkillValueRepository skillValueRepository,
            ISkillCategoryRepository skillCategoryRepository)
        {
            /*REDACTED*/
        }

        public SkillValue AddOrUpdateSkillValue(User user, int id, int value, string yearsOfExperience)
        {
            /*REDACTED*/
        }

        public IEnumerable<SkillListItemViewModel> GetBottomSkills(int count = 5)
        {
            /*REDACTED*/
        }

        public IEnumerable<SkillListItemViewModel> GetTopSkills(int count = 5)
        {
            /*REDACTED*/
        }

        public IEnumerable<SkillCategory> GetAllSkillCategories()
        {
            /*REDACTED*/
        }

        public List<SkillViewModel> GetAllSkillsByUserId(int userId)
        {
            /*REDACTED*/
        }

        public List<SkillWithValueAndExperience> GetAllSkillWithValuesExperienceByUserId(int userId)
        {
            /*REDACTED*/
        }

        public IEnumerable<SkillViewModel> GetAllHighSkillsByUserId(int userId, int minimumSkillLevel)
        {
            return _skillValueRepository.GetAll()
                .Include(x => x.Skill)
                .ThenInclude( x => x.SkillCategory)
                .Include(x => x.User)
                .Where(x => x.User.Id == userId)
                .Where(x => x.Value >= minimumSkillLevel)
                .ToList()
                .Where(x => x.Skill != null) // remove skill values w o a skill in memory - needs to be last
                .Select(x => new SkillViewModel
                {
                    Id = x.Id,
                    Title = x.Skill.Title,
                    Value = x.Value,
                    UrlSegment = x.Skill.Title.ToUrlSegment(),
                    YearsOfExperience = x.YearsOfExperience,
                    SkillCategoryId = x.Skill.SkillCategory.Id,
                });
        }

        public SkillCategory GetCategoryByUrlSegment(string segment)
        {
            /*REDACTED*/
        }

        public Skill GetSkillByUrlSegment(string segment, string categorySegment)
        {
            /*REDACTED*/
        }

        public List<SkillCategoryViewModel> GetSkillTree(int userId, bool includeEmptySkillValues)
        {
            /*REDACTED*/
        }

        public List<SkillValue> GetSkillValuesBySkill(Skill skill)
        {
            /*REDACTED*/
        }

        public List<Skill> Search(string query)
        {
            /*REDACTED*/
        }

        public bool Delete(SkillValue skillValue, bool deleteRow = false)
        {
            /*REDACTED*/
        }

        public SkillCategory GetCategory(int id)
        {
            /*REDACTED*/
        }

        public Skill GetSkillById(int id)
        {
            /*REDACTED*/
        }

        public IList<Skill> GetSkillsByIds(List<int> ids)
        {
            /*REDACTED*/
        }

        public bool SkillExists(string title)
        {
            /*REDACTED*/
        }

        public Skill AddSkill(int categoryId, string name)
        {
            /*REDACTED*/
        }

        public void DeleteSkill(int id)
        {
            /*REDACTED*/
        }

        public SkillCategory AddCategory(string title)
        {
            /*REDACTED*/
        }

        public void DeleteCategory(int id)
        {
            /*REDACTED*/
        }
    }
}
