/****************************
 * Delete.cshtml.cs
 ****************************/
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.Relationships
{
    /// <summary>
    /// Delete Model class for the <see cref="RazorModels.Relationship" /> entity
    /// </summary>
    [Authorize]
    public partial class DeleteModel
        : PageModel
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private readonly CsfMetaWithIdsDbModelsContext _context;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the DeleteModel class for the Relationship entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public DeleteModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties

        [BindProperty]
        public RazorModels.Relationship Relationship { get; set; }
        private RazorModels.Model Model { get; set; }

        /// <summary>
        /// The ModelId which partially defines the context for the Relationship that is to be deleted
        /// </summary>
        public int? ModelId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = Relationship?.ModelId;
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
        private void BuildBreadcrumb()
        {
            Model = Relationship?.Model;

            Breadcrumb_Model_ModelId = Model?.ModelId;
            Breadcrumb_Model_ValueString = Model?.ValueString;
        }
        public async Task<IActionResult> OnGetAsync(int? relationshipId)
        {
            if (relationshipId == null)
            {
               return NotFound();
            }

            Relationship = await _context.Relationships
                .Include(relationship => relationship.Model)
                .Include(relationship => relationship.ChildEntity)
                .Include(relationship => relationship.ChildEntity.Model)
                .Include(relationship => relationship.ParentEntity)
                .Include(relationship => relationship.ParentEntity.Model)
                .Include(relationship => relationship.ParentIndex)
                .Include(relationship => relationship.ParentIndex.Entity)
                .Include(relationship => relationship.ParentIndex.Entity.Model)
                .Include(relationship => relationship.ChildFieldFamily)
                .Include(relationship => relationship.ChildFieldFamily.Entity)
                .Include(relationship => relationship.ChildFieldFamily.Entity.Model)
                .Include(relationship => relationship.ParentFieldFamily)
                .Include(relationship => relationship.ParentFieldFamily.Entity)
                .Include(relationship => relationship.ParentFieldFamily.Entity.Model)
                .AsNoTracking()
                .FirstOrDefaultAsync(relationship => 
                        (relationship.RelationshipId == relationshipId));

            if (Relationship == null)
            {
                return NotFound();
            }

            BuildBreadcrumb();
            return Page();
        }
        public async Task<IActionResult> OnPostAsync(int? relationshipId)
        {
            if (relationshipId == null)
            {
               return NotFound();
            }

            Relationship = await _context.Relationships.FindAsync(relationshipId);

            if (Relationship != null)
            {
                _context.Relationships.Remove(Relationship);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index", new { modelId = ModelId });
        }

        #endregion
    }
}
