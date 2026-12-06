/****************************
 * Index.cshtml.cs
 ****************************/
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.DataTypes
{
    /// <summary>
    /// Index Model class for the <see cref="RazorModels.DataType" /> entity
    /// </summary>
    [Authorize]
    public partial class IndexModel
        : PageModel
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private readonly CsfMetaWithIdsDbModelsContext _context;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the IndexModel class for the DataType entity
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public IndexModel(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties
        public IList<RazorModels.DataType> DataTypes { get; set; }
        private RazorModels.Model Model { get; set; }

        /// <summary>
        /// The ModelId which partially defines the context for the DataTypes that are to be listed
        /// </summary>
        public int? ModelId
        {
            get
            {
                int? result;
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
            Model = await _context.Models
                    .Where(model => model.ModelId == ModelId)
                    .FirstOrDefaultAsync();

            Breadcrumb_Model_ModelId = Model?.ModelId;
            Breadcrumb_Model_ValueString = Model?.ValueString;
        }
        public async Task OnGetAsync()
        {
            await BuildBreadcrumbAsync();

            IQueryable<RazorModels.DataType> dataTypeQuery = _context.DataTypes.AsQueryable<RazorModels.DataType>();

            if (!string.IsNullOrWhiteSpace(ModelId.ToString()))
            {
                dataTypeQuery = dataTypeQuery.Where(dataType => dataType.ModelId == ModelId);
            }

            DataTypes = await dataTypeQuery
                .Include(dataType => dataType.Model)
                .AsNoTracking()
                .ToListAsync();
        }

        #endregion
    }
}
