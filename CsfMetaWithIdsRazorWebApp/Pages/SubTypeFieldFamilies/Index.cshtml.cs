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

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.SubTypeFieldFamilies
{
    /// <summary>
    /// Index Model class for the <see cref="RazorModels.SubTypeFieldFamily" /> entity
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
        /// creates a new instance of the IndexModel class for the SubTypeFieldFamily entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public IndexModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties
        public IList<RazorModels.SubTypeFieldFamily> SubTypeFieldFamilies { get; set; }
        private RazorModels.SubType SubType { get; set; }

        /// <summary>
        /// The SubTypeId which partially defines the context for the SubTypeFieldFamilies that are to be listed
        /// </summary>
        public int? SubTypeId
        {
            get
            {
                int? result;
                // inspect query string
                string paramValue = Request.Query["subTypeId"];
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
        public int? Breadcrumb_SubType_SubTypeId { get; private set; }
        public string Breadcrumb_SubType_ValueString { get; private set; }

        #endregion

        #region Instance Methods
        private async Task BuildBreadcrumbAsync()
        {
            SubType = await _context.SubTypes
                    .Where(subType => subType.SubTypeId == SubTypeId)
                    .Include(subType => subType.Entity)
                    .Include(subType => subType.Entity.Model)
                    .FirstOrDefaultAsync();

            Breadcrumb_Model_ModelId = SubType?.Entity?.Model?.ModelId;
            Breadcrumb_Model_ValueString = SubType?.Entity?.Model?.ValueString;

            Breadcrumb_Entity_EntityId = SubType?.Entity?.EntityId;
            Breadcrumb_Entity_ValueString = SubType?.Entity?.ValueString;

            Breadcrumb_SubType_SubTypeId = SubType?.SubTypeId;
            Breadcrumb_SubType_ValueString = SubType?.ValueString;
        }
        public async Task OnGetAsync()
        {
            await BuildBreadcrumbAsync();

            IQueryable<RazorModels.SubTypeFieldFamily> subTypeFieldFamilyQuery = _context.SubTypeFieldFamilies.AsQueryable<RazorModels.SubTypeFieldFamily>();

            if (!string.IsNullOrWhiteSpace(SubTypeId.ToString()))
            {
                subTypeFieldFamilyQuery = subTypeFieldFamilyQuery.Where(subTypeFieldFamily => subTypeFieldFamily.SubTypeId == SubTypeId);
            }

            SubTypeFieldFamilies = await subTypeFieldFamilyQuery
                .Include(subTypeFieldFamily => subTypeFieldFamily.SubType)
                .Include(subTypeFieldFamily => subTypeFieldFamily.SubType.Entity)
                .Include(subTypeFieldFamily => subTypeFieldFamily.SubType.Entity.Model)
                .Include(subTypeFieldFamily => subTypeFieldFamily.FieldFamily)
                .Include(subTypeFieldFamily => subTypeFieldFamily.FieldFamily.Entity)
                .Include(subTypeFieldFamily => subTypeFieldFamily.FieldFamily.Entity.Model)
                .AsNoTracking()
                .ToListAsync();
        }

        #endregion
    }
}
