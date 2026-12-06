/****************************
 * ICsfMetaWithIdsDbBlueprintUnitOfWork.Auto.cs
 ****************************/
using CsfMetaWithIds.Common;
using CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Blueprint Unit Of Work interface for the CsfMetaWithIds model
    /// </summary>
    public partial interface ICsfMetaWithIdsDbBlueprintUnitOfWork
        : IBlueprintUnitOfWork
    {

        #region Instance Properties
        IBusinessIndexFieldBlueprintRepository BusinessIndexFields { get; }
        IBusinessRelationshipFieldBlueprintRepository BusinessRelationshipFields { get; }
        IDataTypeBlueprintRepository DataTypes { get; }
        IDomainBlueprintRepository Domains { get; }
        IEntityBlueprintRepository Entities { get; }
        IEntityIncludePathBlueprintRepository EntityIncludePaths { get; }
        IEnumerationBlueprintRepository Enumerations { get; }
        IEnumerationMemberBlueprintRepository EnumerationMembers { get; }
        IFieldBlueprintRepository Fields { get; }
        IFieldFamilyBlueprintRepository FieldFamilies { get; }
        IIndexBlueprintRepository Indexes { get; }
        IIndexFieldBlueprintRepository IndexFields { get; }
        ILogicalBusinessIndexFieldBlueprintRepository LogicalBusinessIndexFields { get; }
        ILogicalBusinessRelationshipFieldBlueprintRepository LogicalBusinessRelationshipFields { get; }
        ILogicalIndexFieldBlueprintRepository LogicalIndexFields { get; }
        ILogicalRelationshipFieldBlueprintRepository LogicalRelationshipFields { get; }
        IModelBlueprintRepository Models { get; }
        IRelationshipBlueprintRepository Relationships { get; }
        IRelationshipFieldBlueprintRepository RelationshipFields { get; }
        ISubTypeBlueprintRepository SubTypes { get; }
        ISubTypeFieldFamilyBlueprintRepository SubTypeFieldFamilies { get; }
        IModelBlueprintAggregateRepository ModelAggregates { get; }

        #endregion
    }
}
