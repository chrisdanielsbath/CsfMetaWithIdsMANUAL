/****************************
 * LogicalBusinessIndexFieldsController.Auto.cs
 ****************************/
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.CsfMetaWithIdsDb.EntityDtos;
using CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces;
using CsfMetaWithIds.Services;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.WebApi.Controllers
{
    /// <summary>
    /// WebApi Controller class for the <see cref="LogicalBusinessIndexField" /> entity
    /// </summary>
    [Route("api/LogicalBusinessIndexFields")]
    [ApiController]
    public partial class LogicalBusinessIndexFieldsController
        : ControllerBase
    {

        #region Instance Variables

        // the mapper to be used when converting to Dtos
        private IMapper toDtoMapper;

        // the mapper to be used when converting from Dtos
        private IMapper fromDtoMapper;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the LogicalBusinessIndexFieldsController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public LogicalBusinessIndexFieldsController(CsfMetaWithIdsDbContext dbContext)
        {
            UnitOfWork = new CsfMetaWithIdsDbUnitOfWork(dbContext);
        }

        #endregion

        #region Static properties

        /// <summary>
        /// The LoggerFactory to be used within mappers
        /// </summary>
        public static ILoggerFactory LoggerFactory { get; set; } = new LoggerFactory();

        #endregion

        #region Instance properties

        /// <summary>
        /// the unit of work
        /// </summary>
        private ICsfMetaWithIdsDbUnitOfWork UnitOfWork { get; }

        /// <summary>
        /// the repository through which to access data
        /// </summary>
        private ILogicalBusinessIndexFieldRepository Repo
        {
            get
            {
                return UnitOfWork.LogicalBusinessIndexFields;
            }
        }

        /// <summary>
        /// the mapper to be used when converting to Dtos
        /// </summary>
        private IMapper ToDtoMapper
        {
            get
            {
                if (toDtoMapper == null)
                {
                    MapperConfiguration config = new MapperConfiguration(cfg =>
                        {
                            cfg.CreateMap<DbEntities.LogicalBusinessIndexField, LogicalBusinessIndexFieldDto>();
                        },
                        LoggerFactory);
                    toDtoMapper = config.CreateMapper();    
                }
                return (toDtoMapper);
            }
        }

        /// <summary>
        /// the mapper to be used when converting from Dtos
        /// </summary>
        private IMapper FromDtoMapper
        {
            get
            {
                if (fromDtoMapper == null)
                {
                    MapperConfiguration config = new MapperConfiguration(cfg =>
                        {
                            cfg.CreateMap<LogicalBusinessIndexFieldDto, DbEntities.LogicalBusinessIndexField>();
                        },
                        LoggerFactory);
                    fromDtoMapper = config.CreateMapper();
                }
                return (fromDtoMapper);
            }
        }

        #endregion

        #region Private methods

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="logicalBusinessIndexField"></param>
        /// <returns></returns>
        private LogicalBusinessIndexFieldDto MapToDto(DbEntities.LogicalBusinessIndexField logicalBusinessIndexField)
        {
            return ToDtoMapper.Map<LogicalBusinessIndexFieldDto>(logicalBusinessIndexField);
        }

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="logicalBusinessIndexFields"></param>
        /// <returns></returns>
        private IEnumerable<LogicalBusinessIndexFieldDto> MapToDto(IEnumerable<DbEntities.LogicalBusinessIndexField> logicalBusinessIndexFields)
        {
            return ToDtoMapper.Map<IEnumerable<LogicalBusinessIndexFieldDto>>(logicalBusinessIndexFields);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="logicalBusinessIndexFieldDto"></param>
        /// <returns></returns>
        private DbEntities.LogicalBusinessIndexField MapFromDto(LogicalBusinessIndexFieldDto logicalBusinessIndexFieldDto)
        {
            return FromDtoMapper.Map<DbEntities.LogicalBusinessIndexField>(logicalBusinessIndexFieldDto);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="logicalBusinessIndexFieldDtos"></param>
        /// <returns></returns>
        private IEnumerable<DbEntities.LogicalBusinessIndexField> MapFromDto(IEnumerable<LogicalBusinessIndexFieldDto> logicalBusinessIndexFieldDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DbEntities.LogicalBusinessIndexField>>(logicalBusinessIndexFieldDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="logicalBusinessIndexField"></param>
        /// <returns></returns>
        private ResponseWrapper<LogicalBusinessIndexFieldDto> BuildResponse(DbEntities.LogicalBusinessIndexField logicalBusinessIndexField)
        {
            return new ResponseWrapper<LogicalBusinessIndexFieldDto>(MapToDto(logicalBusinessIndexField));
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="logicalBusinessIndexFields"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private ResponseWrapper<IEnumerable<LogicalBusinessIndexFieldDto>> BuildResponse(
            IEnumerable<DbEntities.LogicalBusinessIndexField> logicalBusinessIndexFields,
            int pageNumber,
            int pageSize)
        {
            return new PagedResponseWrapper<IEnumerable<LogicalBusinessIndexFieldDto>>(
                    MapToDto(logicalBusinessIndexFields),
                    pageNumber,
                    pageSize);
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified LogicalBusinessIndexFieldId
        /// </summary>
        /// <param name="logicalBusinessIndexFieldId"></param>
        /// <returns></returns>
        [HttpGet("{logicalBusinessIndexFieldId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.LogicalBusinessIndexField>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByLogicalBusinessIndexFieldIdAsync(int logicalBusinessIndexFieldId)
        {
            DbEntities.LogicalBusinessIndexField logicalBusinessIndexField = await (Repo.GetRichEntityByLogicalBusinessIndexFieldIdAsync(logicalBusinessIndexFieldId));
            if (logicalBusinessIndexField == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(logicalBusinessIndexField)); // 200
            }
        }

        /// <summary>
        /// Gets all LogicalBusinessIndexField items
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseWrapper<IEnumerable<DbEntities.LogicalBusinessIndexField>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter)
        {
            IEnumerable<DbEntities.LogicalBusinessIndexField> logicalBusinessIndexFields = await (Repo.FindAsync(
                    logicalBusinessIndexField => true,
                    logicalBusinessIndexField => logicalBusinessIndexField.LogicalBusinessIndexFieldId,
                    filter.PageNumber,
                    filter.PageSize));
            if (logicalBusinessIndexFields == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(logicalBusinessIndexFields, filter.PageNumber, filter.PageSize)); // 200
            }
        }

        #endregion

        #region Methods that add objects

        /// <summary>
        /// Adds a new LogicalBusinessIndexField
        /// </summary>
        /// <param name="logicalBusinessIndexFieldDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.LogicalBusinessIndexField>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateLogicalBusinessIndexFieldAsync(LogicalBusinessIndexFieldDto logicalBusinessIndexFieldDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.LogicalBusinessIndexField logicalBusinessIndexField = MapFromDto(logicalBusinessIndexFieldDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Add(logicalBusinessIndexField);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + logicalBusinessIndexField.LogicalBusinessIndexFieldId.ToString()),
                    BuildResponse(logicalBusinessIndexField)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique LogicalBusinessIndexField that is identified by the specified LogicalBusinessIndexFieldId
        /// </summary>
        /// <param name="logicalBusinessIndexFieldId"></param>
        /// <param name="logicalBusinessIndexFieldDto"></param>
        /// <returns></returns>
        [HttpPut("{logicalBusinessIndexFieldId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.LogicalBusinessIndexField>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateLogicalBusinessIndexFieldAsync(
            int logicalBusinessIndexFieldId,
            LogicalBusinessIndexFieldDto logicalBusinessIndexFieldDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.LogicalBusinessIndexField logicalBusinessIndexField = await (Repo.GetByLogicalBusinessIndexFieldIdAsync(logicalBusinessIndexFieldId));
                if (logicalBusinessIndexField == null)
                {
                    return NotFound(); // 404
                }
                else
                {
                    logicalBusinessIndexField = MapFromDto(logicalBusinessIndexFieldDto);
                    await UnitOfWork.BeginTransactionAsync();
                    try
                    {
                        await Repo.UpdateAsync(logicalBusinessIndexField);
                        await UnitOfWork.CompleteAsync();
                    }
                    catch
                    {
                        await UnitOfWork.RollbackAsync();
                        throw;
                    }
                    return Ok(BuildResponse(logicalBusinessIndexField)); // 200
                }
            }
        }

        #endregion

        #region Methods that remove objects

        /// <summary>
        /// Removes the unique LogicalBusinessIndexField that is identified by the specified LogicalBusinessIndexFieldId
        /// </summary>
        /// <param name="logicalBusinessIndexFieldId"></param>
        /// <returns></returns>
        [HttpDelete("{logicalBusinessIndexFieldId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteLogicalBusinessIndexFieldAsync(int logicalBusinessIndexFieldId)
        {
            DbEntities.LogicalBusinessIndexField logicalBusinessIndexField = await (Repo.GetByLogicalBusinessIndexFieldIdAsync(logicalBusinessIndexFieldId));
            if (logicalBusinessIndexField == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Remove(logicalBusinessIndexField);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return NoContent(); // 204
            }
        }

        #endregion
    }
}
