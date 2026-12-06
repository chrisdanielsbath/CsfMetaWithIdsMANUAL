/****************************
 * EntityIncludePathsController.Auto.cs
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
    /// WebApi Controller class for the <see cref="EntityIncludePath" /> entity
    /// </summary>
    [Route("api/EntityIncludePaths")]
    [ApiController]
    public partial class EntityIncludePathsController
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
        /// creates a new instance of the EntityIncludePathsController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public EntityIncludePathsController(CsfMetaWithIdsDbContext dbContext)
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
        private IEntityIncludePathRepository Repo
        {
            get
            {
                return UnitOfWork.EntityIncludePaths;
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
                            cfg.CreateMap<DbEntities.EntityIncludePath, EntityIncludePathDto>();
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
                            cfg.CreateMap<EntityIncludePathDto, DbEntities.EntityIncludePath>();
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
        /// <param name="entityIncludePath"></param>
        /// <returns></returns>
        private EntityIncludePathDto MapToDto(DbEntities.EntityIncludePath entityIncludePath)
        {
            return ToDtoMapper.Map<EntityIncludePathDto>(entityIncludePath);
        }

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="entityIncludePaths"></param>
        /// <returns></returns>
        private IEnumerable<EntityIncludePathDto> MapToDto(IEnumerable<DbEntities.EntityIncludePath> entityIncludePaths)
        {
            return ToDtoMapper.Map<IEnumerable<EntityIncludePathDto>>(entityIncludePaths);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="entityIncludePathDto"></param>
        /// <returns></returns>
        private DbEntities.EntityIncludePath MapFromDto(EntityIncludePathDto entityIncludePathDto)
        {
            return FromDtoMapper.Map<DbEntities.EntityIncludePath>(entityIncludePathDto);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="entityIncludePathDtos"></param>
        /// <returns></returns>
        private IEnumerable<DbEntities.EntityIncludePath> MapFromDto(IEnumerable<EntityIncludePathDto> entityIncludePathDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DbEntities.EntityIncludePath>>(entityIncludePathDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="entityIncludePath"></param>
        /// <returns></returns>
        private ResponseWrapper<EntityIncludePathDto> BuildResponse(DbEntities.EntityIncludePath entityIncludePath)
        {
            return new ResponseWrapper<EntityIncludePathDto>(MapToDto(entityIncludePath));
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="entityIncludePaths"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private ResponseWrapper<IEnumerable<EntityIncludePathDto>> BuildResponse(
            IEnumerable<DbEntities.EntityIncludePath> entityIncludePaths,
            int pageNumber,
            int pageSize)
        {
            return new PagedResponseWrapper<IEnumerable<EntityIncludePathDto>>(
                    MapToDto(entityIncludePaths),
                    pageNumber,
                    pageSize);
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified EntityIncludePathId
        /// </summary>
        /// <param name="entityIncludePathId"></param>
        /// <returns></returns>
        [HttpGet("{entityIncludePathId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.EntityIncludePath>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByEntityIncludePathIdAsync(int entityIncludePathId)
        {
            DbEntities.EntityIncludePath entityIncludePath = await (Repo.GetRichEntityByEntityIncludePathIdAsync(entityIncludePathId));
            if (entityIncludePath == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(entityIncludePath)); // 200
            }
        }

        /// <summary>
        /// Gets all EntityIncludePath items
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseWrapper<IEnumerable<DbEntities.EntityIncludePath>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter)
        {
            IEnumerable<DbEntities.EntityIncludePath> entityIncludePaths = await (Repo.FindAsync(
                    entityIncludePath => true,
                    entityIncludePath => entityIncludePath.EntityIncludePathId,
                    filter.PageNumber,
                    filter.PageSize));
            if (entityIncludePaths == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(entityIncludePaths, filter.PageNumber, filter.PageSize)); // 200
            }
        }

        #endregion

        #region Methods that add objects

        /// <summary>
        /// Adds a new EntityIncludePath
        /// </summary>
        /// <param name="entityIncludePathDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.EntityIncludePath>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateEntityIncludePathAsync(EntityIncludePathDto entityIncludePathDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.EntityIncludePath entityIncludePath = MapFromDto(entityIncludePathDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Add(entityIncludePath);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + entityIncludePath.EntityIncludePathId.ToString()),
                    BuildResponse(entityIncludePath)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique EntityIncludePath that is identified by the specified EntityIncludePathId
        /// </summary>
        /// <param name="entityIncludePathId"></param>
        /// <param name="entityIncludePathDto"></param>
        /// <returns></returns>
        [HttpPut("{entityIncludePathId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.EntityIncludePath>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateEntityIncludePathAsync(
            int entityIncludePathId,
            EntityIncludePathDto entityIncludePathDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.EntityIncludePath entityIncludePath = await (Repo.GetByEntityIncludePathIdAsync(entityIncludePathId));
                if (entityIncludePath == null)
                {
                    return NotFound(); // 404
                }
                else
                {
                    entityIncludePath = MapFromDto(entityIncludePathDto);
                    await UnitOfWork.BeginTransactionAsync();
                    try
                    {
                        await Repo.UpdateAsync(entityIncludePath);
                        await UnitOfWork.CompleteAsync();
                    }
                    catch
                    {
                        await UnitOfWork.RollbackAsync();
                        throw;
                    }
                    return Ok(BuildResponse(entityIncludePath)); // 200
                }
            }
        }

        #endregion

        #region Methods that remove objects

        /// <summary>
        /// Removes the unique EntityIncludePath that is identified by the specified EntityIncludePathId
        /// </summary>
        /// <param name="entityIncludePathId"></param>
        /// <returns></returns>
        [HttpDelete("{entityIncludePathId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteEntityIncludePathAsync(int entityIncludePathId)
        {
            DbEntities.EntityIncludePath entityIncludePath = await (Repo.GetByEntityIncludePathIdAsync(entityIncludePathId));
            if (entityIncludePath == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Remove(entityIncludePath);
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
