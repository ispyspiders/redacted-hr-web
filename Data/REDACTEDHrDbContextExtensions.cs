// NOTICE - Incomplete code excerpt for academic reference only. See DISCLAIMER.md
﻿using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using REDACTED.Hr.Models;
using REDACTED.Hr.Services;
using REDACTED.Hr.ViewModels;

namespace REDACTED.Hr.Data
{
    public static class REDACTEDHrDbContextExtensions
    {
        public static void EnsureSeedData(
            this REDACTEDHrDbContext context,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            if (!context.SkillCategories.Any())
            {
                /*REDACTED*/
            }

            if (!context.Skills.Any())
            {
                context.Skills.AddRange(
                    new Skill
                    {
                        Title = "Ledarskap generellt",
                        Description = "Förmågan att få andra att lyckas, utvecklas och trivas.",
                        UrlSegment = "ledarskap-generellt",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "ledarskap"),
                    },
                    new Skill
                    {
                        Title = "Boka och träffa kunder (Nya & gamla)",
                        UrlSegment = "boka-och-traffa-kunder",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "affarsagarskap"),
                    },
                    new Skill
                    {
                        Title = "Identifiera affärer",
                        UrlSegment = "identifiera-affarer",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "affarsagarskap"),
                    },
                    new Skill
                    {
                        Title = "Driva processen fram till affär",
                        UrlSegment = "diva-processen-fram-till-affar",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "affarsagarskap"),
                    },
                    new Skill
                    {
                        Title = "Underhålla affärsrelationer",
                        UrlSegment = "underhalla-affarsrelationer",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "affarsagarskap"),
                    },
                    new Skill
                    {
                        Title = "Följa upp kundnöjdhet",
                        UrlSegment = "folja-upp-kundnojdhet",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "affarsagarskap"),
                    },
                    new Skill
                    {
                        Title = "C#",
                        UrlSegment = "c-sharp",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "dotnet"),
                    },
                    new Skill
                    {
                        Title = "VB",
                        UrlSegment = "vb",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "dotnet"),
                    },
                    new Skill
                    {
                        Title = "MVC",
                        UrlSegment = "mvc",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "dotnet"),
                    },
                    new Skill
                    {
                        Title = "Web API",
                        UrlSegment = "web-api",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "dotnet"),
                    },
                    new Skill
                    {
                        Title = "Entity Framework",
                        UrlSegment = "entity-framework",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "dotnet"),
                    },
                    new Skill
                    {
                        Title = "Powershell",
                        UrlSegment = "powershell",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "dotnet"),
                    },
                    new Skill
                    {
                        Title = ".NET Core",
                        UrlSegment = "dotnet-core",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "dotnet"),
                    },
                    new Skill
                    {
                        Title = "Java",
                        UrlSegment = "java",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "java"),
                    },
                    new Skill
                    {
                        Title = "Spring",
                        UrlSegment = "spring",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "java"),
                    },
                    new Skill
                    {
                        Title = "Hibernate",
                        UrlSegment = "hibernate",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "java"),
                    },
                    new Skill
                    {
                        Title = "JSP",
                        UrlSegment = "jsp",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "java"),
                    },
                    new Skill
                    {
                        Title = "Velocity",
                        UrlSegment = "velocity",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "java"),
                    },
                    new Skill
                    {
                        Title = "Maven",
                        UrlSegment = "maven",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "java"),
                    },
                    new Skill
                    {
                        Title = "Html",
                        UrlSegment = "html",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "frontend"),
                    },
                    new Skill
                    {
                        Title = "CSS",
                        UrlSegment = "css",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "frontend"),
                    },
                    new Skill
                    {
                        Title = "JavaScript",
                        UrlSegment = "javascript",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "frontend"),
                    },
                    new Skill
                    {
                        Title = "TypeScript",
                        UrlSegment = "typescript",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "frontend"),
                    },
                    new Skill
                    {
                        Title = "Angular 1",
                        UrlSegment = "angular-1",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "frontend"),
                    },
                    new Skill
                    {
                        Title = "Angular 2",
                        UrlSegment = "angular-2",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "frontend"),
                    },
                    new Skill
                    {
                        Title = "Aurelia",
                        UrlSegment = "aurelia",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "frontend"),
                    },
                    new Skill
                    {
                        Title = "React",
                        UrlSegment = "react",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "frontend"),
                    },
                    new Skill
                    {
                        Title = "Node JS",
                        UrlSegment = "node-js",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "frontend"),
                    },
                    new Skill
                    {
                        Title = "CSS-ramverk (bootstrap, uikit m.m.)",
                        UrlSegment = "css-ramverk",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "frontend"),
                    },
                    new Skill
                    {
                        Title = "Byggtech (gulp, grunt, npm m.m.)",
                        UrlSegment = "byggtech",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "frontend"),
                    },
                    new Skill
                    {
                        Title = "Designöga",
                        UrlSegment = "designoga",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "design-ux"),
                    },
                    new Skill
                    {
                        Title = "Photoshop",
                        UrlSegment = "photoshop",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "design-ux"),
                    },
                    new Skill
                    {
                        Title = "Illustrator",
                        UrlSegment = "illustrator",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "design-ux"),
                    },
                    new Skill
                    {
                        Title = "Användbarhet",
                        UrlSegment = "anvandbarhet",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "design-ux"),
                    },
                    new Skill
                    {
                        Title = "Polopoly",
                        UrlSegment = "polopoly",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "cms"),
                    },
                    new Skill
                    {
                        Title = "SiteVision",
                        UrlSegment = "sitevision",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "cms"),
                    },
                    new Skill
                    {
                        Title = "Episerver",
                        UrlSegment = "episerver",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "cms"),
                    },
                    new Skill
                    {
                        Title = "WordPress",
                        UrlSegment = "wordpress",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "cms"),
                    },
                    new Skill
                    {
                        Title = "Umbraco",
                        UrlSegment = "umbraco",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "cms"),
                    },
                    new Skill
                    {
                        Title = "iOS (objective-c) utv",
                        UrlSegment = "ios-objective-c-utv",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "app"),
                    },
                    new Skill
                    {
                        Title = "iOS (swift) utv",
                        UrlSegment = "ios-swift-utv",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "app"),
                    },
                    new Skill
                    {
                        Title = "Android utv",
                        UrlSegment = "android-utv",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "app"),
                    },
                    new Skill
                    {
                        Title = "Win phone utv",
                        UrlSegment = "win-phone-utv",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "app"),
                    },
                    new Skill
                    {
                        Title = "Xamarin",
                        UrlSegment = "xamarin",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "app"),
                    },
                    new Skill
                    {
                        Title = "Phonegap",
                        UrlSegment = "phonegap",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "app"),
                    },
                    new Skill
                    {
                        Title = "Titanium Appcelerator",
                        UrlSegment = "titanium-appcelerator",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "app"),
                    },
                    new Skill
                    {
                        Title = "React Native",
                        UrlSegment = "react-native",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "app"),
                    },
                    new Skill
                    {
                        Title = "Win phone ekosystem",
                        UrlSegment = "win-phone-ekosystem",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "app"),
                    },
                    new Skill
                    {
                        Title = "Apple ekosystem",
                        UrlSegment = "apple-ekosystem",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "app"),
                    },
                    new Skill
                    {
                        Title = "Android ekosystem",
                        UrlSegment = "android-ekosystem",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "app"),
                    },
                    new Skill
                    {
                        Title = "PHP",
                        UrlSegment = "php",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "php"),
                    },
                    new Skill
                    {
                        Title = "Laravel",
                        UrlSegment = "laravel",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "php"),
                    },
                    new Skill
                    {
                        Title = "Symphony",
                        UrlSegment = "symphony",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "php"),
                    },
                    new Skill
                    {
                        Title = "Domino",
                        UrlSegment = "domino",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "ibm"),
                    },
                    new Skill
                    {
                        Title = "x-pages",
                        UrlSegment = "x-pages",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "ibm"),
                    },
                    new Skill
                    {
                        Title = "T-SQL",
                        UrlSegment = "t-sql",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "db"),
                    },
                    new Skill
                    {
                        Title = "MySQL",
                        UrlSegment = "mysql",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "db"),
                    },
                    new Skill
                    {
                        Title = "NoSql",
                        UrlSegment = "nosql",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "db"),
                    },
                    new Skill
                    {
                        Title = "Oracle",
                        UrlSegment = "oracle",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "db"),
                    },
                    new Skill
                    {
                        Title = "Git",
                        UrlSegment = "git",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "versionshantering"),
                    },
                    new Skill
                    {
                        Title = "TFS",
                        UrlSegment = "tfs",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "versionshantering"),
                    },
                    new Skill
                    {
                        Title = "Subversion",
                        UrlSegment = "subversion",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "versionshantering"),
                    },
                    new Skill
                    {
                        Title = "CVS",
                        UrlSegment = "cvs",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "versionshantering"),
                    },
                    new Skill
                    {
                        Title = "Azure - admin",
                        UrlSegment = "azure-admin",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "hosting-backend"),
                    },
                    new Skill
                    {
                        Title = "Azure - dev",
                        UrlSegment = "azure-dev",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "hosting-backend"),
                    },
                    new Skill
                    {
                        Title = "IIS",
                        UrlSegment = "iis",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "hosting-backend"),
                    },
                    new Skill
                    {
                        Title = "Tomcat",
                        UrlSegment = "tomcat",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "hosting-backend"),
                    },
                    new Skill
                    {
                        Title = "Apache",
                        UrlSegment = "apache",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "hosting-backend"),
                    },
                    new Skill
                    {
                        Title = "Jetty",
                        UrlSegment = "jetty",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "hosting-backend"),
                    },
                    new Skill
                    {
                        Title = "Node JS",
                        UrlSegment = "node-js",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "hosting-backend"),
                    },
                    new Skill
                    {
                        Title = "Windows server",
                        UrlSegment = "windows-server",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "os"),
                    },
                    new Skill
                    {
                        Title = "Unix",
                        UrlSegment = "unix",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "os"),
                    },
                    new Skill
                    {
                        Title = "Docker",
                        UrlSegment = "docker",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "verktyg"),
                    },
                    new Skill
                    {
                        Title = "Vagrant",
                        UrlSegment = "vagrant",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "verktyg"),
                    },
                    new Skill
                    {
                        Title = "Jira",
                        UrlSegment = "jira",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "verktyg"),
                    },
                    new Skill
                    {
                        Title = "Visio",
                        UrlSegment = "visio",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "verktyg"),
                    },
                    new Skill
                    {
                        Title = "Intellij IDEA",
                        UrlSegment = "intellij-idea",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "verktyg"),
                    },
                    new Skill
                    {
                        Title = "Eclipse",
                        UrlSegment = "eclipse",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "verktyg"),
                    },
                    new Skill
                    {
                        Title = "Visual Studio",
                        UrlSegment = "visual-studio",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "verktyg"),
                    },
                    new Skill
                    {
                        Title = "TFS",
                        UrlSegment = "tfs",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "verktyg"),
                    },
                    new Skill
                    {
                        Title = "REST",
                        UrlSegment = "rest",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "webservices"),
                    },
                    new Skill
                    {
                        Title = "RPC",
                        UrlSegment = "rpc",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "webservices"),
                    },
                    new Skill
                    {
                        Title = "SOAP",
                        UrlSegment = "soap",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "webservices"),
                    },
                    new Skill
                    {
                        Title = "Scrum",
                        UrlSegment = "scrum",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "metodik"),
                    },
                    new Skill
                    {
                        Title = "Agilt generellt",
                        UrlSegment = "agilt-generellt",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "metodik"),
                    },
                    new Skill
                    {
                        Title = "C",
                        UrlSegment = "c",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "ovrigt"),
                    },
                    new Skill
                    {
                        Title = "C++",
                        UrlSegment = "cplusplus",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "ovrigt"),
                    },
                    new Skill
                    {
                        Title = "Durandal",
                        UrlSegment = "durandal",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "ovrigt"),
                    },
                    new Skill
                    {
                        Title = "Phyton",
                        UrlSegment = "phyton",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "ovrigt"),
                    },
                    new Skill
                    {
                        Title = "Scala",
                        UrlSegment = "scala",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "ovrigt"),
                    },
                    new Skill
                    {
                        Title = "XML/XSLT",
                        UrlSegment = "xml-xslt",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "ovrigt"),
                    },
                    new Skill
                    {
                        Title = "JSON",
                        UrlSegment = "json",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "ovrigt"),
                    },
                    new Skill
                    {
                        Title = "SEO",
                        UrlSegment = "seo",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "ovrigt"),
                    },
                    new Skill
                    {
                        Title = "Office 365",
                        UrlSegment = "office 365",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "teknik-omraden"),
                    },
                    new Skill
                    {
                        Title = "Domino",
                        UrlSegment = "domino",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "teknik-omraden"),
                    },
                    new Skill
                    {
                        Title = "Apputveckling",
                        UrlSegment = "apputveckling",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "teknik-omraden"),
                    },
                    new Skill
                    {
                        Title = "Webutveckling",
                        UrlSegment = "webutveckling",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "teknik-omraden"),
                    },
                    new Skill
                    {
                        Title = "Intranät",
                        UrlSegment = "intranat",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "teknik-omraden"),
                    },
                    new Skill
                    {
                        Title = "Dokumenthantering",
                        UrlSegment = "dokumenthantering",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "teknik-omraden"),
                    },
                    new Skill
                    {
                        Title = "Process IT",
                        UrlSegment = "process-it",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "teknik-omraden"),
                    },
                    new Skill
                    {
                        Title = "Projektledning generellt",
                        Description = "Ta ett pojekt hela vägen i mål.",
                        UrlSegment = "projektledning-generellt",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "projektledning"),
                    },
                    new Skill
                    {
                        Title = "Scrum",
                        UrlSegment = "scrum",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "projektledning"),
                    },
                    new Skill
                    {
                        Title = "Kanban",
                        UrlSegment = "kanban",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "projektledning"),
                    },
                    new Skill
                    {
                        Title = "DSDM",
                        UrlSegment = "dsdm",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "projektledning"),
                    },
                    new Skill
                    {
                        Title = "Agilt generellt",
                        UrlSegment = "agilt-generellt",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "projektledning"),
                    },
                    new Skill
                    {
                        Title = "XMPL (Props)",
                        UrlSegment = "xmpl-props",
                        SkillCategory = context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "projektledning"),
                    },
                    new Skill
                    {
                        Title = "ITIL",
                        UrlSegment = "ITIL",
                        SkillCategory =
                            context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "metoder-erfarenhet-av"),
                    },
                    new Skill
                    {
                        Title = "PM3",
                        UrlSegment = "PM3",
                        SkillCategory =
                            context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "metoder-erfarenhet-av"),
                    },
                    new Skill
                    {
                        Title = "Förvaltning av system generellt",
                        Description = "Hantering av fortsatt drift av ett utvecklat system. Förändringar och buggar.",
                        UrlSegment = "Förvaltning av system generellt",
                        SkillCategory =
                            context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "metoder-erfarenhet-av"),
                    },
                    new Skill
                    {
                        Title = "IRM processutveckling",
                        UrlSegment = "IRM processutveckling",
                        SkillCategory =
                            context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "metoder-erfarenhet-av"),
                    },
                    new Skill
                    {
                        Title = "Behovskartläggning (kravfångst)",
                        UrlSegment = "Behovskartläggning (kravfångst)",
                        SkillCategory =
                            context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "metoder-erfarenhet-av"),
                    },
                    new Skill
                    {
                        Title = "Riskanalys",
                        UrlSegment = "Riskanalys",
                        SkillCategory =
                            context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "metoder-erfarenhet-av"),
                    },
                    new Skill
                    {
                        Title = "Processkartläggning",
                        UrlSegment = "Processkartläggning",
                        SkillCategory =
                            context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "metoder-erfarenhet-av"),
                    },
                    new Skill
                    {
                        Title = "Räkna och presentera Business Case",
                        UrlSegment = "Räkna och presentera Business Case",
                        SkillCategory =
                            context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "metoder-erfarenhet-av"),
                    },
                    new Skill
                    {
                        Title = "Workshop ledning/moderator",
                        UrlSegment = "Workshop ledning/moderator",
                        SkillCategory =
                            context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "metoder-erfarenhet-av"),
                    },
                    new Skill
                    {
                        Title = "Offentlig upphandling",
                        UrlSegment = "Offentlig upphandling",
                        SkillCategory =
                            context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "metoder-erfarenhet-av"),
                    },
                    new Skill
                    {
                        Title = "Offertskrivning",
                        UrlSegment = "Offertskrivning",
                        SkillCategory =
                            context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "metoder-erfarenhet-av"),
                    },
                    new Skill
                    {
                        Title = "Presentation skrift/tal",
                        Description = "Skapa och hålla presentation.",
                        UrlSegment = "Presentation skrift/tal",
                        SkillCategory =
                            context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "metoder-erfarenhet-av"),
                    },
                    new Skill
                    {
                        Title = "Ekonomi",
                        Description =
                            "Läsa och förstå ekonomiska rapporter ex. resultaträkning/balansräkning. Ekonomibakgrund.",
                        UrlSegment = "ekonomi",
                        SkillCategory =
                            context.SkillCategories.FirstOrDefault(x => x.UrlSegment == "metoder-erfarenhet-av"),
                    });

                context.SaveChanges();
            }

            // Local data for demo user John Doe
            if (environment.IsDevelopment())
            {
                var userEntity = context.Users.Add(new User
                {
                    Active = true,
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john.doe@redacted.com",
                    UrlSegment = "john-doe",
                    ObjectId = Guid.NewGuid(),
                    Title = "Developer",
                    PersonalIdentityNumber = "19800101-1234",
                    OfficeLocation = "REDACTED",
                    ClothingSize = ViewModels.ClothingSize.L,
                    Allergies = "Nuts",
                    StreetAddress = "Gatan 1",
                    PostalCode = "123 45",
                    City = "Staden",
                    PhoneHome = "070-1234567",
                    PhoneWork = "070-7654321",
                    Cpr = DateTime.Now,
                    HealthCheck = DateTime.Now,
                });

                var salt = $"{Guid.NewGuid()}";
                var service = new EncryptionService();
                context.Wages.Add(new Wage
                {
                    /*REDACTED*/
                });

                context.Children.Add(new Child
                {
                    User = userEntity.Entity,
                    Created = DateTime.Now,
                    Updated = DateTime.Now,
                    Name = "Jane",
                    Birthdate = DateTime.Now,
                });

                context.SaveChanges();

                // Followup question
                var followup = new Followup
                {
                    Title = "Gillar du glass?",
                    Repeat = Repeat.Never,
                    DaysToReminder = 2,
                    Created = DateTime.Now,
                    Updated = DateTime.Now,
                };
                // Add answer alternatives
                followup.Alternatives = new List<FollowupAlternative>
                {
                    new FollowupAlternative
                    {
                        Title = "Nej",
                        Value = 0,
                        TimesToNotification = 1,
                        ManagerCommentIsNeededDaysToNotification = 1,
                    },
                    new FollowupAlternative
                    {
                        Title = "Ja",
                        Value = 1,
                    },
                };

                context.Followups.Add(followup);
                context.SaveChanges();

                // Add followup question to user John Doe
                var followupUser = new FollowupUser
                {
                    UserId = userEntity.Entity.Id,
                    FollowupId = followup.Id,
                };

                context.Add(followupUser);
                context.SaveChanges();

                // Add John Doe's answer
                var answer = new FollowupAnswer
                {
                    UserId = userEntity.Entity.Id,
                    FollowupId = followup.Id,
                    Value = 0,
                    Sent = DateTime.Now.AddDays(-1),
                    Answered = DateTime.Now,
                    Token = Guid.NewGuid(),
                    Created = DateTime.Now,
                    CreatedBy = "seed",
                    Updated = DateTime.Now,
                    ManagerCommentNeededNotificationSent = DateTime.Now.AddDays(-1),
                    ManagerComment = null,
                };

                context.FollowupAnswers.Add(answer);
                context.SaveChanges();
            }
        }

        public static bool AllMigrationsApplied(this REDACTEDHrDbContext context)
        {
            /*REDACTED*/
        }
    }
}
