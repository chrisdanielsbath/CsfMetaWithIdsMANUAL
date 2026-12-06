/****************************
 * Delete.cshtml.cs
 ****************************/
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.Entities
{
    /// <summary>
    /// Delete Model class for the <see cref="RazorModels.Entity" /> entity
    /// </summary>
    [Authorize]
    public partial class DeleteModel
        : PageModel
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private readonly CsfMetaWithIdsDbModelsContext _context;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the DeleteModel class for the Entity entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public DeleteModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public RazorModels.Entity Entity { get; set; }
        private RazorModels.Model Model { get; set; }

        /// <summary>
        /// The ModelId which partially defines the context for the Entity that is to be deleted
        /// </summary>
        public int? ModelId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = Entity?.ModelId;
                if (result != null)
                {
                    return result;
                }
                result = result = Model?.ModelId;
                if (result != null)
                {
                    return result;
                }
                // inspect query string
                string paramValue = Request.Query["modelId"];
                result = (string.IsNullOrWhiteSpace(paramValue) ? null : int.Parse(paramValue));
                if (result != null)
                {
                    return result;
                }
                return null;
            }
        }
        public int? Breadcrumb_Model_ModelId { get; private set; }
        public string Breadcrumb_Model_ValueString { get; private set; }

        #endregion

        #region Instance Methods
        private void BuildBreadcrumb()
        {
            Model = Entity?.Model;

            Breadcrumb_Model_ModelId = Model?.ModelId;
            Breadcrumb_Model_ValueString = Model?.ValueString;
        }
        public async Task<IActionResult> OnGetAsync(int? entityId)
        {
            if (entityId == null)
            {
               return NotFound();
            }

            Entity = await _context.Entities
                .Include(entity => entity.Model)
                .AsNoTracking()
                .FirstOrDefaultAsync(entity => 
                        (entity.EntityId == entityId));

            if (Entity == null)
            {
                return NotFound();
            }

            BuildBreadcrumb();
            return Page();
        }
        public async Task<IActionResult> OnPostAsync(int? entityId)
        {
            if (entityId == null)
            {
               return NotFound();
            }

            Entity = await _context.Entities.FindAsync(entityId);

            if (Entity != null)
            {
                _context.Entities.Remove(Entity);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index", new { modelId = ModelId });
        }

        #endregion
    }
}
