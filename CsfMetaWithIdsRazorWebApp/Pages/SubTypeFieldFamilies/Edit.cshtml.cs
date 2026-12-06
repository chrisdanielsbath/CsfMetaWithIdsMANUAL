/****************************
 * Edit.cshtml.cs
 ****************************/
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.SubTypeFieldFamilies
{
    /// <summary>
    /// Edit Model class for the <see cref="RazorModels.SubTypeFieldFamily" /> entity
    /// </summary>
    [Authorize]
    public partial class EditModel
        : PageModel
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private readonly CsfMetaWithIdsDbModelsContext _context;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the EditModel class for the SubTypeFieldFamily entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public EditModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public RazorModels.SubTypeFieldFamily SubTypeFieldFamily { get; set; }
        private RazorModels.SubType SubType { get; set; }
        public SelectList SubTypeSL { get; private set; }
        public SelectList FieldFamilySL { get; private set; }

        /// <summary>
        /// The ModelId which partially defines the context for the SubTypeFieldFamily that is to be edited
        /// </summary>
        public int? ModelId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = SubType?.Entity?.ModelId;
                if (result != null)
                {
                    return result;
                }
                return null;
            }
        }

        /// <summary>
        /// The EntityId which partially defines the context for the SubTypeFieldFamily that is to be edited
        /// </summary>
        public int? EntityId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = SubType?.EntityId;
                if (result != null)
                {
                    return result;
                }
                return null;
            }
        }

        /// <summary>
        /// The SubTypeId which partially defines the context for the SubTypeFieldFamily that is to be edited
        /// </summary>
        public int? SubTypeId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = SubTypeFieldFamily?.SubTypeId;
                if (result != null)
                {
                    return result;
                }
                result = result = SubType?.SubTypeId;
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
        private async Task BuildBreadcrumbAsync()
        {
            if (SubTypeFieldFamily?.SubType != null)
            {
                SubType = SubTypeFieldFamily?.SubType;
            }
            else
            {
                SubType = await _context.SubTypes
                        .Where(subType => subType.SubTypeId == SubTypeId)
                        .Include(subType => subType.Entity)
                        .Include(subType => subType.Entity.Model)
                        .FirstOrDefaultAsync();
            }

            Breadcrumb_Model_ModelId = SubType?.Entity?.Model?.ModelId;
            Breadcrumb_Model_ValueString = SubType?.Entity?.Model?.ValueString;

            Breadcrumb_Entity_EntityId = SubType?.Entity?.EntityId;
            Breadcrumb_Entity_ValueString = SubType?.Entity?.ValueString;

            Breadcrumb_SubType_SubTypeId = SubType?.SubTypeId;
            Breadcrumb_SubType_ValueString = SubType?.ValueString;
        }
        public async Task<IActionResult> OnGetAsync(int subTypeFieldFamilyId)
        {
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

            await BuildBreadcrumbAsync();
            await BuildDropdownsAsync();

            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                _context.SubTypeFieldFamilies.Update(SubTypeFieldFamily);
                await _context.SaveChangesAsync();
                return RedirectToPage("Index", new { subTypeId = SubTypeId });
            }

            await BuildBreadcrumbAsync();
            await BuildDropdownsAsync();

            return Page();
        }
        private async Task BuildDropdownsAsync()
        {
            // create basic queries
            IQueryable<RazorModels.SubType> subTypeQuery = _context.SubTypes
                    .AsQueryable<RazorModels.SubType>();

            IQueryable<RazorModels.FieldFamily> fieldFamilyQuery = _context.FieldFamilies
                    .AsQueryable<RazorModels.FieldFamily>();

            // adjust queries to reflect ModelId
            if (!string.IsNullOrWhiteSpace(ModelId.ToString()))
            {
                subTypeQuery = subTypeQuery.Where(subType => subType.Entity.ModelId == ModelId);
                fieldFamilyQuery = fieldFamilyQuery.Where(fieldFamily => fieldFamily.Entity.ModelId == ModelId);
            }
            // adjust queries to reflect EntityId
            if (!string.IsNullOrWhiteSpace(EntityId.ToString()))
            {
                subTypeQuery = subTypeQuery.Where(subType => subType.EntityId == EntityId);
                fieldFamilyQuery = fieldFamilyQuery.Where(fieldFamily => fieldFamily.EntityId == EntityId);
            }
            // adjust queries to reflect SubTypeId
            if (!string.IsNullOrWhiteSpace(SubTypeId.ToString()))
            {
                subTypeQuery = subTypeQuery.Where(subType => subType.SubTypeId == SubTypeId);
            }

            // setup SubTypeSL
            SubTypeSL = new SelectList(
                await subTypeQuery.ToListAsync<RazorModels.SubType>(),
                "PkString",
                "ValueString",
                SubTypeFieldFamily.SubTypeKeyString);

            // setup FieldFamilySL
            FieldFamilySL = new SelectList(
                await fieldFamilyQuery.ToListAsync<RazorModels.FieldFamily>(),
                "PkString",
                "ValueString",
                SubTypeFieldFamily.FieldFamilyKeyString);
        }

        #endregion
    }
}
