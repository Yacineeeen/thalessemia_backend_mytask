using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ThalasemiaBackEnd.Models;
using ThalasemiaBackEnd.Models.Requests;

namespace ThalasemiaBackEnd.Controllers
{
    public class FacteursRisqueAVCController : Controller
    {
        private readonly Thalassemia2Context _context = new Thalassemia2Context();
        [HttpGet]
        public IActionResult Index()
        {
            var sp = _context.FacteursRisqueAvcs.ToList();
            return Ok(sp);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var sp = await _context.FacteursRisqueAvcs.FirstOrDefaultAsync(m => m.PatientId == id);
            if (sp == null)
            {
                return NotFound();
            }
            return Ok(sp);
        }

        [HttpPost("create2")]
        public Task<ActionResult<FacteursRisqueAvc>> Create2(FacteursRisqueAvcVM model)
        {
            // Map the input model to your entity model
            var sp = new FacteursRisqueAvc
            {
                PatientId = model.PatientId,
                Avcfs = model.Avcfs,
                Atcd = model.Atcd,
                DateAtcd = model.DateAtcd,
                Atcdsta =model.Atcdsta,
                DateSta = model.DateSta,
                Atcdait =model.Atcdait,
                DateAit =model.DateAit,
                Atcdpriapisme =model.Atcdpriapisme,
                DatePriapisme =model.DatePriapisme,    
                DisparitionRapideavant1ans = model.DisparitionRapideavant1ans ,  
                EpisodeAnemie = model.EpisodeAnemie,
                DateEposodeAn = model.DateEposodeAn,
                DimonutionRendement = model.DimonutionRendement ,
                Depuis =model.Depuis,
                HbBase = model.HbBase,
                Gb = model.Gb,
                Pnn = model.Pnn,
                Hbf = model.Hbf,

            };
            _context.FacteursRisqueAvcs.Add(sp);
            _context.SaveChanges();

            // Optionally, you can return the inserted patient data
            return Task.FromResult<ActionResult<FacteursRisqueAvc>>(Ok());
        }


        [HttpPost("edit/{id}")]
        public async Task<IActionResult> Edit(int id, FacteursRisqueAvcVM model)
        {
            if (id != model.PatientId)
            {
                return BadRequest("Invalid patient ID");
            }

            // Find the existing patient entity by ID
            var sp = await _context.FacteursRisqueAvcs.FindAsync(id);

            if (sp == null)
            {
                return NotFound("Patient not found");
            }

            // Update the patient entity properties
            sp.Avcfs = model.Avcfs;
                sp.Atcd = model.Atcd;
              sp.DateAtcd = model.DateAtcd;
              sp.Atcdsta = model.Atcdsta;
             sp.DateSta = model.DateSta;
             sp.Atcdait = model.Atcdait;
             sp.DateAit = model.DateAit;
            sp.Atcdpriapisme = model.Atcdpriapisme;
            sp.DatePriapisme = model.DatePriapisme    ;       
            sp.DisparitionRapideavant1ans = model.DisparitionRapideavant1ans;  ;        
            sp.EpisodeAnemie = model.EpisodeAnemie;
            sp.DateEposodeAn = model.DateEposodeAn;
            sp.DimonutionRendement = model.DimonutionRendement;
             sp.Depuis = model.Depuis;
           sp.HbBase = model.HbBase;
             sp.Gb = model.Gb;
            sp.Pnn = model.Pnn;
sp.Hbf = model.Hbf;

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
