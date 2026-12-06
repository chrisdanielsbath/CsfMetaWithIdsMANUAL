/****************************
 * Create.cshtml.cs
 ****************************/
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums;
using Microsoft.AspNetCore.Authorization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.Models
{
    /// <summary>
    /// Create Model class for the <see cref="RazorModels.Model" /> entity
    /// </summary>
    [Authorize]
    public partial class CreateModel
        : PageModel
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private readonly CsfMetaWithIdsDbModelsContext _context;

        // the enum context from which enumerations will be retrieved
        private readonly EnumContext _enumContext;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the CreateModel class for the Model entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public CreateModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
            _enumContext = new EnumContext();
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public RazorModels.Model Model { get; set; }
        public SelectList ModelPurposeSL { get; private set; }

        #endregion

        #region Instance Methods
        public IActionResult OnGet()
        {
            BuildDropdowns(false);

            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                _context.Models.Add(Model);
                await _context.SaveChangesAsync();
                return RedirectToPage("Details", new { modelId = Model.ModelId });
            }

            BuildDropdowns(true);

            return Page();
        }
        private void BuildDropdowns(bool isPostback)
        {
            // create basic queries

            // setup ModelPurposeSL
            if (isPostback)
            {
                ModelPurposeSL = new SelectList(
                    _enumContext.ModelPurposeSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString",
                    Model.ModelPurpose);
            }
            else
            {
                ModelPurposeSL = new SelectList(
                    _enumContext.ModelPurposeSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString");
            }
        }

        #endregion
    }
}
