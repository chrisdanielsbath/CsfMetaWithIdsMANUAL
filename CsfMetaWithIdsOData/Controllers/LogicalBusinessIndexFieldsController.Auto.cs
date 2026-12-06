/****************************
 * LogicalBusinessIndexFieldsController.Auto.cs
 ****************************/
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.OData.Controllers
{
    /// <summary>
    /// OData Controller class for the <see cref="LogicalBusinessIndexField" /> entity
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public partial class LogicalBusinessIndexFieldsController
        : ControllerBase
    {

        #region Instance Variables

        // the database context from which entities will be retrieved
        private CsfMetaWithIdsDbContext dbContext;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the LogicalBusinessIndexFieldController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public LogicalBusinessIndexFieldsController(CsfMetaWithIdsDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        #endregion

        #region Instance Methods

        /// <summary>
        /// gets the complete collection of LogicalBusinessIndexFields
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(dbContext.LogicalBusinessIndexFields);
        }

        #endregion
    }
}
