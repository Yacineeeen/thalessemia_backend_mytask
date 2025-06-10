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
    public class SyndromeDrepanocytairePatientController : Controller
    {
        private readonly Thalassemia2Context _context = new Thalassemia2Context();
       [HttpGet]
       public IActionResult Index()
        {
            var syndromePatients = _context.SyndromeDrepanocytairePatients.ToList();
            return Ok(syndromePatients);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var syndromePatients = await _context.SyndromeDrepanocytairePatients.FirstOrDefaultAsync(m => m.PatienId == id);
            if (syndromePatients == null)
            {
                return NotFound();
            }
            return Ok(syndromePatients);
        }
        [HttpPost("create2")]
        public async Task<ActionResult<Patient>> Create2(SyndromeDrepanocytairePatientVM model)
        {

            // Map the input model to your entity model
            var syndromePatient = new SyndromeDrepanocytairePatient 
            {
                PatienId = model.PatienId,
                SdTypeMaladie = model.SdTypeMaladie,
                SBeta = model.SBeta,
                Preciser = model.Preciser,
            };


            _context.SyndromeDrepanocytairePatients.Add(syndromePatient);
            _context.SaveChanges();
            // Optionally, you can return the inserted patient data
            return Ok();
        }

        [HttpPost("edit/{id}")]
        public async Task<IActionResult> Edit(int id, SyndromeDrepanocytairePatientVM model)
        {
            if (id != model.PatienId)
            {
                return BadRequest("Invalid patient ID");
            }

            // Find the existing patient entity by ID
            var syndromePatient = await _context.SyndromeDrepanocytairePatients.FindAsync(id);

            if (syndromePatient == null)
            {
                return NotFound("Patient not found");
            }

            // Update properties of the existing entity with values from the model
            syndromePatient.SdTypeMaladie = model.SdTypeMaladie;
            syndromePatient.SBeta = model.SBeta;
            syndromePatient.Preciser = model.Preciser;
          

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

            return Ok(); // Or return appropriate response indicating success
        }

        // Helper method to check if a patient exists by ID
        private bool PatientExists(int id)
        {
            return _context.Patients.Any(e => e.PatientId == id);
        }

    }
}
