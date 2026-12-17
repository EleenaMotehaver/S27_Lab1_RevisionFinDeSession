using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RevisionFinDeSession.Data;
using RevisionFinDeSession.Models;

namespace RevisionFinDeSession.Controllers
{
    public class MyTasksController : Controller
    {
        private readonly RevisionFinDeSessionContext _context;

        public MyTasksController(RevisionFinDeSessionContext context)
        {
            _context = context;
        }

        // GET: Taches
        public async Task<IActionResult> Index()
        {
            var tasks = _context.MyTasks.Include(t => t.Project);
            return View(await tasks.ToListAsync());
        }

        // GET: Taches/Create
        public IActionResult Create()
        {
            ViewBag.ProjectId = new SelectList(_context.Projects, "Id", "Name");
            return View();
        }

        // POST: Taches/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Comments,ProjectId")] MyTask myTask)
        {
            if (ModelState.IsValid)
            {
                _context.Add(myTask);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.ProjectId = new SelectList(_context.Projects, "Id", "Name", myTask.ProjectId);
            return View(myTask);
        }

        private bool TacheExists(int id)
        {
            return _context.MyTasks.Any(e => e.Id == id);
        }

        // TODO: Ajouter une méthode Complete pour marquer une tâche comme complétée et retourner un JsonResult
        [HttpPost]
        public async Task<IActionResult> Complete(int id)
        {
            var task = await _context.MyTasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }

            task.CompletionDate = DateTime.Now;
            await _context.SaveChangesAsync();

            return Json(task.CompletionDate.Value.ToShortDateString());
        }
        // TODO: Ajouter une méthode Delete pour supprimer une tâche
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _context.MyTasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }

            _context.MyTasks.Remove(task);
            await _context.SaveChangesAsync();

            return Ok();
        }

    }
}
