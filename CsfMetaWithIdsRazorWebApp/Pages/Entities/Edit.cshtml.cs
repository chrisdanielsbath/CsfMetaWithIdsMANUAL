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
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums;
using Microsoft.AspNetCore.Authorization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.Entities
{
    /// <summary>
    /// Edit Model class for the <see cref="RazorModels.Entity" /> entity
    /// </summary>
    [Authorize]
    public partial class EditModel
        : PageModel
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private readonly CsfMetaWithIdsDbModelsContext _context;

        // the enum context from which enumerations will be retrieved
        private readonly EnumContext _enumContext;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the EditModel class for the Entity entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public EditModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
            _enumContext = new EnumContext();
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public RazorModels.Entity Entity { get; set; }
        private RazorModels.Model Model { get; set; }
        public SelectList ModelSL { get; private set; }
        public SelectList IsCollectionItemSL { get; private set; }
        public SelectList IsCreatableSL { get; private set; }
        public SelectList IsUpdatableSL { get; private set; }
        public SelectList IsDeletableSL { get; private set; }

        /// <summary>
        /// The ModelId which partially defines the context for the Entity that is to be edited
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
        private async Task BuildBreadcrumbAsync()
        {
            if (Entity?.Model != null)
            {
                Model = Entity?.Model;
            }
            else
            {
                Model = await _context.Models
                        .Where(model => model.ModelId == ModelId)
                        .FirstOrDefaultAsync();
            }

            Breadcrumb_Model_ModelId = Model?.ModelId;
            Breadcrumb_Model_ValueString = Model?.ValueString;
        }
        public async Task<IActionResult> OnGetAsync(int entityId)
        {
            Entity = await _context.Entities
                .Include(entity => entity.Model)
                .AsNoTracking()
                .FirstOrDefaultAsync(entity => 
                        (entity.EntityId == entityId));

            if (Entity == null)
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
                _context.Entities.Update(Entity);
                await _context.SaveChangesAsync();
                return RedirectToPage("Details", new { entityId = Entity.EntityId });
            }

            await BuildBreadcrumbAsync();
            await BuildDropdownsAsync();

            return Page();
        }
        private async Task BuildDropdownsAsync()
        {
            // create basic queries
            IQueryable<RazorModels.Model> modelQuery = _context.Models
                    .AsQueryable<RazorModels.Model>();

            // adjust queries to reflect ModelId
            if (!string.IsNullOrWhiteSpace(ModelId.ToString()))
            {
                modelQuery = modelQuery.Where(model => model.ModelId == ModelId);
            }

            // setup ModelSL
            ModelSL = new SelectList(
                await modelQuery.ToListAsync<RazorModels.Model>(),
                "PkString",
                "ValueString",
                Entity.ModelKeyString);

            // setup IsCollectionItemSL
            IsCollectionItemSL = new SelectList(
                _enumContext.BoolSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Entity.IsCollectionItem);

            // setup IsCreatableSL
            IsCreatableSL = new SelectList(
                _enumContext.BoolSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Entity.IsCreatable);

            // setup IsUpdatableSL
            IsUpdatableSL = new SelectList(
                _enumContext.BoolSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Entity.IsUpdatable);

            // setup IsDeletableSL
            IsDeletableSL = new SelectList(
                _enumContext.BoolSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Entity.IsDeletable);
        }

        #endregion
    }
}
