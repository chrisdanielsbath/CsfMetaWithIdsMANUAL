/****************************
 * Details.cshtml.cs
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
    /// Details Model class for the <see cref="RazorModels.Model" /> entity
    /// </summary>
    [Authorize]
    public partial class DetailsModel
        : PageModel
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private readonly CsfMetaWithIdsDbModelsContext _context;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the DetailsModel class for the Model entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public DetailsModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties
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

        #endregion
    }
}
