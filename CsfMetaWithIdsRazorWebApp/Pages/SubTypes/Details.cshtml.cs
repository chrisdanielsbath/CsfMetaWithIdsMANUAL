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

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.SubTypes
{
    /// <summary>
    /// Details Model class for the <see cref="RazorModels.SubType" /> entity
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
        /// creates a new instance of the DetailsModel class for the SubType entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public DetailsModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties
        public RazorModels.SubType SubType { get; set; }
        private RazorModels.Entity Entity { get; set; }

        /// <summary>
        /// The EntityId which partially defines the context for the SubType that is to be viewed
        /// </summary>
        public int? EntityId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = Entity?.EntityId;
                if (result != null)
                {
                    return result;
                }
                // inspect query string
                string paramValue = Request.Query["entityId"];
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

        #endregion

        #region Instance Methods
        private void BuildBreadcrumb()
        {
            Entity = SubType?.Entity;

            Breadcrumb_Model_ModelId = Entity?.Model?.ModelId;
            Breadcrumb_Model_ValueString = Entity?.Model?.ValueString;

            Breadcrumb_Entity_EntityId = Entity?.EntityId;
            Breadcrumb_Entity_ValueString = Entity?.ValueString;
        }
        public async Task<IActionResult> OnGetAsync(int? subTypeId)
        {
            if (subTypeId == null)
            {
               return NotFound();
            }

            SubType = await _context.SubTypes
                .Include(subType => subType.Entity)
                .Include(subType => subType.Entity.Model)
                .AsNoTracking()
                .FirstOrDefaultAsync(subType => 
                        (subType.SubTypeId == subTypeId));

            if (SubType == null)
            {
                return NotFound();
            }

            BuildBreadcrumb();
            return Page();
        }

        #endregion
    }
}
