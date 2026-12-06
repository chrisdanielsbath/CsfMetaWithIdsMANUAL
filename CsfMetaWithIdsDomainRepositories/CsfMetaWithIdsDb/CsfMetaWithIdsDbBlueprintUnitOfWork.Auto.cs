/****************************
 * CsfMetaWithIdsDbBlueprintUnitOfWork.Auto.cs
 ****************************/
using CsfMetaWithIds.Common.Blueprint;
using CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositories;
using CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintAggregateRepositories;
using CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using AutoMapper;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Blueprint Unit Of Work for the CsfMetaWithIds model
    /// </summary>
    public partial class CsfMetaWithIdsDbBlueprintUnitOfWork
        : BlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork>,
        ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork>
    {

        #region Constructors
        public CsfMetaWithIdsDbBlueprintUnitOfWork(ICsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
            BusinessIndexFields = new BusinessIndexFieldBlueprintRepository(this, dbUnitOfWork.BusinessIndexFields);
            BusinessRelationshipFields = new BusinessRelationshipFieldBlueprintRepository(this, dbUnitOfWork.BusinessRelationshipFields);
            DataTypes = new DataTypeBlueprintRepository(this, dbUnitOfWork.DataTypes);
            Domains = new DomainBlueprintRepository(this, dbUnitOfWork.Domains);
            Entities = new EntityBlueprintRepository(this, dbUnitOfWork.Entities);
            EntityIncludePaths = new EntityIncludePathBlueprintRepository(this, dbUnitOfWork.EntityIncludePaths);
            Enumerations = new EnumerationBlueprintRepository(this, dbUnitOfWork.Enumerations);
            EnumerationMembers = new EnumerationMemberBlueprintRepository(this, dbUnitOfWork.EnumerationMembers);
            Fields = new FieldBlueprintRepository(this, dbUnitOfWork.Fields);
            FieldFamilies = new FieldFamilyBlueprintRepository(this, dbUnitOfWork.FieldFamilies);
            Indexes = new IndexBlueprintRepository(this, dbUnitOfWork.Indexes);
            IndexFields = new IndexFieldBlueprintRepository(this, dbUnitOfWork.IndexFields);
            LogicalBusinessIndexFields = new LogicalBusinessIndexFieldBlueprintRepository(this, dbUnitOfWork.LogicalBusinessIndexFields);
            LogicalBusinessRelationshipFields = new LogicalBusinessRelationshipFieldBlueprintRepository(this, dbUnitOfWork.LogicalBusinessRelationshipFields);
            LogicalIndexFields = new LogicalIndexFieldBlueprintRepository(this, dbUnitOfWork.LogicalIndexFields);
            LogicalRelationshipFields = new LogicalRelationshipFieldBlueprintRepository(this, dbUnitOfWork.LogicalRelationshipFields);
            Models = new ModelBlueprintRepository(this, dbUnitOfWork.Models);
            Relationships = new RelationshipBlueprintRepository(this, dbUnitOfWork.Relationships);
            RelationshipFields = new RelationshipFieldBlueprintRepository(this, dbUnitOfWork.RelationshipFields);
            SubTypes = new SubTypeBlueprintRepository(this, dbUnitOfWork.SubTypes);
            SubTypeFieldFamilies = new SubTypeFieldFamilyBlueprintRepository(this, dbUnitOfWork.SubTypeFieldFamilies);
            ModelAggregates = new ModelBlueprintAggregateRepository(Models);
        }

        #endregion

        #region Instance Properties
        public IBusinessIndexFieldBlueprintRepository BusinessIndexFields { get; private set; }
        public IBusinessRelationshipFieldBlueprintRepository BusinessRelationshipFields { get; private set; }
        public IDataTypeBlueprintRepository DataTypes { get; private set; }
        public IDomainBlueprintRepository Domains { get; private set; }
        public IEntityBlueprintRepository Entities { get; private set; }
        public IEntityIncludePathBlueprintRepository EntityIncludePaths { get; private set; }
        public IEnumerationBlueprintRepository Enumerations { get; private set; }
        public IEnumerationMemberBlueprintRepository EnumerationMembers { get; private set; }
        public IFieldBlueprintRepository Fields { get; private set; }
        public IFieldFamilyBlueprintRepository FieldFamilies { get; private set; }
        public IIndexBlueprintRepository Indexes { get; private set; }
        public IIndexFieldBlueprintRepository IndexFields { get; private set; }
        public ILogicalBusinessIndexFieldBlueprintRepository LogicalBusinessIndexFields { get; private set; }
        public ILogicalBusinessRelationshipFieldBlueprintRepository LogicalBusinessRelationshipFields { get; private set; }
        public ILogicalIndexFieldBlueprintRepository LogicalIndexFields { get; private set; }
        public ILogicalRelationshipFieldBlueprintRepository LogicalRelationshipFields { get; private set; }
        public IModelBlueprintRepository Models { get; private set; }
        public IRelationshipBlueprintRepository Relationships { get; private set; }
        public IRelationshipFieldBlueprintRepository RelationshipFields { get; private set; }
        public ISubTypeBlueprintRepository SubTypes { get; private set; }
        public ISubTypeFieldFamilyBlueprintRepository SubTypeFieldFamilies { get; private set; }
        public IModelBlueprintAggregateRepository ModelAggregates { get; private set; }

        #endregion

        #region Static Variables

        // The mapper to be used when converting to Entities
        public static IMapper toEntityMapper;

        // The mapper to be used when converting from Entities
        public static IMapper fromEntityMapper;

        // The mapper to be used when converting to Entity/Blueprint pairs
        public static IMapper toEntityBlueprintPairMapper;

        // The mapper to be used when converting from Entity/Blueprint pairs
        public static IMapper fromEntityBlueprintPairMapper;

        #endregion

        #region Static Properties

        /// <summary>
        /// The LoggerFactory to be used within mappers
        /// </summary>
        public static ILoggerFactory LoggerFactory { get; set; } = new LoggerFactory();

        #endregion

        #region Instance Properties that must be implemented separately within each concrete class

        /// <summary>
        /// The mapper to be used when converting to Entities
        /// </summary>
        public override IMapper ToEntityMapper
        {
            get
            {
                if (toEntityMapper == null)
                {
                    MapperConfiguration config = new MapperConfiguration(cfg =>
                        {
                            cfg.CreateMap<BlueprintModels.BusinessIndexField, DbEntities.BusinessIndexField>();
                            cfg.CreateMap<BlueprintModels.BusinessRelationshipField, DbEntities.BusinessRelationshipField>();
                            cfg.CreateMap<BlueprintModels.DataType, DbEntities.DataType>();
                            cfg.CreateMap<BlueprintModels.Domain, DbEntities.Domain>();
                            cfg.CreateMap<BlueprintModels.Entity, DbEntities.Entity>();
                            cfg.CreateMap<BlueprintModels.EntityIncludePath, DbEntities.EntityIncludePath>();
                            cfg.CreateMap<BlueprintModels.Enumeration, DbEntities.Enumeration>();
                            cfg.CreateMap<BlueprintModels.EnumerationMember, DbEntities.EnumerationMember>();
                            cfg.CreateMap<BlueprintModels.Field, DbEntities.Field>();
                            cfg.CreateMap<BlueprintModels.FieldFamily, DbEntities.FieldFamily>();
                            cfg.CreateMap<BlueprintModels.Index, DbEntities.Index>();
                            cfg.CreateMap<BlueprintModels.IndexField, DbEntities.IndexField>();
                            cfg.CreateMap<BlueprintModels.LogicalBusinessIndexField, DbEntities.LogicalBusinessIndexField>();
                            cfg.CreateMap<BlueprintModels.LogicalBusinessRelationshipField, DbEntities.LogicalBusinessRelationshipField>();
                            cfg.CreateMap<BlueprintModels.LogicalIndexField, DbEntities.LogicalIndexField>();
                            cfg.CreateMap<BlueprintModels.LogicalRelationshipField, DbEntities.LogicalRelationshipField>();
                            cfg.CreateMap<BlueprintModels.Model, DbEntities.Model>();
                            cfg.CreateMap<BlueprintModels.Relationship, DbEntities.Relationship>();
                            cfg.CreateMap<BlueprintModels.RelationshipField, DbEntities.RelationshipField>();
                            cfg.CreateMap<BlueprintModels.SubType, DbEntities.SubType>();
                            cfg.CreateMap<BlueprintModels.SubTypeFieldFamily, DbEntities.SubTypeFieldFamily>();
                        },
                        LoggerFactory);
                    toEntityMapper = config.CreateMapper();
                }
                return (toEntityMapper);
            }
        }

        /// <summary>
        /// The mapper to be used when converting from Entities
        /// </summary>
        public override IMapper FromEntityMapper
        {
            get
            {
                if (fromEntityMapper == null)
                {
                    MapperConfiguration config = new MapperConfiguration(cfg =>
                        {
                            cfg.CreateMap<DbEntities.BusinessIndexField, BlueprintModels.BusinessIndexField>();
                            cfg.CreateMap<DbEntities.BusinessRelationshipField, BlueprintModels.BusinessRelationshipField>();
                            cfg.CreateMap<DbEntities.DataType, BlueprintModels.DataType>();
                            cfg.CreateMap<DbEntities.Domain, BlueprintModels.Domain>();
                            cfg.CreateMap<DbEntities.Entity, BlueprintModels.Entity>();
                            cfg.CreateMap<DbEntities.EntityIncludePath, BlueprintModels.EntityIncludePath>();
                            cfg.CreateMap<DbEntities.Enumeration, BlueprintModels.Enumeration>();
                            cfg.CreateMap<DbEntities.EnumerationMember, BlueprintModels.EnumerationMember>();
                            cfg.CreateMap<DbEntities.Field, BlueprintModels.Field>();
                            cfg.CreateMap<DbEntities.FieldFamily, BlueprintModels.FieldFamily>();
                            cfg.CreateMap<DbEntities.Index, BlueprintModels.Index>();
                            cfg.CreateMap<DbEntities.IndexField, BlueprintModels.IndexField>();
                            cfg.CreateMap<DbEntities.LogicalBusinessIndexField, BlueprintModels.LogicalBusinessIndexField>();
                            cfg.CreateMap<DbEntities.LogicalBusinessRelationshipField, BlueprintModels.LogicalBusinessRelationshipField>();
                            cfg.CreateMap<DbEntities.LogicalIndexField, BlueprintModels.LogicalIndexField>();
                            cfg.CreateMap<DbEntities.LogicalRelationshipField, BlueprintModels.LogicalRelationshipField>();
                            cfg.CreateMap<DbEntities.Model, BlueprintModels.Model>();
                            cfg.CreateMap<DbEntities.Relationship, BlueprintModels.Relationship>();
                            cfg.CreateMap<DbEntities.RelationshipField, BlueprintModels.RelationshipField>();
                            cfg.CreateMap<DbEntities.SubType, BlueprintModels.SubType>();
                            cfg.CreateMap<DbEntities.SubTypeFieldFamily, BlueprintModels.SubTypeFieldFamily>();
                        },
                        LoggerFactory);
                    fromEntityMapper = config.CreateMapper();
                }
                return (fromEntityMapper);
            }
        }

        /// <summary>
        /// The mapper to be used when converting to Entity/Blueprint pairs
        /// </summary>
        public override IMapper ToEntityBlueprintPairMapper
        {
            get
            {
                if (toEntityBlueprintPairMapper == null)
                {
                    MapperConfiguration config = new MapperConfiguration(cfg =>
                        {
                            cfg.CreateMap<BlueprintModels.BusinessIndexField, KeyValuePair<DbEntities.BusinessIndexField, BlueprintModels.BusinessIndexField>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.BusinessIndexField, BlueprintModels.BusinessIndexField>(ToEntityMapper.Map<DbEntities.BusinessIndexField>(x), x));

                            cfg.CreateMap<BlueprintModels.BusinessRelationshipField, KeyValuePair<DbEntities.BusinessRelationshipField, BlueprintModels.BusinessRelationshipField>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.BusinessRelationshipField, BlueprintModels.BusinessRelationshipField>(ToEntityMapper.Map<DbEntities.BusinessRelationshipField>(x), x));

                            cfg.CreateMap<BlueprintModels.DataType, KeyValuePair<DbEntities.DataType, BlueprintModels.DataType>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.DataType, BlueprintModels.DataType>(ToEntityMapper.Map<DbEntities.DataType>(x), x));

                            cfg.CreateMap<BlueprintModels.Domain, KeyValuePair<DbEntities.Domain, BlueprintModels.Domain>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.Domain, BlueprintModels.Domain>(ToEntityMapper.Map<DbEntities.Domain>(x), x));

                            cfg.CreateMap<BlueprintModels.Entity, KeyValuePair<DbEntities.Entity, BlueprintModels.Entity>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.Entity, BlueprintModels.Entity>(ToEntityMapper.Map<DbEntities.Entity>(x), x));

                            cfg.CreateMap<BlueprintModels.EntityIncludePath, KeyValuePair<DbEntities.EntityIncludePath, BlueprintModels.EntityIncludePath>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.EntityIncludePath, BlueprintModels.EntityIncludePath>(ToEntityMapper.Map<DbEntities.EntityIncludePath>(x), x));

                            cfg.CreateMap<BlueprintModels.Enumeration, KeyValuePair<DbEntities.Enumeration, BlueprintModels.Enumeration>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.Enumeration, BlueprintModels.Enumeration>(ToEntityMapper.Map<DbEntities.Enumeration>(x), x));

                            cfg.CreateMap<BlueprintModels.EnumerationMember, KeyValuePair<DbEntities.EnumerationMember, BlueprintModels.EnumerationMember>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.EnumerationMember, BlueprintModels.EnumerationMember>(ToEntityMapper.Map<DbEntities.EnumerationMember>(x), x));

                            cfg.CreateMap<BlueprintModels.Field, KeyValuePair<DbEntities.Field, BlueprintModels.Field>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.Field, BlueprintModels.Field>(ToEntityMapper.Map<DbEntities.Field>(x), x));

                            cfg.CreateMap<BlueprintModels.FieldFamily, KeyValuePair<DbEntities.FieldFamily, BlueprintModels.FieldFamily>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.FieldFamily, BlueprintModels.FieldFamily>(ToEntityMapper.Map<DbEntities.FieldFamily>(x), x));

                            cfg.CreateMap<BlueprintModels.Index, KeyValuePair<DbEntities.Index, BlueprintModels.Index>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.Index, BlueprintModels.Index>(ToEntityMapper.Map<DbEntities.Index>(x), x));

                            cfg.CreateMap<BlueprintModels.IndexField, KeyValuePair<DbEntities.IndexField, BlueprintModels.IndexField>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.IndexField, BlueprintModels.IndexField>(ToEntityMapper.Map<DbEntities.IndexField>(x), x));

                            cfg.CreateMap<BlueprintModels.LogicalBusinessIndexField, KeyValuePair<DbEntities.LogicalBusinessIndexField, BlueprintModels.LogicalBusinessIndexField>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.LogicalBusinessIndexField, BlueprintModels.LogicalBusinessIndexField>(ToEntityMapper.Map<DbEntities.LogicalBusinessIndexField>(x), x));

                            cfg.CreateMap<BlueprintModels.LogicalBusinessRelationshipField, KeyValuePair<DbEntities.LogicalBusinessRelationshipField, BlueprintModels.LogicalBusinessRelationshipField>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.LogicalBusinessRelationshipField, BlueprintModels.LogicalBusinessRelationshipField>(ToEntityMapper.Map<DbEntities.LogicalBusinessRelationshipField>(x), x));

                            cfg.CreateMap<BlueprintModels.LogicalIndexField, KeyValuePair<DbEntities.LogicalIndexField, BlueprintModels.LogicalIndexField>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.LogicalIndexField, BlueprintModels.LogicalIndexField>(ToEntityMapper.Map<DbEntities.LogicalIndexField>(x), x));

                            cfg.CreateMap<BlueprintModels.LogicalRelationshipField, KeyValuePair<DbEntities.LogicalRelationshipField, BlueprintModels.LogicalRelationshipField>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.LogicalRelationshipField, BlueprintModels.LogicalRelationshipField>(ToEntityMapper.Map<DbEntities.LogicalRelationshipField>(x), x));

                            cfg.CreateMap<BlueprintModels.Model, KeyValuePair<DbEntities.Model, BlueprintModels.Model>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.Model, BlueprintModels.Model>(ToEntityMapper.Map<DbEntities.Model>(x), x));

                            cfg.CreateMap<BlueprintModels.Relationship, KeyValuePair<DbEntities.Relationship, BlueprintModels.Relationship>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.Relationship, BlueprintModels.Relationship>(ToEntityMapper.Map<DbEntities.Relationship>(x), x));

                            cfg.CreateMap<BlueprintModels.RelationshipField, KeyValuePair<DbEntities.RelationshipField, BlueprintModels.RelationshipField>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.RelationshipField, BlueprintModels.RelationshipField>(ToEntityMapper.Map<DbEntities.RelationshipField>(x), x));

                            cfg.CreateMap<BlueprintModels.SubType, KeyValuePair<DbEntities.SubType, BlueprintModels.SubType>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.SubType, BlueprintModels.SubType>(ToEntityMapper.Map<DbEntities.SubType>(x), x));

                            cfg.CreateMap<BlueprintModels.SubTypeFieldFamily, KeyValuePair<DbEntities.SubTypeFieldFamily, BlueprintModels.SubTypeFieldFamily>>()
                                .ConstructUsing(x =>
                                    new KeyValuePair<DbEntities.SubTypeFieldFamily, BlueprintModels.SubTypeFieldFamily>(ToEntityMapper.Map<DbEntities.SubTypeFieldFamily>(x), x));

                        },
                        LoggerFactory);
                    toEntityBlueprintPairMapper = config.CreateMapper();
                }
                return (toEntityBlueprintPairMapper);
            }
        }

        /// <summary>
        /// The mapper to be used when converting from Entity/Blueprint pairs
        /// </summary>
        public override IMapper FromEntityBlueprintPairMapper
        {
            get
            {
                if (fromEntityBlueprintPairMapper == null)
                {
                    MapperConfiguration config = new MapperConfiguration(cfg =>
                        {
                            cfg.CreateMap<KeyValuePair<DbEntities.BusinessIndexField, BlueprintModels.BusinessIndexField>, BlueprintModels.BusinessIndexField>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.BusinessRelationshipField, BlueprintModels.BusinessRelationshipField>, BlueprintModels.BusinessRelationshipField>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.DataType, BlueprintModels.DataType>, BlueprintModels.DataType>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.Domain, BlueprintModels.Domain>, BlueprintModels.Domain>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.Entity, BlueprintModels.Entity>, BlueprintModels.Entity>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.EntityIncludePath, BlueprintModels.EntityIncludePath>, BlueprintModels.EntityIncludePath>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.Enumeration, BlueprintModels.Enumeration>, BlueprintModels.Enumeration>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.EnumerationMember, BlueprintModels.EnumerationMember>, BlueprintModels.EnumerationMember>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.Field, BlueprintModels.Field>, BlueprintModels.Field>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.FieldFamily, BlueprintModels.FieldFamily>, BlueprintModels.FieldFamily>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.Index, BlueprintModels.Index>, BlueprintModels.Index>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.IndexField, BlueprintModels.IndexField>, BlueprintModels.IndexField>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.LogicalBusinessIndexField, BlueprintModels.LogicalBusinessIndexField>, BlueprintModels.LogicalBusinessIndexField>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.LogicalBusinessRelationshipField, BlueprintModels.LogicalBusinessRelationshipField>, BlueprintModels.LogicalBusinessRelationshipField>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.LogicalIndexField, BlueprintModels.LogicalIndexField>, BlueprintModels.LogicalIndexField>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.LogicalRelationshipField, BlueprintModels.LogicalRelationshipField>, BlueprintModels.LogicalRelationshipField>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.Model, BlueprintModels.Model>, BlueprintModels.Model>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.Relationship, BlueprintModels.Relationship>, BlueprintModels.Relationship>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.RelationshipField, BlueprintModels.RelationshipField>, BlueprintModels.RelationshipField>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.SubType, BlueprintModels.SubType>, BlueprintModels.SubType>()
                                .ConstructUsing(x =>
                                    x.Value);

                            cfg.CreateMap<KeyValuePair<DbEntities.SubTypeFieldFamily, BlueprintModels.SubTypeFieldFamily>, BlueprintModels.SubTypeFieldFamily>()
                                .ConstructUsing(x =>
                                    x.Value);

                        },
                        LoggerFactory);
                    fromEntityBlueprintPairMapper = config.CreateMapper();
                }
                return (fromEntityBlueprintPairMapper);
            }
        }

        #endregion
    }
}
