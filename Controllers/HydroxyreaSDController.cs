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
    public class HydroxyreaSDController : Controller
    {
        private readonly Thalassemia2Context _context = new Thalassemia2Context();
        [HttpGet]
        public IActionResult Index()
        {
            var sp = _context.HydroxyreaSds.ToList();
            return Ok(sp);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var sp = await _context.HydroxyreaSds.FirstOrDefaultAsync(m => m.PatientId == id);
            if (sp == null)
            {
                return NotFound();
            }
            return Ok(sp);
        }

        [HttpPost("create2")]
        public Task<ActionResult<HydroxyreaSd>> Create2(HydroxyreaSdVM model)
        {
            // Map the input model to your entity model
            var sp = new HydroxyreaSd
            {
                PatientId = model.PatientId,
                Hydroxyurea = model.Hydroxyurea,
                Depuis = model.Depuis,
                Indication = model.Indication,
                DoseHydroxyurea = model.DoseHydroxyurea,
                Penicilline = model.Penicilline,
                Pneumo = model.Pneumo,
                DatePneumi = model.DatePneumi,
                Meningocoque = model.Meningocoque,
                Datemeningocoque = model.Datemeningocoque ,
                HaemophilusB = model.HaemophilusB,
                DatehaemophilusB = model.DatehaemophilusB,
                HepatitB = model.HepatitB,
                DatehepatitB = model.DatehepatitB,
                AutresMedicament = model.AutresMedicament,
            };
            _context.HydroxyreaSds.Add(sp);
            _context.SaveChanges();

            // Optionally, you can return the inserted patient data
            return Task.FromResult<ActionResult<HydroxyreaSd>>(Ok());
        }

        [HttpPost("edit/{id}")]
        public async Task<IActionResult> Edit(int id, HydroxyreaSdVM model)
        {
            if (id != model.PatientId)
            {
                return BadRequest("Invalid patient ID");
            }

            // Find the existing patient entity by ID
            var sp = await _context.HydroxyreaSds.FindAsync(id);

            if (sp == null)
            {
                return NotFound("Patient not found");
            }

            // Update the patient entity properties
            sp.Hydroxyurea = model.Hydroxyurea;
            sp.Depuis = model.Depuis;
            sp.Indication = model.Indication;
            sp.DoseHydroxyurea = model.DoseHydroxyurea;
            sp.Penicilline = model.Penicilline;
            sp.Pneumo = model.Pneumo;
            sp.DatePneumi = model.DatePneumi;
            sp.Meningocoque = model.Meningocoque;
            sp.Datemeningocoque = model.Datemeningocoque;
            sp.HaemophilusB = model.HaemophilusB;
            sp.DatehaemophilusB = model.DatehaemophilusB;
            sp.HepatitB = model.HepatitB;
            sp.DatehepatitB = model.DatehepatitB;
            sp.AutresMedicament = model.AutresMedicament;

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
