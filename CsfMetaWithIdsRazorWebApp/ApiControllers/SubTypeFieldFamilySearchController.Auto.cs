/****************************
 * SubTypeFieldFamilySearchController.Auto.cs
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
    /// API Controller class for the <see cref="RazorModels.SubTypeFieldFamily" /> entity, to support Autocomplete controls
    /// </summary>
    [Produces("application/json")]
    [Route("api/SubTypeFieldFamilySearch")]
    [Authorize]
    public partial class SubTypeFieldFamilySearchController
        : Controller
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private readonly CsfMetaWithIdsDbModelsContext _context;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the SubTypeFieldFamilySearchController class
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public SubTypeFieldFamilySearchController(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties

        /// <summary>
        /// The ModelId which partially defines the context for the SubTypeFieldFamilies that are to be listed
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
        /// The EntityId which partially defines the context for the SubTypeFieldFamilies that are to be listed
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
        /// The SubTypeId which partially defines the context for the SubTypeFieldFamilies that are to be listed
        /// </summary>
        public int? SubTypeId
        {
            get
            {
                int? result;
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
            IQueryable<RazorModels.SubTypeFieldFamily> subTypeFieldFamilyQuery = _context.SubTypeFieldFamilies
                    .AsQueryable<RazorModels.SubTypeFieldFamily>()
                    .Include(subTypeFieldFamily => subTypeFieldFamily.SubType)
                    .Include(subTypeFieldFamily => subTypeFieldFamily.FieldFamily);

            // adjust query to reflect ModelId
            if (!string.IsNullOrWhiteSpace(ModelId.ToString()))
            {
                subTypeFieldFamilyQuery = subTypeFieldFamilyQuery.Where(subTypeFieldFamily => subTypeFieldFamily.SubType.Entity.ModelId == ModelId);
            }

            // adjust query to reflect EntityId
            if (!string.IsNullOrWhiteSpace(EntityId.ToString()))
            {
                subTypeFieldFamilyQuery = subTypeFieldFamilyQuery.Where(subTypeFieldFamily => subTypeFieldFamily.SubType.EntityId == EntityId);
            }

            // adjust query to reflect SubTypeId
            if (!string.IsNullOrWhiteSpace(SubTypeId.ToString()))
            {
                subTypeFieldFamilyQuery = subTypeFieldFamilyQuery.Where(subTypeFieldFamily => subTypeFieldFamily.SubTypeId == SubTypeId);
            }

            return await subTypeFieldFamilyQuery
                .Where(x => (x.SubType.SubTypeName + " " + x.FieldFamily.FieldFamilyName).ToLower().StartsWith(lCaseText))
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
