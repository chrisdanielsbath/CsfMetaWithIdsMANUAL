/****************************
 * Details.cshtml.cs
 ****************************/
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.LogicalBusinessIndexFields
{
    /// <summary>
    /// Details Model class for the <see cref="RazorModels.LogicalBusinessIndexField" /> entity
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
        /// creates a new instance of the DetailsModel class for the LogicalBusinessIndexField entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public DetailsModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties
        public RazorModels.LogicalBusinessIndexField LogicalBusinessIndexField { get; set; }
        private RazorModels.Index Index { get; set; }

        /// <summary>
        /// The IndexId which partially defines the context for the LogicalBusinessIndexField that is to be viewed
        /// </summary>
        public int? IndexId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = Index?.IndexId;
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
            Index = LogicalBusinessIndexField?.Index;

            Breadcrumb_Model_ModelId = Index?.Entity?.Model?.ModelId;
            Breadcrumb_Model_ValueString = Index?.Entity?.Model?.ValueString;

            Breadcrumb_Entity_EntityId = Index?.Entity?.EntityId;
            Breadcrumb_Entity_ValueString = Index?.Entity?.ValueString;

            Breadcrumb_Index_IndexId = Index?.IndexId;
            Breadcrumb_Index_ValueString = Index?.ValueString;
        }
        public async Task<IActionResult> OnGetAsync(int? logicalBusinessIndexFieldId)
        {
            if (logicalBusinessIndexFieldId == null)
            {
               return NotFound();
            }

            LogicalBusinessIndexField = await _context.LogicalBusinessIndexFields
                .Include(logicalBusinessIndexField => logicalBusinessIndexField.Index)
                .Include(logicalBusinessIndexField => logicalBusinessIndexField.Index.Entity)
                .Include(logicalBusinessIndexField => logicalBusinessIndexField.Index.Entity.Model)
                .Include(logicalBusinessIndexField => logicalBusinessIndexField.Field)
                .Include(logicalBusinessIndexField => logicalBusinessIndexField.Field.Entity)
                .Include(logicalBusinessIndexField => logicalBusinessIndexField.Field.Entity.Model)
                .AsNoTracking()
                .FirstOrDefaultAsync(logicalBusinessIndexField => 
                        (logicalBusinessIndexField.LogicalBusinessIndexFieldId == logicalBusinessIndexFieldId));

            if (LogicalBusinessIndexField == null)
            {
                return NotFound();
            }

            BuildBreadcrumb();
            return Page();
        }

        #endregion
    }
}
