/****************************
 * DomainsController.Auto.cs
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
    /// WebApi Controller class for the <see cref="Domain" /> entity
    /// </summary>
    [Route("api/Domains")]
    [ApiController]
    public partial class DomainsController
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
        /// creates a new instance of the DomainsController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public DomainsController(CsfMetaWithIdsDbContext dbContext)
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
        private IDomainRepository Repo
        {
            get
            {
                return UnitOfWork.Domains;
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
                            cfg.CreateMap<DbEntities.Domain, DomainDto>();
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
                            cfg.CreateMap<DomainDto, DbEntities.Domain>();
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
        /// <param name="domain"></param>
        /// <returns></returns>
        private DomainDto MapToDto(DbEntities.Domain domain)
        {
            return ToDtoMapper.Map<DomainDto>(domain);
        }

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="domains"></param>
        /// <returns></returns>
        private IEnumerable<DomainDto> MapToDto(IEnumerable<DbEntities.Domain> domains)
        {
            return ToDtoMapper.Map<IEnumerable<DomainDto>>(domains);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="domainDto"></param>
        /// <returns></returns>
        private DbEntities.Domain MapFromDto(DomainDto domainDto)
        {
            return FromDtoMapper.Map<DbEntities.Domain>(domainDto);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="domainDtos"></param>
        /// <returns></returns>
        private IEnumerable<DbEntities.Domain> MapFromDto(IEnumerable<DomainDto> domainDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DbEntities.Domain>>(domainDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="domain"></param>
        /// <returns></returns>
        private ResponseWrapper<DomainDto> BuildResponse(DbEntities.Domain domain)
        {
            return new ResponseWrapper<DomainDto>(MapToDto(domain));
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="domains"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private ResponseWrapper<IEnumerable<DomainDto>> BuildResponse(
            IEnumerable<DbEntities.Domain> domains,
            int pageNumber,
            int pageSize)
        {
            return new PagedResponseWrapper<IEnumerable<DomainDto>>(
                    MapToDto(domains),
                    pageNumber,
                    pageSize);
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Domain that is identified by the specified DomainId
        /// </summary>
        /// <param name="domainId"></param>
        /// <returns></returns>
        [HttpGet("{domainId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.Domain>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByDomainIdAsync(int domainId)
        {
            DbEntities.Domain domain = await (Repo.GetRichEntityByDomainIdAsync(domainId));
            if (domain == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(domain)); // 200
            }
        }

        /// <summary>
        /// Gets all Domain items
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseWrapper<IEnumerable<DbEntities.Domain>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter)
        {
            IEnumerable<DbEntities.Domain> domains = await (Repo.FindAsync(
                    domain => true,
                    domain => domain.DomainId,
                    filter.PageNumber,
                    filter.PageSize));
            if (domains == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(domains, filter.PageNumber, filter.PageSize)); // 200
            }
        }

        #endregion

        #region Methods that add objects

        /// <summary>
        /// Adds a new Domain
        /// </summary>
        /// <param name="domainDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.Domain>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateDomainAsync(DomainDto domainDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.Domain domain = MapFromDto(domainDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Add(domain);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + domain.DomainId.ToString()),
                    BuildResponse(domain)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique Domain that is identified by the specified DomainId
        /// </summary>
        /// <param name="domainId"></param>
        /// <param name="domainDto"></param>
        /// <returns></returns>
        [HttpPut("{domainId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.Domain>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateDomainAsync(
            int domainId,
            DomainDto domainDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.Domain domain = await (Repo.GetByDomainIdAsync(domainId));
                if (domain == null)
                {
                    return NotFound(); // 404
                }
                else
                {
                    domain = MapFromDto(domainDto);
                    await UnitOfWork.BeginTransactionAsync();
                    try
                    {
                        await Repo.UpdateAsync(domain);
                        await UnitOfWork.CompleteAsync();
                    }
                    catch
                    {
                        await UnitOfWork.RollbackAsync();
                        throw;
                    }
                    return Ok(BuildResponse(domain)); // 200
                }
            }
        }

        #endregion

        #region Methods that remove objects

        /// <summary>
        /// Removes the unique Domain that is identified by the specified DomainId
        /// </summary>
        /// <param name="domainId"></param>
        /// <returns></returns>
        [HttpDelete("{domainId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteDomainAsync(int domainId)
        {
            DbEntities.Domain domain = await (Repo.GetByDomainIdAsync(domainId));
            if (domain == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Remove(domain);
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
