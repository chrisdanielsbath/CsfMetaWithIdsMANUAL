/****************************
 * LogicalBusinessRelationshipFieldSearchController.Auto.cs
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
    /// API Controller class for the <see cref="RazorModels.LogicalBusinessRelationshipField" /> entity, to support Autocomplete controls
    /// </summary>
    [Produces("application/json")]
    [Route("api/LogicalBusinessRelationshipFieldSearch")]
    [Authorize]
    public partial class LogicalBusinessRelationshipFieldSearchController
        : Controller
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private readonly CsfMetaWithIdsDbModelsContext _context;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the LogicalBusinessRelationshipFieldSearchController class
        /// </summary>
        /// <param name="context">the database context from which entities will be retrieved</param>
        public LogicalBusinessRelationshipFieldSearchController(CsfMetaWithIdsDbModelsContext context)
        {
            _context = context;
        }

        #endregion

        #region Instance Properties

        /// <summary>
        /// The ModelId which partially defines the context for the LogicalBusinessRelationshipFields that are to be listed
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
        /// The ChildEntityId which partially defines the context for the LogicalBusinessRelationshipFields that are to be listed
        /// </summary>
        public int? ChildEntityId
        {
            get
            {
                int? result;
                // inspect query string
                string paramValue = Request.Query["childEntityId"];
                result = (string.IsNullOrWhiteSpace(paramValue) ? null : int.Parse(paramValue));
                if (result != null)
                {
                    return result;
                }
                return null;
            }
        }

        /// <summary>
        /// The ParentEntityId which partially defines the context for the LogicalBusinessRelationshipFields that are to be listed
        /// </summary>
        public int? ParentEntityId
        {
            get
            {
                int? result;
                // inspect query string
                string paramValue = Request.Query["parentEntityId"];
                result = (string.IsNullOrWhiteSpace(paramValue) ? null : int.Parse(paramValue));
                if (result != null)
                {
                    return result;
                }
                return null;
            }
        }

        /// <summary>
        /// The ParentIndexId which partially defines the context for the LogicalBusinessRelationshipFields that are to be listed
        /// </summary>
        public int? ParentIndexId
        {
            get
            {
                int? result;
                // inspect query string
                string paramValue = Request.Query["parentIndexId"];
                result = (string.IsNullOrWhiteSpace(paramValue) ? null : int.Parse(paramValue));
                if (result != null)
                {
                    return result;
                }
                return null;
            }
        }

        /// <summary>
        /// The RelationshipId which partially defines the context for the LogicalBusinessRelationshipFields that are to be listed
        /// </summary>
        public int? RelationshipId
        {
            get
            {
                int? result;
                // inspect query string
                string paramValue = Request.Query["relationshipId"];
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
            IQueryable<RazorModels.LogicalBusinessRelationshipField> logicalBusinessRelationshipFieldQuery = _context.LogicalBusinessRelationshipFields
                    .AsQueryable<RazorModels.LogicalBusinessRelationshipField>()
                    .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.ChildField)
                    .Include(logicalBusinessRelationshipField => logicalBusinessRelationshipField.ParentLogicalBusinessIndexField);

            // adjust query to reflect ModelId
            if (!string.IsNullOrWhiteSpace(ModelId.ToString()))
            {
                logicalBusinessRelationshipFieldQuery = logicalBusinessRelationshipFieldQuery.Where(logicalBusinessRelationshipField => logicalBusinessRelationshipField.Relationship.ModelId == ModelId);
            }

            // adjust query to reflect ChildEntityId
            if (!string.IsNullOrWhiteSpace(ChildEntityId.ToString()))
            {
                logicalBusinessRelationshipFieldQuery = logicalBusinessRelationshipFieldQuery.Where(logicalBusinessRelationshipField => logicalBusinessRelationshipField.Relationship.ChildEntityId == ChildEntityId);
            }

            // adjust query to reflect ParentEntityId
            if (!string.IsNullOrWhiteSpace(ParentEntityId.ToString()))
            {
                logicalBusinessRelationshipFieldQuery = logicalBusinessRelationshipFieldQuery.Where(logicalBusinessRelationshipField => logicalBusinessRelationshipField.Relationship.ParentEntityId == ParentEntityId);
            }

            // adjust query to reflect ParentIndexId
            if (!string.IsNullOrWhiteSpace(ParentIndexId.ToString()))
            {
                logicalBusinessRelationshipFieldQuery = logicalBusinessRelationshipFieldQuery.Where(logicalBusinessRelationshipField => logicalBusinessRelationshipField.Relationship.ParentIndexId == ParentIndexId);
            }

            // adjust query to reflect RelationshipId
            if (!string.IsNullOrWhiteSpace(RelationshipId.ToString()))
            {
                logicalBusinessRelationshipFieldQuery = logicalBusinessRelationshipFieldQuery.Where(logicalBusinessRelationshipField => logicalBusinessRelationshipField.RelationshipId == RelationshipId);
            }

            return await logicalBusinessRelationshipFieldQuery
                .Where(x => (x.ChildFieldName).ToLower().StartsWith(lCaseText))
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
