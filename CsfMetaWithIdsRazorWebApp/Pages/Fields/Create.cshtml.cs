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
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums;
using Microsoft.AspNetCore.Authorization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.Fields
{
    /// <summary>
    /// Create Model class for the <see cref="RazorModels.Field" /> entity
    /// </summary>
    [Authorize]
    public partial class CreateModel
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
        /// creates a new instance of the CreateModel class for the Field entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public CreateModel(CsfMetaWithIdsDbModelsContext context)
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
        /// The ModelId which partially defines the context for the Field that is to be created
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
        /// The EntityId which partially defines the context for the Field that is to be created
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

        /// <summary>
        /// A string that identifies the Entity within which the Field is to be created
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
            await PopulatePropertiesForSearchablesAsync();

            if (ModelState.IsValid)
            {
                _context.Fields.Add(Field);
                await _context.SaveChangesAsync();
                return RedirectToPage("Index", new { entityId = EntityId });
            }

            await BuildBreadcrumbAsync();
            await BuildDropdownsAsync(true);

            return Page();
        }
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
        private async Task BuildDropdownsAsync(bool isPostback)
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
            if (isPostback)
            {
                EntitySL = new SelectList(
                    await entityQuery.ToListAsync<RazorModels.Entity>(),
                    "PkString",
                    "ValueString",
                    Field.EntityKeyString);
            }
            else
            {
                EntitySL = new SelectList(
                    await entityQuery.ToListAsync<RazorModels.Entity>(),
                    "PkString",
                    "ValueString",
                    EntityKeyString); // ensure any Entity specified in the querystring is preselected
            }

            // setup FieldFamilySL
            if (isPostback)
            {
                FieldFamilySL = new SelectList(
                    await fieldFamilyQuery.ToListAsync<RazorModels.FieldFamily>(),
                    "PkString",
                    "ValueString",
                    Field.FieldFamilyKeyString);
            }
            else
            {
                FieldFamilySL = new SelectList(
                    await fieldFamilyQuery.ToListAsync<RazorModels.FieldFamily>(),
                    "PkString",
                    "ValueString");
            }

            // setup FieldUsageSL
            if (isPostback)
            {
                FieldUsageSL = new SelectList(
                    _enumContext.FieldUsageSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString",
                    Field.FieldUsage);
            }
            else
            {
                FieldUsageSL = new SelectList(
                    _enumContext.FieldUsageSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString");
            }

            // setup IsNullableSL
            if (isPostback)
            {
                IsNullableSL = new SelectList(
                    _enumContext.BoolSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString",
                    Field.IsNullable);
            }
            else
            {
                IsNullableSL = new SelectList(
                    _enumContext.BoolSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString");
            }

            // setup IsIdentitySL
            if (isPostback)
            {
                IsIdentitySL = new SelectList(
                    _enumContext.BoolSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString",
                    Field.IsIdentity);
            }
            else
            {
                IsIdentitySL = new SelectList(
                    _enumContext.BoolSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString");
            }

            // setup IsUpdatableSL
            if (isPostback)
            {
                IsUpdatableSL = new SelectList(
                    _enumContext.BoolSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString",
                    Field.IsUpdatable);
            }
            else
            {
                IsUpdatableSL = new SelectList(
                    _enumContext.BoolSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString");
            }

            // setup IsScalarFieldToSerialiseInPersistenceModelSL
            if (isPostback)
            {
                IsScalarFieldToSerialiseInPersistenceModelSL = new SelectList(
                    _enumContext.BoolSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString",
                    Field.IsScalarFieldToSerialiseInPersistenceModel);
            }
            else
            {
                IsScalarFieldToSerialiseInPersistenceModelSL = new SelectList(
                    _enumContext.BoolSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString");
            }

            // setup IsScalarFieldToSerialiseInDomainModelSL
            if (isPostback)
            {
                IsScalarFieldToSerialiseInDomainModelSL = new SelectList(
                    _enumContext.BoolSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString",
                    Field.IsScalarFieldToSerialiseInDomainModel);
            }
            else
            {
                IsScalarFieldToSerialiseInDomainModelSL = new SelectList(
                    _enumContext.BoolSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString");
            }

            // setup IsSeqNoFieldSL
            if (isPostback)
            {
                IsSeqNoFieldSL = new SelectList(
                    _enumContext.BoolSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString",
                    Field.IsSeqNoField);
            }
            else
            {
                IsSeqNoFieldSL = new SelectList(
                    _enumContext.BoolSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString");
            }

            // setup IsDiscriminatorFieldSL
            if (isPostback)
            {
                IsDiscriminatorFieldSL = new SelectList(
                    _enumContext.BoolSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString",
                    Field.IsDiscriminatorField);
            }
            else
            {
                IsDiscriminatorFieldSL = new SelectList(
                    _enumContext.BoolSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString");
            }

            // setup IsXmlAttributeSL
            if (isPostback)
            {
                IsXmlAttributeSL = new SelectList(
                    _enumContext.BoolSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString",
                    Field.IsXmlAttribute);
            }
            else
            {
                IsXmlAttributeSL = new SelectList(
                    _enumContext.BoolSet.GetNewDropdownOptions(),
                    "PkString",
                    "ValueString");
            }
        }
        private async Task PopulatePropertiesForSearchablesAsync()
        {
            Field.Domain = await _context.Domains.FindAsync(Field.DomainId);
        }

        #endregion
    }
}
