/****************************
 * CsfMetaWithIdsDbUnitOfWork.Auto.cs
 ****************************/
using CsfMetaWithIds.CsfMetaWithIdsDb.EntityRepositories;
using CsfMetaWithIds.CsfMetaWithIdsDb.AggregateRepositories;
using CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Unit Of Work for the CsfMetaWithIds model
    /// </summary>
    public partial class CsfMetaWithIdsDbUnitOfWork
        : CsfMetaWithIdsDbUnitOfWorkBase,
        ICsfMetaWithIdsDbUnitOfWork
    {

        #region Constructors
        public CsfMetaWithIdsDbUnitOfWork(CsfMetaWithIdsDbContext dbContext)
            : base (dbContext)
        {
            BusinessIndexFields = new BusinessIndexFieldRepository(this);
            BusinessRelationshipFields = new BusinessRelationshipFieldRepository(this);
            DataTypes = new DataTypeRepository(this);
            Domains = new DomainRepository(this);
            Entities = new EntityRepository(this);
            EntityIncludePaths = new EntityIncludePathRepository(this);
            Enumerations = new EnumerationRepository(this);
            EnumerationMembers = new EnumerationMemberRepository(this);
            Fields = new FieldRepository(this);
            FieldFamilies = new FieldFamilyRepository(this);
            Indexes = new IndexRepository(this);
            IndexFields = new IndexFieldRepository(this);
            LogicalBusinessIndexFields = new LogicalBusinessIndexFieldRepository(this);
            LogicalBusinessRelationshipFields = new LogicalBusinessRelationshipFieldRepository(this);
            LogicalIndexFields = new LogicalIndexFieldRepository(this);
            LogicalRelationshipFields = new LogicalRelationshipFieldRepository(this);
            Models = new ModelRepository(this);
            Relationships = new RelationshipRepository(this);
            RelationshipFields = new RelationshipFieldRepository(this);
            SubTypes = new SubTypeRepository(this);
            SubTypeFieldFamilies = new SubTypeFieldFamilyRepository(this);
            ModelAggregates = new ModelAggregateRepository(Models);
        }

        #endregion

        #region Instance Properties
        public IBusinessIndexFieldRepository BusinessIndexFields { get; private set; }
        public IBusinessRelationshipFieldRepository BusinessRelationshipFields { get; private set; }
        public IDataTypeRepository DataTypes { get; private set; }
        public IDomainRepository Domains { get; private set; }
        public IEntityRepository Entities { get; private set; }
        public IEntityIncludePathRepository EntityIncludePaths { get; private set; }
        public IEnumerationRepository Enumerations { get; private set; }
        public IEnumerationMemberRepository EnumerationMembers { get; private set; }
        public IFieldRepository Fields { get; private set; }
        public IFieldFamilyRepository FieldFamilies { get; private set; }
        public IIndexRepository Indexes { get; private set; }
        public IIndexFieldRepository IndexFields { get; private set; }
        public ILogicalBusinessIndexFieldRepository LogicalBusinessIndexFields { get; private set; }
        public ILogicalBusinessRelationshipFieldRepository LogicalBusinessRelationshipFields { get; private set; }
        public ILogicalIndexFieldRepository LogicalIndexFields { get; private set; }
        public ILogicalRelationshipFieldRepository LogicalRelationshipFields { get; private set; }
        public IModelRepository Models { get; private set; }
        public IRelationshipRepository Relationships { get; private set; }
        public IRelationshipFieldRepository RelationshipFields { get; private set; }
        public ISubTypeRepository SubTypes { get; private set; }
        public ISubTypeFieldFamilyRepository SubTypeFieldFamilies { get; private set; }
        public IModelAggregateRepository ModelAggregates { get; private set; }

        #endregion
    }
}
