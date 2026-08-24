
using GymSystemBLL.BusinessServices.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymSystemPL.Controllers
{

    //BaseUrl/Home/Index
    public class HomeController : Controller
    {
        private readonly IAnaltyicService _analtyicService;

        public HomeController(IAnaltyicService analtyicService)
        {
          _analtyicService = analtyicService;
        }
        //BaseUrl/Home/Index
        public ActionResult Index()
        {
            var data = _analtyicService.GetHomeAnalyticsService();
            return View(data);

        }

   

    }
}
