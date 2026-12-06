/****************************
 * EntityIncludePathsController.Auto.cs
 ****************************/
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.OData.Controllers
{
    /// <summary>
    /// OData Controller class for the <see cref="EntityIncludePath" /> entity
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public partial class EntityIncludePathsController
        : ControllerBase
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private CsfMetaWithIdsDbContext dbContext;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the EntityIncludePathController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public EntityIncludePathsController(CsfMetaWithIdsDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        #endregion

        #region Instance Methods

        /// <summary>
        /// gets the complete collection of EntityIncludePaths
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(dbContext.EntityIncludePaths);
        }

        #endregion
    }
}
