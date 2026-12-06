/****************************
 * EntitiesController.Auto.cs
 ****************************/
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.OData.Controllers
{
    /// <summary>
    /// OData Controller class for the <see cref="Entity" /> entity
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public partial class EntitiesController
        : ControllerBase
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private CsfMetaWithIdsDbContext dbContext;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the EntityController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public EntitiesController(CsfMetaWithIdsDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        #endregion

        #region Instance Methods

        /// <summary>
        /// gets the complete collection of Entities
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(dbContext.Entities);
        }

        #endregion
    }
}
