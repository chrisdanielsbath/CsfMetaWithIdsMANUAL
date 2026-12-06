/****************************
 * CsfMetaWithIdsDbDomainUnitOfWork.Auto.cs
 ****************************/
using CsfMetaWithIds.Common.Domain;
using CsfMetaWithIds.CsfMetaWithIdsDb.DomainRepositories;
using CsfMetaWithIds.CsfMetaWithIdsDb.DomainRepositoryInterfaces;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using DomainModels = CsfMetaWithIds.Domain;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Domain Unit Of Work for the CsfMetaWithIds model
    /// </summary>
    public partial class CsfMetaWithIdsDbDomainUnitOfWork
        : DomainUnitOfWork<ICsfMetaWithIdsDbBlueprintUnitOfWork>,
        ICsfMetaWithIdsDbDomainUnitOfWork<ICsfMetaWithIdsDbBlueprintUnitOfWork>
    {

        #region Constructors
        public CsfMetaWithIdsDbDomainUnitOfWork(ICsfMetaWithIdsDbBlueprintUnitOfWork blueprintUnitOfWork)
            : base (blueprintUnitOfWork)
        {
            Models = new ModelDomainRepository(this, blueprintUnitOfWork.ModelAggregates);
        }

        #endregion

        #region Instance Properties
        public IModelDomainRepository Models { get; private set; }

        #endregion

        #region Static Variables

        // The mapper to be used when converting to blueprint objects
        private static IMapper toBlueprintMapper;

        // The mapper to be used when converting from blueprint objects
        private static IMapper fromBlueprintMapper;

        #endregion

        #region Static Properties

        /// <summary>
        /// The LoggerFactory to be used within mappers
        /// </summary>
        public static ILoggerFactory LoggerFactory { get; set; } = new LoggerFactory();

        #endregion

        #region Instance Properties that must be implemented separately within each concrete class

        /// <summary>
        /// The mapper to be used when converting to blueprint objects
        /// </summary>
        public override IMapper ToBlueprintMapper
        {
            get
            {
                if (toBlueprintMapper == null)
                {
                    MapperConfiguration config = new MapperConfiguration(cfg =>
                        {
                            cfg.CreateMap<DomainModels.BusinessIndexField, BlueprintModels.BusinessIndexField>();
                            cfg.CreateMap<DomainModels.BusinessRelationshipField, BlueprintModels.BusinessRelationshipField>();
                            cfg.CreateMap<DomainModels.DataType, BlueprintModels.DataType>();
                            cfg.CreateMap<DomainModels.Domain, BlueprintModels.Domain>();
                            cfg.CreateMap<DomainModels.Entity, BlueprintModels.Entity>();
                            cfg.CreateMap<DomainModels.EntityIncludePath, BlueprintModels.EntityIncludePath>();
                            cfg.CreateMap<DomainModels.Enumeration, BlueprintModels.Enumeration>();
                            cfg.CreateMap<DomainModels.EnumerationMember, BlueprintModels.EnumerationMember>();
                            cfg.CreateMap<DomainModels.Field, BlueprintModels.Field>();
                            cfg.CreateMap<DomainModels.FieldFamily, BlueprintModels.FieldFamily>();
                            cfg.CreateMap<DomainModels.Index, BlueprintModels.Index>();
                            cfg.CreateMap<DomainModels.IndexField, BlueprintModels.IndexField>();
                            cfg.CreateMap<DomainModels.LogicalBusinessIndexField, BlueprintModels.LogicalBusinessIndexField>();
                            cfg.CreateMap<DomainModels.LogicalBusinessRelationshipField, BlueprintModels.LogicalBusinessRelationshipField>();
                            cfg.CreateMap<DomainModels.LogicalIndexField, BlueprintModels.LogicalIndexField>();
                            cfg.CreateMap<DomainModels.LogicalRelationshipField, BlueprintModels.LogicalRelationshipField>();
                            cfg.CreateMap<DomainModels.Model, BlueprintModels.Model>();
                            cfg.CreateMap<DomainModels.Relationship, BlueprintModels.Relationship>();
                            cfg.CreateMap<DomainModels.RelationshipField, BlueprintModels.RelationshipField>();
                            cfg.CreateMap<DomainModels.SubType, BlueprintModels.SubType>();
                            cfg.CreateMap<DomainModels.SubTypeFieldFamily, BlueprintModels.SubTypeFieldFamily>();
                        },
                        LoggerFactory);
                    toBlueprintMapper = config.CreateMapper();
                }
                return (toBlueprintMapper);
            }
        }

        /// <summary>
        /// The mapper to be used when converting from blueprint objects
        /// </summary>
        public override IMapper FromBlueprintMapper
        {
            get
            {
                if (fromBlueprintMapper == null)
                {
                    MapperConfiguration config = new MapperConfiguration(cfg =>
                        {
                            cfg.CreateMap<BlueprintModels.BusinessIndexField, DomainModels.BusinessIndexField>();
                            cfg.CreateMap<BlueprintModels.BusinessRelationshipField, DomainModels.BusinessRelationshipField>();
                            cfg.CreateMap<BlueprintModels.DataType, DomainModels.DataType>();
                            cfg.CreateMap<BlueprintModels.Domain, DomainModels.Domain>();
                            cfg.CreateMap<BlueprintModels.Entity, DomainModels.Entity>();
                            cfg.CreateMap<BlueprintModels.EntityIncludePath, DomainModels.EntityIncludePath>();
                            cfg.CreateMap<BlueprintModels.Enumeration, DomainModels.Enumeration>();
                            cfg.CreateMap<BlueprintModels.EnumerationMember, DomainModels.EnumerationMember>();
                            cfg.CreateMap<BlueprintModels.Field, DomainModels.Field>();
                            cfg.CreateMap<BlueprintModels.FieldFamily, DomainModels.FieldFamily>();
                            cfg.CreateMap<BlueprintModels.Index, DomainModels.Index>();
                            cfg.CreateMap<BlueprintModels.IndexField, DomainModels.IndexField>();
                            cfg.CreateMap<BlueprintModels.LogicalBusinessIndexField, DomainModels.LogicalBusinessIndexField>();
                            cfg.CreateMap<BlueprintModels.LogicalBusinessRelationshipField, DomainModels.LogicalBusinessRelationshipField>();
                            cfg.CreateMap<BlueprintModels.LogicalIndexField, DomainModels.LogicalIndexField>();
                            cfg.CreateMap<BlueprintModels.LogicalRelationshipField, DomainModels.LogicalRelationshipField>();
                            cfg.CreateMap<BlueprintModels.Model, DomainModels.Model>();
                            cfg.CreateMap<BlueprintModels.Relationship, DomainModels.Relationship>();
                            cfg.CreateMap<BlueprintModels.RelationshipField, DomainModels.RelationshipField>();
                            cfg.CreateMap<BlueprintModels.SubType, DomainModels.SubType>();
                            cfg.CreateMap<BlueprintModels.SubTypeFieldFamily, DomainModels.SubTypeFieldFamily>();
                        },
                        LoggerFactory);
                    fromBlueprintMapper = config.CreateMapper();
                }
                return (fromBlueprintMapper);
                
            }
        }

        #endregion
    }
}
