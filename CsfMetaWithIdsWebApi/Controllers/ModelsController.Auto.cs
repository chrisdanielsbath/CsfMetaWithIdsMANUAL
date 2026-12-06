/****************************
 * ModelsController.Auto.cs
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
    /// WebApi Controller class for the <see cref="Model" /> entity
    /// </summary>
    [Route("api/Models")]
    [ApiController]
    public partial class ModelsController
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
        /// creates a new instance of the ModelsController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public ModelsController(CsfMetaWithIdsDbContext dbContext)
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
        private IModelRepository Repo
        {
            get
            {
                return UnitOfWork.Models;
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
                            cfg.CreateMap<DbEntities.Model, ModelDto>();
                            cfg.CreateMap<DbEntities.DataType, DataTypeLiteDto>();
                            cfg.CreateMap<DbEntities.Enumeration, EnumerationLiteDto>();
                            cfg.CreateMap<DbEntities.EnumerationMember, EnumerationMemberLiteDto>();
                            cfg.CreateMap<DbEntities.Domain, DomainLiteDto>();
                            cfg.CreateMap<DbEntities.Entity, EntityLiteDto>();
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
                            cfg.CreateMap<DbEntities.Relationship, RelationshipLiteDto>();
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
                            cfg.CreateMap<ModelDto, DbEntities.Model>();
                            cfg.CreateMap<DataTypeLiteDto, DbEntities.DataType>();
                            cfg.CreateMap<EnumerationLiteDto, DbEntities.Enumeration>();
                            cfg.CreateMap<EnumerationMemberLiteDto, DbEntities.EnumerationMember>();
                            cfg.CreateMap<DomainLiteDto, DbEntities.Domain>();
                            cfg.CreateMap<EntityLiteDto, DbEntities.Entity>();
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
                            cfg.CreateMap<RelationshipLiteDto, DbEntities.Relationship>();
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
        /// <param name="model"></param>
        /// <returns></returns>
        private ModelDto MapToDto(DbEntities.Model model)
        {
            return ToDtoMapper.Map<ModelDto>(model);
        }

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="models"></param>
        /// <returns></returns>
        private IEnumerable<ModelDto> MapToDto(IEnumerable<DbEntities.Model> models)
        {
            return ToDtoMapper.Map<IEnumerable<ModelDto>>(models);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="modelDto"></param>
        /// <returns></returns>
        private DbEntities.Model MapFromDto(ModelDto modelDto)
        {
            return FromDtoMapper.Map<DbEntities.Model>(modelDto);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="modelDtos"></param>
        /// <returns></returns>
        private IEnumerable<DbEntities.Model> MapFromDto(IEnumerable<ModelDto> modelDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DbEntities.Model>>(modelDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private ResponseWrapper<ModelDto> BuildResponse(DbEntities.Model model)
        {
            return new ResponseWrapper<ModelDto>(MapToDto(model));
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="models"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private ResponseWrapper<IEnumerable<ModelDto>> BuildResponse(
            IEnumerable<DbEntities.Model> models,
            int pageNumber,
            int pageSize)
        {
            return new PagedResponseWrapper<IEnumerable<ModelDto>>(
                    MapToDto(models),
                    pageNumber,
                    pageSize);
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [HttpGet("{modelId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.Model>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByModelIdAsync(int modelId)
        {
            DbEntities.Model model = await (Repo.GetRichEntityByModelIdAsync(modelId));
            if (model == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(model)); // 200
            }
        }

        /// <summary>
        /// Gets all Model items
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseWrapper<IEnumerable<DbEntities.Model>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter)
        {
            IEnumerable<DbEntities.Model> models = await (Repo.FindAsync(
                    model => true,
                    model => model.ModelId,
                    filter.PageNumber,
                    filter.PageSize));
            if (models == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(models, filter.PageNumber, filter.PageSize)); // 200
            }
        }

        #endregion

        #region Methods that add objects

        /// <summary>
        /// Adds a new Model
        /// </summary>
        /// <param name="modelDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.Model>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateModelAsync(ModelDto modelDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.Model model = MapFromDto(modelDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Add(model);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + model.ModelId.ToString()),
                    BuildResponse(model)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique Model that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="modelDto"></param>
        /// <returns></returns>
        [HttpPut("{modelId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.Model>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateModelAsync(
            int modelId,
            ModelDto modelDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.Model model = await (Repo.GetByModelIdAsync(modelId));
                if (model == null)
                {
                    return NotFound(); // 404
                }
                else
                {
                    model = MapFromDto(modelDto);
                    await UnitOfWork.BeginTransactionAsync();
                    try
                    {
                        await Repo.UpdateAsync(model);
                        await UnitOfWork.CompleteAsync();
                    }
                    catch
                    {
                        await UnitOfWork.RollbackAsync();
                        throw;
                    }
                    return Ok(BuildResponse(model)); // 200
                }
            }
        }

        #endregion

        #region Methods that remove objects

        /// <summary>
        /// Removes the unique Model that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [HttpDelete("{modelId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteModelAsync(int modelId)
        {
            DbEntities.Model model = await (Repo.GetByModelIdAsync(modelId));
            if (model == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Remove(model);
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
