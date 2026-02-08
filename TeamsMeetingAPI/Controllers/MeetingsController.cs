using Microsoft.AspNetCore.Mvc;
using TeamsMeetingAPI.Services;

namespace TeamsMeetingAPI.Controllers
{
    public class MeetingsController : Controller
    {
        private readonly TeamsMeetingService _meetingService;

        public MeetingsController(TeamsMeetingService meetingService)
        {
            _meetingService = meetingService;
        }


        public IActionResult MeetingCreated()
        {
            return View();
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(string subject, DateTime start, DateTime end)
        {
            if (string.IsNullOrWhiteSpace(subject))
            {
                ModelState.AddModelError("Subject", "Subject is required");
                return View();
            }

            var createdMeeting = await _meetingService.CreateTeamsMeeting(subject, start, end);

            return View("MeetingCreated", createdMeeting);
        }
    }
}
