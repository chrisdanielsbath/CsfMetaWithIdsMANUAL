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
using Microsoft.AspNetCore.Authorization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.SubTypeFieldFamilies
{
    /// <summary>
    /// Create Model class for the <see cref="RazorModels.SubTypeFieldFamily" /> entity
    /// </summary>
    [Authorize]
    public partial class CreateModel
        : PageModel
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private readonly CsfMetaWithIdsDbModelsContext _context;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the CreateModel class for the SubTypeFieldFamily entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public CreateModel(CsfMetaWithIdsDbModelsContext context)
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
        /// The ModelId which partially defines the context for the SubTypeFieldFamily that is to be created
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
        /// The EntityId which partially defines the context for the SubTypeFieldFamily that is to be created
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
        /// The SubTypeId which partially defines the context for the SubTypeFieldFamily that is to be created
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

        /// <summary>
        /// A string that identifies the SubType within which the SubTypeFieldFamily is to be created
        /// </summary>
        public string SubTypeKeyString
        {
            get
            {
                return SubType?.PkString;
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
        public async Task<IActionResult> OnGetAsync()
        {
            await BuildBreadcrumbAsync();
            await BuildDropdownsAsync(false);

            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                _context.SubTypeFieldFamilies.Add(SubTypeFieldFamily);
                await _context.SaveChangesAsync();
                return RedirectToPage("Index", new { subTypeId = SubTypeId });
            }

            await BuildBreadcrumbAsync();
            await BuildDropdownsAsync(true);

            return Page();
        }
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
        private async Task BuildDropdownsAsync(bool isPostback)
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
            if (isPostback)
            {
                SubTypeSL = new SelectList(
                    await subTypeQuery.ToListAsync<RazorModels.SubType>(),
                    "PkString",
                    "ValueString",
                    SubTypeFieldFamily.SubTypeKeyString);
            }
            else
            {
                SubTypeSL = new SelectList(
                    await subTypeQuery.ToListAsync<RazorModels.SubType>(),
                    "PkString",
                    "ValueString",
                    SubTypeKeyString); // ensure any SubType specified in the querystring is preselected
            }

            // setup FieldFamilySL
            if (isPostback)
            {
                FieldFamilySL = new SelectList(
                    await fieldFamilyQuery.ToListAsync<RazorModels.FieldFamily>(),
                    "PkString",
                    "ValueString",
                    SubTypeFieldFamily.FieldFamilyKeyString);
            }
            else
            {
                FieldFamilySL = new SelectList(
                    await fieldFamilyQuery.ToListAsync<RazorModels.FieldFamily>(),
                    "PkString",
                    "ValueString");
            }
        }

        #endregion
    }
}
