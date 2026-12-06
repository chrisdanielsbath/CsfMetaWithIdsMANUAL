/****************************
 * ICsfMetaWithIdsDbUnitOfWork.Auto.cs
 ****************************/
using CsfMetaWithIds.Common;
using CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Unit Of Work interface for the CsfMetaWithIds model
    /// </summary>
    public partial interface ICsfMetaWithIdsDbUnitOfWork
        : ITransactionalUnitOfWork
    {

        #region Instance Properties
        IBusinessIndexFieldRepository BusinessIndexFields { get; }
        IBusinessRelationshipFieldRepository BusinessRelationshipFields { get; }
        IDataTypeRepository DataTypes { get; }
        IDomainRepository Domains { get; }
        IEntityRepository Entities { get; }
        IEntityIncludePathRepository EntityIncludePaths { get; }
        IEnumerationRepository Enumerations { get; }
        IEnumerationMemberRepository EnumerationMembers { get; }
        IFieldRepository Fields { get; }
        IFieldFamilyRepository FieldFamilies { get; }
        IIndexRepository Indexes { get; }
        IIndexFieldRepository IndexFields { get; }
        ILogicalBusinessIndexFieldRepository LogicalBusinessIndexFields { get; }
        ILogicalBusinessRelationshipFieldRepository LogicalBusinessRelationshipFields { get; }
        ILogicalIndexFieldRepository LogicalIndexFields { get; }
        ILogicalRelationshipFieldRepository LogicalRelationshipFields { get; }
        IModelRepository Models { get; }
        IRelationshipRepository Relationships { get; }
        IRelationshipFieldRepository RelationshipFields { get; }
        ISubTypeRepository SubTypes { get; }
        ISubTypeFieldFamilyRepository SubTypeFieldFamilies { get; }
        IModelAggregateRepository ModelAggregates { get; }

        #endregion
    }
}
