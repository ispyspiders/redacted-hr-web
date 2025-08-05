// NOTICE - Incomplete code excerpt for academic reference only. See DISCLAIMER.md
﻿using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc;
using REDACTED.Hr.Models.Interfaces;

namespace REDACTED.Hr.Models
{
    public class Qualification : IChangeTrackedEntity, IDeletable
    {
        [ForeignKey("User")]
        public int UserId { get; set; }

        public int Id { get; set; }

        public string Title { get; set; }

        public DateTime Created { get; set; }

        public string CreatedBy { get; set; }

        public DateTime Updated { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime? Deleted { get; set; }

        public string UrlSegment { get; set; }

        public int? Value { get; set; }

        public string YearsOfExperience { get; set; }

        public bool IsIndustryExperience { get; set; }
    }
}
