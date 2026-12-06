/****************************
 * DomainModelsController.Auto.cs
 ****************************/
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DomainModels = CsfMetaWithIds.Domain;
using CsfMetaWithIds.DomainDtos;
using CsfMetaWithIds.Services;
using CsfMetaWithIds.CsfMetaWithIdsDb.DomainRepositoryInterfaces;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.DomainWebApi.Controllers
{
    /// <summary>
    /// WebApi Controller class for the <see cref="DomainModels.Model" /> aggregate
    /// </summary>
    [Route("api/DomainModels")]
    [ApiController]
    public partial class DomainModelsController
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
        /// creates a new instance of the DomainModelsController class
        /// </summary>
        /// <param name="domainUnitOfWork">the unit of work from which aggregates will be retrieved</param>
        public DomainModelsController(ICsfMetaWithIdsDbDomainUnitOfWork domainUnitOfWork)
        {
            UnitOfWork = domainUnitOfWork;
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
        private ICsfMetaWithIdsDbDomainUnitOfWork UnitOfWork { get; }

        /// <summary>
        /// the repository through which to access data
        /// </summary>
        private IModelDomainRepository Repo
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
                            cfg.CreateMap<DomainModels.Model, ModelDto>();
                            cfg.CreateMap<DomainModels.DataType, DataTypeDto>();
                            cfg.CreateMap<DomainModels.Enumeration, EnumerationDto>();
                            cfg.CreateMap<DomainModels.EnumerationMember, EnumerationMemberDto>();
                            cfg.CreateMap<DomainModels.Domain, DomainDto>();
                            cfg.CreateMap<DomainModels.Entity, EntityDto>();
                            cfg.CreateMap<DomainModels.EntityIncludePath, EntityIncludePathDto>();
                            cfg.CreateMap<DomainModels.FieldFamily, FieldFamilyDto>();
                            cfg.CreateMap<DomainModels.SubType, SubTypeDto>();
                            cfg.CreateMap<DomainModels.SubTypeFieldFamily, SubTypeFieldFamilyDto>();
                            cfg.CreateMap<DomainModels.Field, FieldDto>();
                            cfg.CreateMap<DomainModels.Index, IndexDto>();
                            cfg.CreateMap<DomainModels.IndexField, IndexFieldDto>();
                            cfg.CreateMap<DomainModels.LogicalIndexField, LogicalIndexFieldDto>();
                            cfg.CreateMap<DomainModels.LogicalBusinessIndexField, LogicalBusinessIndexFieldDto>();
                            cfg.CreateMap<DomainModels.BusinessIndexField, BusinessIndexFieldDto>();
                            cfg.CreateMap<DomainModels.Relationship, RelationshipDto>();
                            cfg.CreateMap<DomainModels.RelationshipField, RelationshipFieldDto>();
                            cfg.CreateMap<DomainModels.LogicalRelationshipField, LogicalRelationshipFieldDto>();
                            cfg.CreateMap<DomainModels.LogicalBusinessRelationshipField, LogicalBusinessRelationshipFieldDto>();
                            cfg.CreateMap<DomainModels.BusinessRelationshipField, BusinessRelationshipFieldDto>();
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
                            cfg.CreateMap<ModelDto, DomainModels.Model>();
                            cfg.CreateMap<DataTypeDto, DomainModels.DataType>();
                            cfg.CreateMap<EnumerationDto, DomainModels.Enumeration>();
                            cfg.CreateMap<EnumerationMemberDto, DomainModels.EnumerationMember>();
                            cfg.CreateMap<DomainDto, DomainModels.Domain>();
                            cfg.CreateMap<EntityDto, DomainModels.Entity>();
                            cfg.CreateMap<EntityIncludePathDto, DomainModels.EntityIncludePath>();
                            cfg.CreateMap<FieldFamilyDto, DomainModels.FieldFamily>();
                            cfg.CreateMap<SubTypeDto, DomainModels.SubType>();
                            cfg.CreateMap<SubTypeFieldFamilyDto, DomainModels.SubTypeFieldFamily>();
                            cfg.CreateMap<FieldDto, DomainModels.Field>();
                            cfg.CreateMap<IndexDto, DomainModels.Index>();
                            cfg.CreateMap<IndexFieldDto, DomainModels.IndexField>();
                            cfg.CreateMap<LogicalIndexFieldDto, DomainModels.LogicalIndexField>();
                            cfg.CreateMap<LogicalBusinessIndexFieldDto, DomainModels.LogicalBusinessIndexField>();
                            cfg.CreateMap<BusinessIndexFieldDto, DomainModels.BusinessIndexField>();
                            cfg.CreateMap<RelationshipDto, DomainModels.Relationship>();
                            cfg.CreateMap<RelationshipFieldDto, DomainModels.RelationshipField>();
                            cfg.CreateMap<LogicalRelationshipFieldDto, DomainModels.LogicalRelationshipField>();
                            cfg.CreateMap<LogicalBusinessRelationshipFieldDto, DomainModels.LogicalBusinessRelationshipField>();
                            cfg.CreateMap<BusinessRelationshipFieldDto, DomainModels.BusinessRelationshipField>();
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
        /// Maps from Domain Objects to Dtos
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private ModelDto MapToDto(DomainModels.Model model)
        {
            return ToDtoMapper.Map<ModelDto>(model);
        }

        /// <summary>
        /// Maps from Domain Objects to Dtos
        /// </summary>
        /// <param name="models"></param>
        /// <returns></returns>
        private IEnumerable<ModelDto> MapToDto(IEnumerable<DomainModels.Model> models)
        {
            return ToDtoMapper.Map<IEnumerable<ModelDto>>(models);
        }

        /// <summary>
        /// Maps from Dtos to Domain Objects
        /// </summary>
        /// <param name="modelDto"></param>
        /// <returns></returns>
        private DomainModels.Model MapFromDto(ModelDto modelDto)
        {
            return FromDtoMapper.Map<DomainModels.Model>(modelDto);
        }

        /// <summary>
        /// Maps from Dtos to Domain Objects
        /// </summary>
        /// <param name="modelDtos"></param>
        /// <returns></returns>
        private IEnumerable<DomainModels.Model> MapFromDto(IEnumerable<ModelDto> modelDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DomainModels.Model>>(modelDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private ResponseWrapper<ModelDto> BuildResponse(DomainModels.Model model)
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
            IEnumerable<DomainModels.Model> models,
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
        /// Gets the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        [HttpGet("{modelName}")]
        [ProducesResponseType(typeof(ResponseWrapper<DomainModels.Model>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByModelNameAsync(string modelName)
        {
            DomainModels.Model model = await (Repo.GetByModelNameAsync(modelName));
            if (model == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(model)); // 200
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
        [ProducesResponseType(typeof(ResponseWrapper<DomainModels.Model>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateModelAsync(ModelDto modelDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DomainModels.Model model = MapFromDto(modelDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    await Repo.AddAsync(model);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + model.ModelName.ToString()),
                    BuildResponse(model)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="modelDto"></param>
        /// <returns></returns>
        [HttpPut("{modelName}")]
        [ProducesResponseType(typeof(ResponseWrapper<DomainModels.Model>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateModelAsync(
            string modelName,
            ModelDto modelDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DomainModels.Model model = await (Repo.GetByModelNameAsync(modelName));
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
        /// Removes the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        [HttpDelete("{modelName}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteModelAsync(string modelName)
        {
            DomainModels.Model model = await (Repo.GetByModelNameAsync(modelName));
            if (model == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    await Repo.RemoveAsync(model);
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
