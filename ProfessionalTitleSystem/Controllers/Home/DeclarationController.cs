using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ProfessionalTitleSystem.Data;
using ProfessionalTitleSystem.Models;
using System.Collections;

namespace ProfessionalTitleSystem.Controllers.Home
{
    public class DeclarationController : Controller
    {
        //数据库
        private readonly SqlServerDbContext _context;

        public DeclarationController(SqlServerDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            //其它数据
            var user = await _context.UserLists.FirstOrDefaultAsync(u => u.UserId.ToString() == User.FindFirst("UserId").Value);
            var business = await _context.BusinessDepts.Where(b => b.BusinessId == user.BusinessDeptId).Select(b => b.BusinessName).FirstAsync();
            var poster = await _context.Posters.Where(p => p.PosterId == user.PosterId).Select(p => p.PosterName).FirstAsync();
            var otherPoster = _context.Posters.Where(p => p.PosterId == user.OtherPosterId).Select(p => p.PosterName).FirstOrDefault() ?? "无";
            var school = await _context.SchoolInfos.Where(s => s.SchoolId == user.SchoolId).Select(s => s.SchoolName).FirstAsync();
            var department = await _context.Departments.Where(d => d.DeptId == user.DeptId).Select(d => d.DeptName).FirstAsync();
            var level = await _context.TitleLevels.Where(t => t.LevelId == user.LevelId).Select(t => t.LevelName).FirstAsync();
            Hashtable map = new Hashtable {
                {"Business",business },
                {"Poster",poster },
                {"OtherPoster",otherPoster },
                {"School",school },
                {"Department",department },
                {"Level",level }
            };
            ViewData["Map"] = map;

            //拟申报职称
            FormattableString sql = $"SELECT * FROM titlelevels where postertype=(select postertype from poster where posterid={user.PosterId}) and levelorder>(select levelorder from titlelevels where levelid={user.LevelId})";
            var levelList = await _context.Database.SqlQuery<TitleLevel>(sql).ToListAsync();
            var levelListOptions = new List<SelectListItem>();
            int? selectedValue = -1;
            if (levelList != null && levelList.Count > 0)
            {
                foreach (var value in levelList)
                {
                    SelectListItem item = new SelectListItem { Value = value.LevelId.ToString(), Text = value.LevelName };
                    levelListOptions.Add(item);
                }
                selectedValue = user.LevelId;
            }
            else
            {
                SelectListItem item = new SelectListItem { Value = "-1", Text = "已最高" };
                levelListOptions.Add(item);
            }
            ViewData["LevelList"] = new SelectList(levelListOptions, "Value", "Text", selectedValue); // 选中值

            //工匠职称列表
            var craftsmans = await _context.CraftsmanTitles.ToListAsync();
            var craftsmansOptions = new List<SelectListItem>();
            craftsmansOptions.Add(new SelectListItem { Value = "-1", Text = "无" });
            foreach (var craftsman in craftsmans)
            {
                SelectListItem item = new SelectListItem { Value = craftsman.CraftsmanId.ToString(), Text = craftsman.CraftsmanName };
                craftsmansOptions.Add(item);
            }
            ViewData["CraftsmanList"] = new SelectList(craftsmansOptions, "Value", "Text", user.CraftsmanId); // 选中值

            //学习经历
            var eduLists = await _context.EducationLists.Where(e => e.UserId == user.UserId).ToListAsync();
            ViewData["EduList"] = JsonConvert.SerializeObject(eduLists);

            //工作经历
            var workLists = await _context.WorkLists.Where(w => w.UserId == user.UserId).ToListAsync();
            ViewData["WorkList"] = JsonConvert.SerializeObject(eduLists);

            //职教经历

            //承担课程

            //带教管理

            //年度学评

            //年均教量

            //技能测试

            //改革报告

            //实训开展

            //公开讲座

            //论文期刊

            //项目研发

            //软著专利

            //荣誉情况

            //其他证明


            return View(user);
        }


    }
}
