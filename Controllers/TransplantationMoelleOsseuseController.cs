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
    public class TransplantationMoelleOsseuseController : Controller
    {
        private readonly Thalassemia2Context _context = new Thalassemia2Context();
        [HttpGet]
        public IActionResult Index()
        {
            var tr = _context.TransplantationMoelleOsseuses.ToList();
            return Ok(tr);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var tr = await _context.TransplantationMoelleOsseuses.FirstOrDefaultAsync(m => m.PatientId == id);
            if (tr == null)
            {
                return NotFound();
            }
            return Ok(tr);
        }


        [HttpPost("create2")]
        public Task<ActionResult<TransplantationMoelleOsseuse>> Create2(TransplantationMoelleOsseuseVM model)
        {
            // Map the input model to your entity model
            var sp = new TransplantationMoelleOsseuse
            {
                PatientId = model.PatientId,
                TypageHla = model.TypageHla,
                TypageHladate = model.TypageHladate,
                DonneurIntraFamilialeHla = model.DonneurIntraFamilialeHla  ,
                MembreFamilleNonTeste = model.MembreFamilleNonTeste ,
                MembreFamilleNonTesteSpecification = model.MembreFamilleNonTesteSpecification ,
                Gmo = model.Gmo ,
                Gmodate = model.Gmodate ,
                GuerisonApresGmo = model.GuerisonApresGmo ,

            };
            _context.TransplantationMoelleOsseuses.Add(sp);
            _context.SaveChanges();

            // Optionally, you can return the inserted patient data
            return Task.FromResult<ActionResult<TransplantationMoelleOsseuse>>(Ok());
        }

        [HttpPost("edit/{id}")]
        public async Task<IActionResult> Edit(int id, TransplantationMoelleOsseuseVM model)
        {
            if (id != model.PatientId)
            {
                return BadRequest("Invalid patient ID");
            }

            // Find the existing patient entity by ID
            var sp = await _context.TransplantationMoelleOsseuses.FindAsync(id);

            if (sp == null)
            {
                return NotFound("Patient not found");
            }

            // Update the patient entity properties
            sp.TypageHla = model.TypageHla;
            sp.TypageHladate = model.TypageHladate;
            sp.DonneurIntraFamilialeHla = model.DonneurIntraFamilialeHla;
            sp.MembreFamilleNonTeste = model.MembreFamilleNonTeste;
            sp.MembreFamilleNonTesteSpecification = model.MembreFamilleNonTesteSpecification;
            sp.Gmo = model.Gmo;
            sp.Gmodate = model.Gmodate;
            sp.GuerisonApresGmo = model.GuerisonApresGmo;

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
