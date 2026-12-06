/****************************
 * RelationshipFieldsController.Auto.cs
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
    /// WebApi Controller class for the <see cref="RelationshipField" /> entity
    /// </summary>
    [Route("api/RelationshipFields")]
    [ApiController]
    public partial class RelationshipFieldsController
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
        /// creates a new instance of the RelationshipFieldsController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public RelationshipFieldsController(CsfMetaWithIdsDbContext dbContext)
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
        private IRelationshipFieldRepository Repo
        {
            get
            {
                return UnitOfWork.RelationshipFields;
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
                            cfg.CreateMap<DbEntities.RelationshipField, RelationshipFieldDto>();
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
                            cfg.CreateMap<RelationshipFieldDto, DbEntities.RelationshipField>();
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
        /// <param name="relationshipField"></param>
        /// <returns></returns>
        private RelationshipFieldDto MapToDto(DbEntities.RelationshipField relationshipField)
        {
            return ToDtoMapper.Map<RelationshipFieldDto>(relationshipField);
        }

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="relationshipFields"></param>
        /// <returns></returns>
        private IEnumerable<RelationshipFieldDto> MapToDto(IEnumerable<DbEntities.RelationshipField> relationshipFields)
        {
            return ToDtoMapper.Map<IEnumerable<RelationshipFieldDto>>(relationshipFields);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="relationshipFieldDto"></param>
        /// <returns></returns>
        private DbEntities.RelationshipField MapFromDto(RelationshipFieldDto relationshipFieldDto)
        {
            return FromDtoMapper.Map<DbEntities.RelationshipField>(relationshipFieldDto);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="relationshipFieldDtos"></param>
        /// <returns></returns>
        private IEnumerable<DbEntities.RelationshipField> MapFromDto(IEnumerable<RelationshipFieldDto> relationshipFieldDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DbEntities.RelationshipField>>(relationshipFieldDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="relationshipField"></param>
        /// <returns></returns>
        private ResponseWrapper<RelationshipFieldDto> BuildResponse(DbEntities.RelationshipField relationshipField)
        {
            return new ResponseWrapper<RelationshipFieldDto>(MapToDto(relationshipField));
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="relationshipFields"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private ResponseWrapper<IEnumerable<RelationshipFieldDto>> BuildResponse(
            IEnumerable<DbEntities.RelationshipField> relationshipFields,
            int pageNumber,
            int pageSize)
        {
            return new PagedResponseWrapper<IEnumerable<RelationshipFieldDto>>(
                    MapToDto(relationshipFields),
                    pageNumber,
                    pageSize);
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified RelationshipFieldId
        /// </summary>
        /// <param name="relationshipFieldId"></param>
        /// <returns></returns>
        [HttpGet("{relationshipFieldId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.RelationshipField>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByRelationshipFieldIdAsync(int relationshipFieldId)
        {
            DbEntities.RelationshipField relationshipField = await (Repo.GetRichEntityByRelationshipFieldIdAsync(relationshipFieldId));
            if (relationshipField == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(relationshipField)); // 200
            }
        }

        /// <summary>
        /// Gets all RelationshipField items
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseWrapper<IEnumerable<DbEntities.RelationshipField>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter)
        {
            IEnumerable<DbEntities.RelationshipField> relationshipFields = await (Repo.FindAsync(
                    relationshipField => true,
                    relationshipField => relationshipField.RelationshipFieldId,
                    filter.PageNumber,
                    filter.PageSize));
            if (relationshipFields == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(relationshipFields, filter.PageNumber, filter.PageSize)); // 200
            }
        }

        #endregion

        #region Methods that add objects

        /// <summary>
        /// Adds a new RelationshipField
        /// </summary>
        /// <param name="relationshipFieldDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.RelationshipField>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateRelationshipFieldAsync(RelationshipFieldDto relationshipFieldDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.RelationshipField relationshipField = MapFromDto(relationshipFieldDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Add(relationshipField);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + relationshipField.RelationshipFieldId.ToString()),
                    BuildResponse(relationshipField)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique RelationshipField that is identified by the specified RelationshipFieldId
        /// </summary>
        /// <param name="relationshipFieldId"></param>
        /// <param name="relationshipFieldDto"></param>
        /// <returns></returns>
        [HttpPut("{relationshipFieldId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.RelationshipField>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateRelationshipFieldAsync(
            int relationshipFieldId,
            RelationshipFieldDto relationshipFieldDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.RelationshipField relationshipField = await (Repo.GetByRelationshipFieldIdAsync(relationshipFieldId));
                if (relationshipField == null)
                {
                    return NotFound(); // 404
                }
                else
                {
                    relationshipField = MapFromDto(relationshipFieldDto);
                    await UnitOfWork.BeginTransactionAsync();
                    try
                    {
                        await Repo.UpdateAsync(relationshipField);
                        await UnitOfWork.CompleteAsync();
                    }
                    catch
                    {
                        await UnitOfWork.RollbackAsync();
                        throw;
                    }
                    return Ok(BuildResponse(relationshipField)); // 200
                }
            }
        }

        #endregion

        #region Methods that remove objects

        /// <summary>
        /// Removes the unique RelationshipField that is identified by the specified RelationshipFieldId
        /// </summary>
        /// <param name="relationshipFieldId"></param>
        /// <returns></returns>
        [HttpDelete("{relationshipFieldId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteRelationshipFieldAsync(int relationshipFieldId)
        {
            DbEntities.RelationshipField relationshipField = await (Repo.GetByRelationshipFieldIdAsync(relationshipFieldId));
            if (relationshipField == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Remove(relationshipField);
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
