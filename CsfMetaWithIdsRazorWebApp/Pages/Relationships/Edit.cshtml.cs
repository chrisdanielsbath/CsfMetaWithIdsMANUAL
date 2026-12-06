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

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.Relationships
{
    /// <summary>
    /// Edit Model class for the <see cref="RazorModels.Relationship" /> entity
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
        /// creates a new instance of the EditModel class for the Relationship entity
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
        public RazorModels.Relationship Relationship { get; set; }
        private RazorModels.Model Model { get; set; }
        public SelectList ModelSL { get; private set; }
        public SelectList ChildEntitySL { get; private set; }
        public SelectList ParentEntitySL { get; private set; }
        public SelectList ParentIndexSL { get; private set; }
        public SelectList ChildFieldFamilySL { get; private set; }
        public SelectList ParentFieldFamilySL { get; private set; }
        public SelectList ConceptualRelationshipTypeSL { get; private set; }
        public SelectList SelectorTypeSL { get; private set; }
        public SelectList RelationshipTypeSL { get; private set; }
        public SelectList IsPropagatingSL { get; private set; }
        public SelectList OutputExplicitXmlCollectionElementSL { get; private set; }

        /// <summary>
        /// The ModelId which partially defines the context for the Relationship that is to be edited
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
        private async Task BuildBreadcrumbAsync()
        {
            if (Relationship?.Model != null)
            {
                Model = Relationship?.Model;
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
        public async Task<IActionResult> OnGetAsync(int relationshipId)
        {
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

            await BuildBreadcrumbAsync();
            await BuildDropdownsAsync();

            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                _context.Relationships.Update(Relationship);
                await _context.SaveChangesAsync();
                return RedirectToPage("Details", new { relationshipId = Relationship.RelationshipId });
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

            IQueryable<RazorModels.Entity> childEntityQuery = _context.Entities
                    .AsQueryable<RazorModels.Entity>();

            IQueryable<RazorModels.Entity> parentEntityQuery = _context.Entities
                    .AsQueryable<RazorModels.Entity>();

            IQueryable<RazorModels.Index> parentIndexQuery = _context.Indexes
                    .AsQueryable<RazorModels.Index>();

            IQueryable<RazorModels.FieldFamily> childFieldFamilyQuery = _context.FieldFamilies
                    .AsQueryable<RazorModels.FieldFamily>();

            IQueryable<RazorModels.FieldFamily> parentFieldFamilyQuery = _context.FieldFamilies
                    .AsQueryable<RazorModels.FieldFamily>();

            // adjust queries to reflect ModelId
            if (!string.IsNullOrWhiteSpace(ModelId.ToString()))
            {
                modelQuery = modelQuery.Where(model => model.ModelId == ModelId);
                childEntityQuery = childEntityQuery.Where(entity => entity.ModelId == ModelId);
                parentEntityQuery = parentEntityQuery.Where(entity => entity.ModelId == ModelId);
                parentIndexQuery = parentIndexQuery.Where(index => index.Entity.ModelId == ModelId);
                childFieldFamilyQuery = childFieldFamilyQuery.Where(fieldFamily => fieldFamily.Entity.ModelId == ModelId);
                parentFieldFamilyQuery = parentFieldFamilyQuery.Where(fieldFamily => fieldFamily.Entity.ModelId == ModelId);
            }

            // setup ModelSL
            ModelSL = new SelectList(
                await modelQuery.ToListAsync<RazorModels.Model>(),
                "PkString",
                "ValueString",
                Relationship.ModelKeyString);

            // setup ChildEntitySL
            ChildEntitySL = new SelectList(
                await childEntityQuery.ToListAsync<RazorModels.Entity>(),
                "PkString",
                "ValueString",
                Relationship.ChildEntityKeyString);

            // setup ParentEntitySL
            ParentEntitySL = new SelectList(
                await parentEntityQuery.ToListAsync<RazorModels.Entity>(),
                "PkString",
                "ValueString",
                Relationship.ParentEntityKeyString);

            // setup ParentIndexSL
            ParentIndexSL = new SelectList(
                await parentIndexQuery.ToListAsync<RazorModels.Index>(),
                "PkString",
                "ValueString",
                Relationship.ParentIndexKeyString);

            // setup ChildFieldFamilySL
            ChildFieldFamilySL = new SelectList(
                await childFieldFamilyQuery.ToListAsync<RazorModels.FieldFamily>(),
                "PkString",
                "ValueString",
                Relationship.ChildFieldFamilyKeyString);

            // setup ParentFieldFamilySL
            ParentFieldFamilySL = new SelectList(
                await parentFieldFamilyQuery.ToListAsync<RazorModels.FieldFamily>(),
                "PkString",
                "ValueString",
                Relationship.ParentFieldFamilyKeyString);

            // setup ConceptualRelationshipTypeSL
            ConceptualRelationshipTypeSL = new SelectList(
                _enumContext.ConceptualRelationshipTypeSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Relationship.ConceptualRelationshipType);

            // setup SelectorTypeSL
            SelectorTypeSL = new SelectList(
                _enumContext.SelectorTypeSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Relationship.SelectorType);

            // setup RelationshipTypeSL
            RelationshipTypeSL = new SelectList(
                _enumContext.RelationshipTypeSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Relationship.RelationshipType);

            // setup IsPropagatingSL
            IsPropagatingSL = new SelectList(
                _enumContext.BoolSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Relationship.IsPropagating);

            // setup OutputExplicitXmlCollectionElementSL
            OutputExplicitXmlCollectionElementSL = new SelectList(
                _enumContext.BoolSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Relationship.OutputExplicitXmlCollectionElement);
        }

        #endregion
    }
}
