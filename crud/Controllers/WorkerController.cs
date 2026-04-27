using crud.Data;
using crud.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace crud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkerController : ControllerBase
    {
        private readonly WorkersContext _context;

        public WorkerController(WorkersContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult WorkerList()
        {
            return Ok(_context.Workers.ToList());
        }
        [HttpPost]
        public IActionResult AddWorker(Worker worker)
        {
            _context.Workers.Add(worker);
            _context.SaveChanges();
            return Ok("Worker added successfully!");
        }
        [HttpPut]
        public IActionResult UpdateWorker(Worker worker)
        {
            var existingWorker = _context.Workers.Find(worker.Id);
            if (existingWorker == null)
            {
                return NotFound("Worker not found.");
            }
            existingWorker.Name = worker.Name;
            existingWorker.Salary = worker.Salary;
            existingWorker.Post = worker.Post;
            _context.SaveChanges();
            return Ok("Worker updated successfully!");
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteWorker(int id)
        {
            var worker = _context.Workers.Find(id);
            if (worker == null)
            {
                return NotFound("Worker not found.");
            }
            _context.Workers.Remove(worker);
            _context.SaveChanges();
            return Ok("Worker deleted successfully!");
        }
        [HttpGet("{name}")]
        public IActionResult WorkerFilter(string name)
        {
            //return Ok(_context.Workers.Where(w => w.Name == name));
            return Ok(_context.Workers.Where(w => w.Name.Contains(name)));
        }
    }
}
