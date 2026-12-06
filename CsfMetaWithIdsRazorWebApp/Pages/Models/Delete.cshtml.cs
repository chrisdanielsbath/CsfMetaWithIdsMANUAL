/****************************
 * Delete.cshtml.cs
 ****************************/
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.Models
{
    /// <summary>
    /// Delete Model class for the <see cref="RazorModels.Model" /> entity
    /// </summary>
    [Authorize]
    public partial class DeleteModel
        : PageModel
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private readonly CsfMetaWithIdsDbModelsContext _context;

        // the unit of work from which domain objects will be retrieved
        private readonly ICsfMetaWithIdsDbDomainUnitOfWork _domainUnitOfWork;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the DeleteModel class for the Model entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        /// <param name="domainUnitOfWork">the unit of work from which domain objects will be retrieved</param>
        public DeleteModel(
            CsfMetaWithIdsDbModelsContext context,
            ICsfMetaWithIdsDbDomainUnitOfWork domainUnitOfWork)
        {
            _context = context;
            _domainUnitOfWork = domainUnitOfWork;
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public RazorModels.Model Model { get; set; }

        #endregion

        #region Instance Methods
        public async Task<IActionResult> OnGetAsync(int? modelId)
        {
            if (modelId == null)
            {
               return NotFound();
            }

            Model = await _context.Models
                .AsNoTracking()
                .FirstOrDefaultAsync(model => 
                        (model.ModelId == modelId));

            if (Model == null)
            {
                return NotFound();
            }

            return Page();
        }
        public async Task<IActionResult> OnPostAsync(int? modelId)
        {
            if (modelId == null)
            {
               return NotFound();
            }

            string modelName = (await _context.Models
                .AsNoTracking()
                .FirstOrDefaultAsync(model =>
                        (model.ModelId == modelId)))
                .ModelName;

            Domain.Model domainModel = await _domainUnitOfWork.Models
                .GetByModelNameAsync(modelName);

            if (domainModel != null)
            {
                _domainUnitOfWork.Models.Remove(domainModel);
                await _domainUnitOfWork.SaveChangesAsync();
            }

            return RedirectToPage("./Index", new {  });
        }

        #endregion
    }
}
