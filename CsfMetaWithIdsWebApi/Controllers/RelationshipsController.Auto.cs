/****************************
 * RelationshipsController.Auto.cs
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
    /// WebApi Controller class for the <see cref="Relationship" /> entity
    /// </summary>
    [Route("api/Relationships")]
    [ApiController]
    public partial class RelationshipsController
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
        /// creates a new instance of the RelationshipsController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public RelationshipsController(CsfMetaWithIdsDbContext dbContext)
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
        private IRelationshipRepository Repo
        {
            get
            {
                return UnitOfWork.Relationships;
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
                            cfg.CreateMap<DbEntities.Relationship, RelationshipDto>();
                            cfg.CreateMap<DbEntities.RelationshipField, RelationshipFieldLiteDto>();
                            cfg.CreateMap<DbEntities.LogicalRelationshipField, LogicalRelationshipFieldLiteDto>();
                            cfg.CreateMap<DbEntities.LogicalBusinessRelationshipField, LogicalBusinessRelationshipFieldLiteDto>();
                            cfg.CreateMap<DbEntities.BusinessRelationshipField, BusinessRelationshipFieldLiteDto>();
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
                            cfg.CreateMap<RelationshipDto, DbEntities.Relationship>();
                            cfg.CreateMap<RelationshipFieldLiteDto, DbEntities.RelationshipField>();
                            cfg.CreateMap<LogicalRelationshipFieldLiteDto, DbEntities.LogicalRelationshipField>();
                            cfg.CreateMap<LogicalBusinessRelationshipFieldLiteDto, DbEntities.LogicalBusinessRelationshipField>();
                            cfg.CreateMap<BusinessRelationshipFieldLiteDto, DbEntities.BusinessRelationshipField>();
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
        /// <param name="relationship"></param>
        /// <returns></returns>
        private RelationshipDto MapToDto(DbEntities.Relationship relationship)
        {
            return ToDtoMapper.Map<RelationshipDto>(relationship);
        }

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="relationships"></param>
        /// <returns></returns>
        private IEnumerable<RelationshipDto> MapToDto(IEnumerable<DbEntities.Relationship> relationships)
        {
            return ToDtoMapper.Map<IEnumerable<RelationshipDto>>(relationships);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="relationshipDto"></param>
        /// <returns></returns>
        private DbEntities.Relationship MapFromDto(RelationshipDto relationshipDto)
        {
            return FromDtoMapper.Map<DbEntities.Relationship>(relationshipDto);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="relationshipDtos"></param>
        /// <returns></returns>
        private IEnumerable<DbEntities.Relationship> MapFromDto(IEnumerable<RelationshipDto> relationshipDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DbEntities.Relationship>>(relationshipDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="relationship"></param>
        /// <returns></returns>
        private ResponseWrapper<RelationshipDto> BuildResponse(DbEntities.Relationship relationship)
        {
            return new ResponseWrapper<RelationshipDto>(MapToDto(relationship));
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="relationships"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private ResponseWrapper<IEnumerable<RelationshipDto>> BuildResponse(
            IEnumerable<DbEntities.Relationship> relationships,
            int pageNumber,
            int pageSize)
        {
            return new PagedResponseWrapper<IEnumerable<RelationshipDto>>(
                    MapToDto(relationships),
                    pageNumber,
                    pageSize);
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified RelationshipId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <returns></returns>
        [HttpGet("{relationshipId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.Relationship>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByRelationshipIdAsync(int relationshipId)
        {
            DbEntities.Relationship relationship = await (Repo.GetRichEntityByRelationshipIdAsync(relationshipId));
            if (relationship == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(relationship)); // 200
            }
        }

        /// <summary>
        /// Gets all Relationship items
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseWrapper<IEnumerable<DbEntities.Relationship>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter)
        {
            IEnumerable<DbEntities.Relationship> relationships = await (Repo.FindAsync(
                    relationship => true,
                    relationship => relationship.RelationshipId,
                    filter.PageNumber,
                    filter.PageSize));
            if (relationships == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(relationships, filter.PageNumber, filter.PageSize)); // 200
            }
        }

        #endregion

        #region Methods that add objects

        /// <summary>
        /// Adds a new Relationship
        /// </summary>
        /// <param name="relationshipDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.Relationship>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateRelationshipAsync(RelationshipDto relationshipDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.Relationship relationship = MapFromDto(relationshipDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Add(relationship);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + relationship.RelationshipId.ToString()),
                    BuildResponse(relationship)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique Relationship that is identified by the specified RelationshipId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="relationshipDto"></param>
        /// <returns></returns>
        [HttpPut("{relationshipId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.Relationship>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateRelationshipAsync(
            int relationshipId,
            RelationshipDto relationshipDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.Relationship relationship = await (Repo.GetByRelationshipIdAsync(relationshipId));
                if (relationship == null)
                {
                    return NotFound(); // 404
                }
                else
                {
                    relationship = MapFromDto(relationshipDto);
                    await UnitOfWork.BeginTransactionAsync();
                    try
                    {
                        await Repo.UpdateAsync(relationship);
                        await UnitOfWork.CompleteAsync();
                    }
                    catch
                    {
                        await UnitOfWork.RollbackAsync();
                        throw;
                    }
                    return Ok(BuildResponse(relationship)); // 200
                }
            }
        }

        #endregion

        #region Methods that remove objects

        /// <summary>
        /// Removes the unique Relationship that is identified by the specified RelationshipId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <returns></returns>
        [HttpDelete("{relationshipId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteRelationshipAsync(int relationshipId)
        {
            DbEntities.Relationship relationship = await (Repo.GetByRelationshipIdAsync(relationshipId));
            if (relationship == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Remove(relationship);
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
