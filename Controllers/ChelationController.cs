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
    public class ChelationController : Controller
    {
        private readonly Thalassemia2Context _context = new Thalassemia2Context();
        [HttpGet]
        public IActionResult Index()
        {
            var ch = _context.Chelations.ToList();
            return Ok(ch);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var ch = await _context.Chelations.FirstOrDefaultAsync(m => m.PatientId == id);
            if (ch == null)
            {
                return NotFound();
            }
            return Ok(ch);
        }
        [HttpPost("create2")]
        public Task<ActionResult<Chelation>> Create2(ChelationVM model)
        {
            // Map the input model to your entity model
            var ch = new Chelation
            {
                PatientId = model.PatientId,
                Chelation1 = model.Chelation1 ,
                Age = model.Age ,
                DureeTraitement = model.DureeTraitement ,
                Chelateur12mois = model.Chelateur12mois ,
                Ferritinemie12mois = model .Ferritinemie12mois ,
                Desferal = model .Desferal ,
                Exjade = model .Exjade ,
                Difexa = model .Difexa ,
                Ferriprox = model .Ferriprox ,

            };
            _context.Chelations.Add(ch);
            _context.SaveChanges();

            // Optionally, you can return the inserted patient data
            return Task.FromResult<ActionResult<Chelation>>(Ok());
        }


        [HttpPost("edit/{id}")]
        public async Task<IActionResult> Edit(int id, ChelationVM model)
        {
            if (id != model.PatientId)
            {
                return BadRequest("Invalid patient ID");
            }

            // Find the existing patient entity by ID
            var ch = await _context.Chelations.FindAsync(id);

            if (ch == null)
            {
                return NotFound("Patient not found");
            }

            // Update the patient entity properties
            ch.Chelation1 = model.Chelation1;
            ch.Age = model.Age;
            ch.DureeTraitement = model.DureeTraitement;
            ch.Chelateur12mois = model.Chelateur12mois;
            ch.Ferritinemie12mois = model.Ferritinemie12mois;
            ch.Desferal = model.Desferal;
            ch.Exjade = model.Exjade;
            ch.Difexa = model.Difexa;
            ch.Ferriprox = model.Ferriprox;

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
