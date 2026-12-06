/****************************
 * Index.cshtml.cs
 ****************************/
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.LogicalIndexFields
{
    /// <summary>
    /// Index Model class for the <see cref="RazorModels.LogicalIndexField" /> entity
    /// </summary>
    [Authorize]
    public partial class IndexModel
        : PageModel
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private readonly CsfMetaWithIdsDbModelsContext _context;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the IndexModel class for the LogicalIndexField entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public IndexModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties
        public IList<RazorModels.LogicalIndexField> LogicalIndexFields { get; set; }
        private RazorModels.Index Index { get; set; }

        /// <summary>
        /// The IndexId which partially defines the context for the LogicalIndexFields that are to be listed
        /// </summary>
        public int? IndexId
        {
            get
            {
                int? result;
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
        private async Task BuildBreadcrumbAsync()
        {
            Index = await _context.Indexes
                    .Where(index => index.IndexId == IndexId)
                    .Include(index => index.Entity)
                    .Include(index => index.Entity.Model)
                    .FirstOrDefaultAsync();

            Breadcrumb_Model_ModelId = Index?.Entity?.Model?.ModelId;
            Breadcrumb_Model_ValueString = Index?.Entity?.Model?.ValueString;

            Breadcrumb_Entity_EntityId = Index?.Entity?.EntityId;
            Breadcrumb_Entity_ValueString = Index?.Entity?.ValueString;

            Breadcrumb_Index_IndexId = Index?.IndexId;
            Breadcrumb_Index_ValueString = Index?.ValueString;
        }
        public async Task OnGetAsync()
        {
            await BuildBreadcrumbAsync();

            IQueryable<RazorModels.LogicalIndexField> logicalIndexFieldQuery = _context.LogicalIndexFields.AsQueryable<RazorModels.LogicalIndexField>();

            if (!string.IsNullOrWhiteSpace(IndexId.ToString()))
            {
                logicalIndexFieldQuery = logicalIndexFieldQuery.Where(logicalIndexField => logicalIndexField.IndexId == IndexId);
            }

            LogicalIndexFields = await logicalIndexFieldQuery
                .Include(logicalIndexField => logicalIndexField.Index)
                .Include(logicalIndexField => logicalIndexField.Index.Entity)
                .Include(logicalIndexField => logicalIndexField.Index.Entity.Model)
                .Include(logicalIndexField => logicalIndexField.Field)
                .Include(logicalIndexField => logicalIndexField.Field.Entity)
                .Include(logicalIndexField => logicalIndexField.Field.Entity.Model)
                .AsNoTracking()
                .ToListAsync();
        }

        #endregion
    }
}
