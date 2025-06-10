using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ThalasemiaBackEnd.Models;
using ThalasemiaBackEnd.Models.Requests;



namespace ThalasemiaBackEnd.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ChelationDouzeMoisController : Controller
    {
        private readonly Thalassemia2Context _context = new Thalassemia2Context();
        [HttpGet]
        public IActionResult Index()
        {
            var chm = _context.ChelationDouzeMois.ToList();
            return Ok(chm);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var chm = await _context.ChelationDouzeMois.FirstOrDefaultAsync(m => m.PatientId == id);
            if (chm == null)
            {
                return NotFound();
            }
            return Ok(chm);
        }

        [HttpPost("create2")]
        public Task<ActionResult<ChelationDouzeMoi>> Create2(ChelationDouzeMoiVM model)
        {
            // Map the input model to your entity model
            var chm = new ChelationDouzeMoi
            {
                PatientId = model.PatientId,
                ChelateurId = model.ChelateurId,
                Posologie = model.Posologie,
                Depuis = model.Depuis,
                Voie = model.Voie,
                Observance = model.Observance,

            };
            _context.ChelationDouzeMois.Add(chm);
            _context.SaveChanges();

            // Optionally, you can return the inserted patient data
            return Task.FromResult<ActionResult<ChelationDouzeMoi>>(Ok());
        }

        [HttpPost("edit/{id}")]
        public async Task<IActionResult> Edit(int id, ChelationDouzeMoiVM model)
        {
            if (id != model.PatientId)
            {
                return BadRequest("Invalid patient ID");
            }

            // Find the existing patient entity by ID
            var chm = await _context.ChelationDouzeMois.FindAsync(id);

            if (chm == null)
            {
                return NotFound("Patient not found");
            }

            // Update the patient entity properties
            chm.ChelateurId = model.ChelateurId;
            chm.Posologie = model.Posologie;
            chm.Depuis = model.Depuis;
            chm.Voie = model.Voie;
            chm.Observance = model.Observance;

            // Save changes to the database
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PatientExists(id))
                {
                    return NotFound("Patient not found");
                }
                else
                {
                    throw; // Handle other exceptions as needed
                }
            }

            return Ok(); // Or return an appropriate response indicating success   
        }

        IActionResult NotFound(string v)
        {
            throw new NotImplementedException();
        }

        // Helper method to check if a patient exists by ID
        private bool PatientExists(int id)
        {
            return _context.Patients.Any(e => e.PatientId == id);
        }
    }
}
