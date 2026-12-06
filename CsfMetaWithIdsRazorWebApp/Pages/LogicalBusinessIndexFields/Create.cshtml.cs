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

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.LogicalBusinessIndexFields
{
    /// <summary>
    /// Create Model class for the <see cref="RazorModels.LogicalBusinessIndexField" /> entity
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
        /// creates a new instance of the CreateModel class for the LogicalBusinessIndexField entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public CreateModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public RazorModels.LogicalBusinessIndexField LogicalBusinessIndexField { get; set; }
        private RazorModels.Index Index { get; set; }
        public SelectList IndexSL { get; private set; }
        public SelectList FieldSL { get; private set; }

        /// <summary>
        /// The ModelId which partially defines the context for the LogicalBusinessIndexField that is to be created
        /// </summary>
        public int? ModelId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = Index?.Entity?.ModelId;
                if (result != null)
                {
                    return result;
                }
                return null;
            }
        }

        /// <summary>
        /// The EntityId which partially defines the context for the LogicalBusinessIndexField that is to be created
        /// </summary>
        public int? EntityId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = Index?.EntityId;
                if (result != null)
                {
                    return result;
                }
                return null;
            }
        }

        /// <summary>
        /// The IndexId which partially defines the context for the LogicalBusinessIndexField that is to be created
        /// </summary>
        public int? IndexId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = LogicalBusinessIndexField?.IndexId;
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

        /// <summary>
        /// A string that identifies the Index within which the LogicalBusinessIndexField is to be created
        /// </summary>
        public string IndexKeyString
        {
            get
            {
                return Index?.PkString;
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
                _context.LogicalBusinessIndexFields.Add(LogicalBusinessIndexField);
                await _context.SaveChangesAsync();
                return RedirectToPage("Index", new { indexId = IndexId });
            }

            await BuildBreadcrumbAsync();
            await BuildDropdownsAsync(true);

            return Page();
        }
        private async Task BuildBreadcrumbAsync()
        {
            if (LogicalBusinessIndexField?.Index != null)
            {
                Index = LogicalBusinessIndexField?.Index;
            }
            else
            {
                Index = await _context.Indexes
                        .Where(index => index.IndexId == IndexId)
                        .Include(index => index.Entity)
                        .Include(index => index.Entity.Model)
                        .FirstOrDefaultAsync();
            }

            Breadcrumb_Model_ModelId = Index?.Entity?.Model?.ModelId;
            Breadcrumb_Model_ValueString = Index?.Entity?.Model?.ValueString;

            Breadcrumb_Entity_EntityId = Index?.Entity?.EntityId;
            Breadcrumb_Entity_ValueString = Index?.Entity?.ValueString;

            Breadcrumb_Index_IndexId = Index?.IndexId;
            Breadcrumb_Index_ValueString = Index?.ValueString;
        }
        private async Task BuildDropdownsAsync(bool isPostback)
        {
            // create basic queries
            IQueryable<RazorModels.Index> indexQuery = _context.Indexes
                    .AsQueryable<RazorModels.Index>();

            IQueryable<RazorModels.Field> fieldQuery = _context.Fields
                    .AsQueryable<RazorModels.Field>();

            // adjust queries to reflect ModelId
            if (!string.IsNullOrWhiteSpace(ModelId.ToString()))
            {
                indexQuery = indexQuery.Where(index => index.Entity.ModelId == ModelId);
                fieldQuery = fieldQuery.Where(field => field.Entity.ModelId == ModelId);
            }
            // adjust queries to reflect EntityId
            if (!string.IsNullOrWhiteSpace(EntityId.ToString()))
            {
                indexQuery = indexQuery.Where(index => index.EntityId == EntityId);
                fieldQuery = fieldQuery.Where(field => field.EntityId == EntityId);
            }
            // adjust queries to reflect IndexId
            if (!string.IsNullOrWhiteSpace(IndexId.ToString()))
            {
                indexQuery = indexQuery.Where(index => index.IndexId == IndexId);
            }

            // setup IndexSL
            if (isPostback)
            {
                IndexSL = new SelectList(
                    await indexQuery.ToListAsync<RazorModels.Index>(),
                    "PkString",
                    "ValueString",
                    LogicalBusinessIndexField.IndexKeyString);
            }
            else
            {
                IndexSL = new SelectList(
                    await indexQuery.ToListAsync<RazorModels.Index>(),
                    "PkString",
                    "ValueString",
                    IndexKeyString); // ensure any Index specified in the querystring is preselected
            }

            // setup FieldSL
            if (isPostback)
            {
                FieldSL = new SelectList(
                    await fieldQuery.ToListAsync<RazorModels.Field>(),
                    "PkString",
                    "ValueString",
                    LogicalBusinessIndexField.FieldKeyString);
            }
            else
            {
                FieldSL = new SelectList(
                    await fieldQuery.ToListAsync<RazorModels.Field>(),
                    "PkString",
                    "ValueString");
            }
        }

        #endregion
    }
}
