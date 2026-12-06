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

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.SubTypeFieldFamilies
{
    /// <summary>
    /// Details Model class for the <see cref="RazorModels.SubTypeFieldFamily" /> entity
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
        /// creates a new instance of the DetailsModel class for the SubTypeFieldFamily entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public DetailsModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties
        public RazorModels.SubTypeFieldFamily SubTypeFieldFamily { get; set; }
        private RazorModels.SubType SubType { get; set; }

        /// <summary>
        /// The SubTypeId which partially defines the context for the SubTypeFieldFamily that is to be viewed
        /// </summary>
        public int? SubTypeId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = SubType?.SubTypeId;
                if (result != null)
                {
                    return result;
                }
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
        private void BuildBreadcrumb()
        {
            SubType = SubTypeFieldFamily?.SubType;

            Breadcrumb_Model_ModelId = SubType?.Entity?.Model?.ModelId;
            Breadcrumb_Model_ValueString = SubType?.Entity?.Model?.ValueString;

            Breadcrumb_Entity_EntityId = SubType?.Entity?.EntityId;
            Breadcrumb_Entity_ValueString = SubType?.Entity?.ValueString;

            Breadcrumb_SubType_SubTypeId = SubType?.SubTypeId;
            Breadcrumb_SubType_ValueString = SubType?.ValueString;
        }
        public async Task<IActionResult> OnGetAsync(int? subTypeFieldFamilyId)
        {
            if (subTypeFieldFamilyId == null)
            {
               return NotFound();
            }

            SubTypeFieldFamily = await _context.SubTypeFieldFamilies
                .Include(subTypeFieldFamily => subTypeFieldFamily.SubType)
                .Include(subTypeFieldFamily => subTypeFieldFamily.SubType.Entity)
                .Include(subTypeFieldFamily => subTypeFieldFamily.SubType.Entity.Model)
                .Include(subTypeFieldFamily => subTypeFieldFamily.FieldFamily)
                .Include(subTypeFieldFamily => subTypeFieldFamily.FieldFamily.Entity)
                .Include(subTypeFieldFamily => subTypeFieldFamily.FieldFamily.Entity.Model)
                .AsNoTracking()
                .FirstOrDefaultAsync(subTypeFieldFamily => 
                        (subTypeFieldFamily.SubTypeFieldFamilyId == subTypeFieldFamilyId));

            if (SubTypeFieldFamily == null)
            {
                return NotFound();
            }

            BuildBreadcrumb();
            return Page();
        }

        #endregion
    }
}
