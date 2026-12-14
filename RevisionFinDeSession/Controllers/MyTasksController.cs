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
            //4. Inclure les projets associés pour éviter les requêtes supplémentaires!!!
            var myTasks = await _context.MyTasks
                .Include(t => t.Project)
                .ToListAsync();
            return View(myTasks);
        }

        // GET: Taches/Create
        public IActionResult Create()
        {
            //1.Utiliser le ViewBag pour passer la liste des projets à la vue Create
            ViewBag.Projects = new SelectList(_context.Projects, "Id", "Name");
            return View();
        }

        // POST: Taches/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MyTask tache)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tache);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            //2.Encore le VierwBag pour la liste des projets si le modèle est valide
            ViewBag.Projects = new SelectList(_context.Projects, "Id", "Name", tache.ProjectId);
            return View(tache);
        }

        private bool TacheExists(int id)
        {
            return _context.MyTasks.Any(e => e.Id == id);
        }

        // TODO: Ajouter une méthode Complete pour marquer une tâche comme complétée et retourner un JsonResult
        public async Task<IActionResult> Complete(int id)
        {
            var tache = await _context.MyTasks.FindAsync(id);

            if (tache == null)
            {
                return NotFound();
            }

            tache.CompletionDate = DateTime.Today;

            await _context.SaveChangesAsync();

            return Json(tache.CompletionDate);
        }

        // TODO: Ajouter une méthode Delete pour supprimer une tâche
        public async Task<IActionResult> Delete(int id)
        {
            var tache = await _context.MyTasks.FindAsync(id);

            if (tache == null)
            {
                return NotFound();
            }

            _context.Remove(tache);

            await _context.SaveChangesAsync();

            return Ok();
        }



    }
}
