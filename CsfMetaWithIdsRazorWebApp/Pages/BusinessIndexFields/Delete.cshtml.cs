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

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.BusinessIndexFields
{
    /// <summary>
    /// Delete Model class for the <see cref="RazorModels.BusinessIndexField" /> entity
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
        /// creates a new instance of the DeleteModel class for the BusinessIndexField entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public DeleteModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public RazorModels.BusinessIndexField BusinessIndexField { get; set; }
        private RazorModels.Index Index { get; set; }

        /// <summary>
        /// The IndexId which partially defines the context for the BusinessIndexField that is to be deleted
        /// </summary>
        public int? IndexId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = BusinessIndexField?.IndexId;
                if (result != null)
                {
                    return result;
                }
                result = result = Index?.IndexId;
                if (result != null)
                {
                    return result;
                }
                // inspect query string
                string paramValue = Request.Query["indexId"];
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
        public int? Breadcrumb_Entity_EntityId { get; private set; }
        public string Breadcrumb_Entity_ValueString { get; private set; }
        public int? Breadcrumb_Index_IndexId { get; private set; }
        public string Breadcrumb_Index_ValueString { get; private set; }

        #endregion

        #region Instance Methods
        private void BuildBreadcrumb()
        {
            Index = BusinessIndexField?.Index;

            Breadcrumb_Model_ModelId = Index?.Entity?.Model?.ModelId;
            Breadcrumb_Model_ValueString = Index?.Entity?.Model?.ValueString;

            Breadcrumb_Entity_EntityId = Index?.Entity?.EntityId;
            Breadcrumb_Entity_ValueString = Index?.Entity?.ValueString;

            Breadcrumb_Index_IndexId = Index?.IndexId;
            Breadcrumb_Index_ValueString = Index?.ValueString;
        }
        public async Task<IActionResult> OnGetAsync(int? businessIndexFieldId)
        {
            if (businessIndexFieldId == null)
            {
               return NotFound();
            }

            BusinessIndexField = await _context.BusinessIndexFields
                .Include(businessIndexField => businessIndexField.Index)
                .Include(businessIndexField => businessIndexField.Index.Entity)
                .Include(businessIndexField => businessIndexField.Index.Entity.Model)
                .Include(businessIndexField => businessIndexField.Field)
                .Include(businessIndexField => businessIndexField.Field.Entity)
                .Include(businessIndexField => businessIndexField.Field.Entity.Model)
                .AsNoTracking()
                .FirstOrDefaultAsync(businessIndexField => 
                        (businessIndexField.BusinessIndexFieldId == businessIndexFieldId));

            if (BusinessIndexField == null)
            {
                return NotFound();
            }

            BuildBreadcrumb();
            return Page();
        }
        public async Task<IActionResult> OnPostAsync(int? businessIndexFieldId)
        {
            if (businessIndexFieldId == null)
            {
               return NotFound();
            }

            BusinessIndexField = await _context.BusinessIndexFields.FindAsync(businessIndexFieldId);

            if (BusinessIndexField != null)
            {
                _context.BusinessIndexFields.Remove(BusinessIndexField);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index", new { indexId = IndexId });
        }

        #endregion
    }
}
