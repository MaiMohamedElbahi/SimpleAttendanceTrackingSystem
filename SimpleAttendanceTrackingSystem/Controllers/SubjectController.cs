using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SimpleAttendanceTrackingSystem.Repositories.Interface;

namespace SimpleAttendanceTrackingSystem.Controllers
{
    public class SubjectController : Controller
    {
        private readonly ISubjectRepository _subjectRepository;
        public SubjectController(ISubjectRepository subjectRepository)
        {
            _subjectRepository = subjectRepository;
        }
        public IActionResult Index()
        {
            var subjects = _subjectRepository.GetAllSubjects();
            return View(subjects);
        }
        public IActionResult Details(int id)
        {
            var subject = _subjectRepository.GetSubjectById(id);
            if (subject == null)
            {
                return NotFound();
            }
            return View(subject);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Models.Subject subject)
        {
            if (ModelState.IsValid)
            {
                _subjectRepository.AddSubject(subject);
                return RedirectToAction(nameof(Index));
            }
            return View(subject);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _subjectRepository.DeleteSubject(id);
            return RedirectToAction(nameof(Index));

        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Edit(int id)
        {
            var subject = _subjectRepository.GetSubjectById(id);
            if (subject == null)
            {
                return NotFound();
            }
            return View(subject);
        }
        public IActionResult Edit(Models.Subject subject)
        {
            if (ModelState.IsValid)
            {
                _subjectRepository.UpdateSubject(subject);
                return RedirectToAction(nameof(Index));
            }
            return View(subject);
        }
    }
}
