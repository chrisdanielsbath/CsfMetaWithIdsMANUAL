/****************************
 * BusinessIndexFieldSearchController.Auto.cs
 ****************************/
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb;
using RazorModels = CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.ApiControllers
{
    /// <summary>
    /// API Controller class for the <see cref="RazorModels.BusinessIndexField" /> entity, to support Autocomplete controls
    /// </summary>
    [Produces("application/json")]
    [Route("api/BusinessIndexFieldSearch")]
    [Authorize]
    public partial class BusinessIndexFieldSearchController
        : Controller
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private readonly CsfMetaWithIdsDbModelsContext _context;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the BusinessIndexFieldSearchController class
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public BusinessIndexFieldSearchController(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties

        /// <summary>
        /// The ModelId which partially defines the context for the BusinessIndexFields that are to be listed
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

        /// <summary>
        /// The EntityId which partially defines the context for the BusinessIndexFields that are to be listed
        /// </summary>
        public int? EntityId
        {
            get
            {
                int? result;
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
        /// The IndexId which partially defines the context for the BusinessIndexFields that are to be listed
        /// </summary>
        public int? IndexId
        {
            get
            {
                int? result;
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

        #endregion

        #region Instance Methods

        [Route("{text}")]
        public async Task<JsonResult> GetFilteredResults(string text)
        {
            List<RazorModels.DropdownOption> result;

            text = text.ToLower().Trim();

            do
            {
                result = await GetSuggestions(text);
                text = text.Substring(0, text.Length - 1);
            }
            while (result.Count == 0 && text.Length > 0);

            return Json(result);
        }
        public async Task<List<RazorModels.DropdownOption>> GetSuggestions(string lCaseText)
        {
            // create basic query
            IQueryable<RazorModels.BusinessIndexField> businessIndexFieldQuery = _context.BusinessIndexFields
                    .AsQueryable<RazorModels.BusinessIndexField>()
                    .Include(businessIndexField => businessIndexField.Field);

            // adjust query to reflect ModelId
            if (!string.IsNullOrWhiteSpace(ModelId.ToString()))
            {
                businessIndexFieldQuery = businessIndexFieldQuery.Where(businessIndexField => businessIndexField.Index.Entity.ModelId == ModelId);
            }

            // adjust query to reflect EntityId
            if (!string.IsNullOrWhiteSpace(EntityId.ToString()))
            {
                businessIndexFieldQuery = businessIndexFieldQuery.Where(businessIndexField => businessIndexField.Index.EntityId == EntityId);
            }

            // adjust query to reflect IndexId
            if (!string.IsNullOrWhiteSpace(IndexId.ToString()))
            {
                businessIndexFieldQuery = businessIndexFieldQuery.Where(businessIndexField => businessIndexField.IndexId == IndexId);
            }

            return await businessIndexFieldQuery
                .Where(x => (x.FieldName).ToLower().StartsWith(lCaseText))
                .Select(x => new RazorModels.DropdownOption
                {
                    PkString = x.PkString,
                    ValueString = x.ValueString
                })
                .Take(10)
                .ToListAsync();
        }

        #endregion
    }
}
