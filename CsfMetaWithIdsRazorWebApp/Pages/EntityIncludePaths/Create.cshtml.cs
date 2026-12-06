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

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.EntityIncludePaths
{
    /// <summary>
    /// Create Model class for the <see cref="RazorModels.EntityIncludePath" /> entity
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
        /// creates a new instance of the CreateModel class for the EntityIncludePath entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public CreateModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public RazorModels.EntityIncludePath EntityIncludePath { get; set; }
        private RazorModels.Entity Entity { get; set; }
        public SelectList EntitySL { get; private set; }

        /// <summary>
        /// The ModelId which partially defines the context for the EntityIncludePath that is to be created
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
                return null;
            }
        }

        /// <summary>
        /// The EntityId which partially defines the context for the EntityIncludePath that is to be created
        /// </summary>
        public int? EntityId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = EntityIncludePath?.EntityId;
                if (result != null)
                {
                    return result;
                }
                result = result = Entity?.EntityId;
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

        /// <summary>
        /// A string that identifies the Entity within which the EntityIncludePath is to be created
        /// </summary>
        public string EntityKeyString
        {
            get
            {
                return Entity?.PkString;
            }
        }
        public int? Breadcrumb_Model_ModelId { get; private set; }
        public string Breadcrumb_Model_ValueString { get; private set; }
        public int? Breadcrumb_Entity_EntityId { get; private set; }
        public string Breadcrumb_Entity_ValueString { get; private set; }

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
                _context.EntityIncludePaths.Add(EntityIncludePath);
                await _context.SaveChangesAsync();
                return RedirectToPage("Index", new { entityId = EntityId });
            }

            await BuildBreadcrumbAsync();
            await BuildDropdownsAsync(true);

            return Page();
        }
        private async Task BuildBreadcrumbAsync()
        {
            if (EntityIncludePath?.Entity != null)
            {
                Entity = EntityIncludePath?.Entity;
            }
            else
            {
                Entity = await _context.Entities
                        .Where(entity => entity.EntityId == EntityId)
                        .Include(entity => entity.Model)
                        .FirstOrDefaultAsync();
            }

            Breadcrumb_Model_ModelId = Entity?.Model?.ModelId;
            Breadcrumb_Model_ValueString = Entity?.Model?.ValueString;

            Breadcrumb_Entity_EntityId = Entity?.EntityId;
            Breadcrumb_Entity_ValueString = Entity?.ValueString;
        }
        private async Task BuildDropdownsAsync(bool isPostback)
        {
            // create basic queries
            IQueryable<RazorModels.Entity> entityQuery = _context.Entities
                    .AsQueryable<RazorModels.Entity>();

            // adjust queries to reflect ModelId
            if (!string.IsNullOrWhiteSpace(ModelId.ToString()))
            {
                entityQuery = entityQuery.Where(entity => entity.ModelId == ModelId);
            }
            // adjust queries to reflect EntityId
            if (!string.IsNullOrWhiteSpace(EntityId.ToString()))
            {
                entityQuery = entityQuery.Where(entity => entity.EntityId == EntityId);
            }

            // setup EntitySL
            if (isPostback)
            {
                EntitySL = new SelectList(
                    await entityQuery.ToListAsync<RazorModels.Entity>(),
                    "PkString",
                    "ValueString",
                    EntityIncludePath.EntityKeyString);
            }
            else
            {
                EntitySL = new SelectList(
                    await entityQuery.ToListAsync<RazorModels.Entity>(),
                    "PkString",
                    "ValueString",
                    EntityKeyString); // ensure any Entity specified in the querystring is preselected
            }
        }

        #endregion
    }
}
