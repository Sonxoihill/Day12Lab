using Microsoft.AspNetCore.Mvc;
using Lab1.Models;
namespace Lab1.ViewComponents
{
    public class LeftMenuViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var menuItems = new List<MenuItem>()
            {
                new MenuItem { Title = "Danh Sách Sinh Viên", Icon = "fas fa-tachometer-alt", Link = "/Admin/Student/List" },
                new MenuItem { Title = "Thêm Sinh Viên", Icon = "fas fa-plus", Link = "/Admin/Student/Add" }
            };

            return View(menuItems);
        }
    }
}
