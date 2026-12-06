/****************************
 * EntitiesController.Auto.cs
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
    /// WebApi Controller class for the <see cref="Entity" /> entity
    /// </summary>
    [Route("api/Entities")]
    [ApiController]
    public partial class EntitiesController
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
        /// creates a new instance of the EntitiesController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public EntitiesController(CsfMetaWithIdsDbContext dbContext)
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
        private IEntityRepository Repo
        {
            get
            {
                return UnitOfWork.Entities;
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
                            cfg.CreateMap<DbEntities.Entity, EntityDto>();
                            cfg.CreateMap<DbEntities.EntityIncludePath, EntityIncludePathLiteDto>();
                            cfg.CreateMap<DbEntities.FieldFamily, FieldFamilyLiteDto>();
                            cfg.CreateMap<DbEntities.SubType, SubTypeLiteDto>();
                            cfg.CreateMap<DbEntities.SubTypeFieldFamily, SubTypeFieldFamilyLiteDto>();
                            cfg.CreateMap<DbEntities.Field, FieldLiteDto>();
                            cfg.CreateMap<DbEntities.Index, IndexLiteDto>();
                            cfg.CreateMap<DbEntities.IndexField, IndexFieldLiteDto>();
                            cfg.CreateMap<DbEntities.LogicalIndexField, LogicalIndexFieldLiteDto>();
                            cfg.CreateMap<DbEntities.LogicalBusinessIndexField, LogicalBusinessIndexFieldLiteDto>();
                            cfg.CreateMap<DbEntities.BusinessIndexField, BusinessIndexFieldLiteDto>();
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
                            cfg.CreateMap<EntityDto, DbEntities.Entity>();
                            cfg.CreateMap<EntityIncludePathLiteDto, DbEntities.EntityIncludePath>();
                            cfg.CreateMap<FieldFamilyLiteDto, DbEntities.FieldFamily>();
                            cfg.CreateMap<SubTypeLiteDto, DbEntities.SubType>();
                            cfg.CreateMap<SubTypeFieldFamilyLiteDto, DbEntities.SubTypeFieldFamily>();
                            cfg.CreateMap<FieldLiteDto, DbEntities.Field>();
                            cfg.CreateMap<IndexLiteDto, DbEntities.Index>();
                            cfg.CreateMap<IndexFieldLiteDto, DbEntities.IndexField>();
                            cfg.CreateMap<LogicalIndexFieldLiteDto, DbEntities.LogicalIndexField>();
                            cfg.CreateMap<LogicalBusinessIndexFieldLiteDto, DbEntities.LogicalBusinessIndexField>();
                            cfg.CreateMap<BusinessIndexFieldLiteDto, DbEntities.BusinessIndexField>();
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
        /// <param name="entity"></param>
        /// <returns></returns>
        private EntityDto MapToDto(DbEntities.Entity entity)
        {
            return ToDtoMapper.Map<EntityDto>(entity);
        }

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        private IEnumerable<EntityDto> MapToDto(IEnumerable<DbEntities.Entity> entities)
        {
            return ToDtoMapper.Map<IEnumerable<EntityDto>>(entities);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="entityDto"></param>
        /// <returns></returns>
        private DbEntities.Entity MapFromDto(EntityDto entityDto)
        {
            return FromDtoMapper.Map<DbEntities.Entity>(entityDto);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="entityDtos"></param>
        /// <returns></returns>
        private IEnumerable<DbEntities.Entity> MapFromDto(IEnumerable<EntityDto> entityDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DbEntities.Entity>>(entityDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private ResponseWrapper<EntityDto> BuildResponse(DbEntities.Entity entity)
        {
            return new ResponseWrapper<EntityDto>(MapToDto(entity));
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="entities"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private ResponseWrapper<IEnumerable<EntityDto>> BuildResponse(
            IEnumerable<DbEntities.Entity> entities,
            int pageNumber,
            int pageSize)
        {
            return new PagedResponseWrapper<IEnumerable<EntityDto>>(
                    MapToDto(entities),
                    pageNumber,
                    pageSize);
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Entity that is identified by the specified EntityId
        /// </summary>
        /// <param name="entityId"></param>
        /// <returns></returns>
        [HttpGet("{entityId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.Entity>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByEntityIdAsync(int entityId)
        {
            DbEntities.Entity entity = await (Repo.GetRichEntityByEntityIdAsync(entityId));
            if (entity == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(entity)); // 200
            }
        }

        /// <summary>
        /// Gets all Entity items
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseWrapper<IEnumerable<DbEntities.Entity>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter)
        {
            IEnumerable<DbEntities.Entity> entities = await (Repo.FindAsync(
                    entity => true,
                    entity => entity.EntityId,
                    filter.PageNumber,
                    filter.PageSize));
            if (entities == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(entities, filter.PageNumber, filter.PageSize)); // 200
            }
        }

        #endregion

        #region Methods that add objects

        /// <summary>
        /// Adds a new Entity
        /// </summary>
        /// <param name="entityDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.Entity>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateEntityAsync(EntityDto entityDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.Entity entity = MapFromDto(entityDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Add(entity);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + entity.EntityId.ToString()),
                    BuildResponse(entity)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique Entity that is identified by the specified EntityId
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="entityDto"></param>
        /// <returns></returns>
        [HttpPut("{entityId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.Entity>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateEntityAsync(
            int entityId,
            EntityDto entityDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.Entity entity = await (Repo.GetByEntityIdAsync(entityId));
                if (entity == null)
                {
                    return NotFound(); // 404
                }
                else
                {
                    entity = MapFromDto(entityDto);
                    await UnitOfWork.BeginTransactionAsync();
                    try
                    {
                        await Repo.UpdateAsync(entity);
                        await UnitOfWork.CompleteAsync();
                    }
                    catch
                    {
                        await UnitOfWork.RollbackAsync();
                        throw;
                    }
                    return Ok(BuildResponse(entity)); // 200
                }
            }
        }

        #endregion

        #region Methods that remove objects

        /// <summary>
        /// Removes the unique Entity that is identified by the specified EntityId
        /// </summary>
        /// <param name="entityId"></param>
        /// <returns></returns>
        [HttpDelete("{entityId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteEntityAsync(int entityId)
        {
            DbEntities.Entity entity = await (Repo.GetByEntityIdAsync(entityId));
            if (entity == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Remove(entity);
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
