using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ThalasemiaBackEnd.Models;
using ThalasemiaBackEnd.Models.Requests;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ThalasemiaBackEnd.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SDChelationActuelleController : Controller
    {
        private readonly Thalassemia2Context _context = new Thalassemia2Context();
        [HttpGet]
        public IActionResult Index()
        {
            var sp = _context.SdchelationActuelles.ToList();
            return Ok(sp);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var sp = await _context.SdchelationActuelles.FirstOrDefaultAsync(m => m.PatientId == id);
            if (sp == null)
            {
                return NotFound();
            }
            return Ok(sp);
        }

        [HttpPost("create2")]
        public Task<ActionResult<SdchelationActuelle>> Create2(SdchelationActuelleVM model)
        {
            // Map the input model to your entity model
            var sp = new SdchelationActuelle
            {
                PatientId = model.PatientId,
                ChelateurId = model.ChelateurId,
                Posologie = model.Posologie,
                Voie = model.Voie,
            };
            _context.SdchelationActuelles.Add(sp);
            _context.SaveChanges();

            // Optionally, you can return the inserted patient data
            return Task.FromResult<ActionResult<SdchelationActuelle>>(Ok());
        }

        [HttpPost("edit/{id}")]
        public async Task<IActionResult> Edit(int id, SdchelationActuelleVM model)
        {
            if (id != model.PatientId)
            {
                return BadRequest("Invalid patient ID");
            }

            // Find the existing patient entity by ID
            var sp = await _context.SdchelationActuelles.FindAsync(id);

            if (sp == null)
            {
                return NotFound("Patient not found");
            }

            // Update the patient entity properties
            sp.ChelateurId = model.ChelateurId;
              sp.Posologie = model.Posologie;
              sp.Voie = model.Voie;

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
