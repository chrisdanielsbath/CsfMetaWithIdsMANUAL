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

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.Fields
{
    /// <summary>
    /// Edit Model class for the <see cref="RazorModels.Field" /> entity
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
        /// creates a new instance of the EditModel class for the Field entity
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
        public RazorModels.Field Field { get; set; }
        private RazorModels.Entity Entity { get; set; }
        public SelectList EntitySL { get; private set; }
        public SelectList FieldFamilySL { get; private set; }
        public SelectList FieldUsageSL { get; private set; }
        public SelectList IsNullableSL { get; private set; }
        public SelectList IsIdentitySL { get; private set; }
        public SelectList IsUpdatableSL { get; private set; }
        public SelectList IsScalarFieldToSerialiseInPersistenceModelSL { get; private set; }
        public SelectList IsScalarFieldToSerialiseInDomainModelSL { get; private set; }
        public SelectList IsSeqNoFieldSL { get; private set; }
        public SelectList IsDiscriminatorFieldSL { get; private set; }
        public SelectList IsXmlAttributeSL { get; private set; }

        /// <summary>
        /// The ModelId which partially defines the context for the Field that is to be edited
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
        /// The EntityId which partially defines the context for the Field that is to be edited
        /// </summary>
        public int? EntityId
        {
            get
            {
                int? result;
                // inspect known properties first
                result = Field?.EntityId;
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
        public int? Breadcrumb_Model_ModelId { get; private set; }
        public string Breadcrumb_Model_ValueString { get; private set; }
        public int? Breadcrumb_Entity_EntityId { get; private set; }
        public string Breadcrumb_Entity_ValueString { get; private set; }

        #endregion

        #region Instance Methods
        private async Task BuildBreadcrumbAsync()
        {
            if (Field?.Entity != null)
            {
                Entity = Field?.Entity;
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
        public async Task<IActionResult> OnGetAsync(int fieldId)
        {
            Field = await _context.Fields
                .Include(field => field.Entity)
                .Include(field => field.Entity.Model)
                .Include(field => field.Domain)
                .Include(field => field.Domain.DataType)
                .Include(field => field.Domain.Enumeration)
                .Include(field => field.Domain.Model)
                .Include(field => field.Domain.DataType.Model)
                .Include(field => field.FieldFamily)
                .Include(field => field.FieldFamily.Entity)
                .Include(field => field.FieldFamily.Entity.Model)
                .AsNoTracking()
                .FirstOrDefaultAsync(field => 
                        (field.FieldId == fieldId));

            if (Field == null)
            {
                return NotFound();
            }

            await BuildBreadcrumbAsync();
            await BuildDropdownsAsync();

            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            await PopulatePropertiesForSearchablesAsync();

            if (ModelState.IsValid)
            {
                _context.Fields.Update(Field);
                await _context.SaveChangesAsync();
                return RedirectToPage("Index", new { entityId = EntityId });
            }

            await BuildBreadcrumbAsync();
            await BuildDropdownsAsync();

            return Page();
        }
        private async Task BuildDropdownsAsync()
        {
            // create basic queries
            IQueryable<RazorModels.Entity> entityQuery = _context.Entities
                    .AsQueryable<RazorModels.Entity>();

            IQueryable<RazorModels.FieldFamily> fieldFamilyQuery = _context.FieldFamilies
                    .AsQueryable<RazorModels.FieldFamily>();

            // adjust queries to reflect ModelId
            if (!string.IsNullOrWhiteSpace(ModelId.ToString()))
            {
                entityQuery = entityQuery.Where(entity => entity.ModelId == ModelId);
                fieldFamilyQuery = fieldFamilyQuery.Where(fieldFamily => fieldFamily.Entity.ModelId == ModelId);
            }
            // adjust queries to reflect EntityId
            if (!string.IsNullOrWhiteSpace(EntityId.ToString()))
            {
                entityQuery = entityQuery.Where(entity => entity.EntityId == EntityId);
                fieldFamilyQuery = fieldFamilyQuery.Where(fieldFamily => fieldFamily.EntityId == EntityId);
            }

            // setup EntitySL
            EntitySL = new SelectList(
                await entityQuery.ToListAsync<RazorModels.Entity>(),
                "PkString",
                "ValueString",
                Field.EntityKeyString);

            // setup FieldFamilySL
            FieldFamilySL = new SelectList(
                await fieldFamilyQuery.ToListAsync<RazorModels.FieldFamily>(),
                "PkString",
                "ValueString",
                Field.FieldFamilyKeyString);

            // setup FieldUsageSL
            FieldUsageSL = new SelectList(
                _enumContext.FieldUsageSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Field.FieldUsage);

            // setup IsNullableSL
            IsNullableSL = new SelectList(
                _enumContext.BoolSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Field.IsNullable);

            // setup IsIdentitySL
            IsIdentitySL = new SelectList(
                _enumContext.BoolSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Field.IsIdentity);

            // setup IsUpdatableSL
            IsUpdatableSL = new SelectList(
                _enumContext.BoolSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Field.IsUpdatable);

            // setup IsScalarFieldToSerialiseInPersistenceModelSL
            IsScalarFieldToSerialiseInPersistenceModelSL = new SelectList(
                _enumContext.BoolSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Field.IsScalarFieldToSerialiseInPersistenceModel);

            // setup IsScalarFieldToSerialiseInDomainModelSL
            IsScalarFieldToSerialiseInDomainModelSL = new SelectList(
                _enumContext.BoolSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Field.IsScalarFieldToSerialiseInDomainModel);

            // setup IsSeqNoFieldSL
            IsSeqNoFieldSL = new SelectList(
                _enumContext.BoolSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Field.IsSeqNoField);

            // setup IsDiscriminatorFieldSL
            IsDiscriminatorFieldSL = new SelectList(
                _enumContext.BoolSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Field.IsDiscriminatorField);

            // setup IsXmlAttributeSL
            IsXmlAttributeSL = new SelectList(
                _enumContext.BoolSet.GetNewDropdownOptions(),
                "PkString",
                "ValueString",
                Field.IsXmlAttribute);
        }
        private async Task PopulatePropertiesForSearchablesAsync()
        {
            Field.Domain = await _context.Domains.FindAsync(Field.DomainId);
        }

        #endregion
    }
}
