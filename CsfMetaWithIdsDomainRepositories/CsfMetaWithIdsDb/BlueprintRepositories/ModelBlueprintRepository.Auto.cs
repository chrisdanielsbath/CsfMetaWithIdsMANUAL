/****************************
 * ModelBlueprintRepository.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Blueprint.Comparers;
using CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositories
{
    /// <summary>
    /// Repository class for the <see cref="BlueprintModels.Model" /> entity
    /// </summary>
    public partial class ModelBlueprintRepository
        : CsfMetaWithIdsDbBlueprintAggregateRootRepository<BlueprintModels.Model, DbEntities.Model, ICsfMetaWithIdsDbUnitOfWork>,
        IModelBlueprintRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbUnitOfWork CsfMetaWithIdsDbUnitOfWork => DbUnitOfWork;
        protected IDataTypeBlueprintRepository DataTypeRepository => BlueprintUnitOfWork.DataTypes;
        protected IEnumerationBlueprintRepository EnumerationRepository => BlueprintUnitOfWork.Enumerations;
        protected IEnumerationMemberBlueprintRepository EnumerationMemberRepository => BlueprintUnitOfWork.EnumerationMembers;
        protected IDomainBlueprintRepository DomainRepository => BlueprintUnitOfWork.Domains;
        protected IEntityBlueprintRepository EntityRepository => BlueprintUnitOfWork.Entities;
        protected IEntityIncludePathBlueprintRepository EntityIncludePathRepository => BlueprintUnitOfWork.EntityIncludePaths;
        protected IFieldFamilyBlueprintRepository FieldFamilyRepository => BlueprintUnitOfWork.FieldFamilies;
        protected ISubTypeBlueprintRepository SubTypeRepository => BlueprintUnitOfWork.SubTypes;
        protected ISubTypeFieldFamilyBlueprintRepository SubTypeFieldFamilyRepository => BlueprintUnitOfWork.SubTypeFieldFamilies;
        protected IFieldBlueprintRepository FieldRepository => BlueprintUnitOfWork.Fields;
        protected IIndexBlueprintRepository IndexRepository => BlueprintUnitOfWork.Indexes;
        protected IIndexFieldBlueprintRepository IndexFieldRepository => BlueprintUnitOfWork.IndexFields;
        protected ILogicalIndexFieldBlueprintRepository LogicalIndexFieldRepository => BlueprintUnitOfWork.LogicalIndexFields;
        protected ILogicalBusinessIndexFieldBlueprintRepository LogicalBusinessIndexFieldRepository => BlueprintUnitOfWork.LogicalBusinessIndexFields;
        protected IBusinessIndexFieldBlueprintRepository BusinessIndexFieldRepository => BlueprintUnitOfWork.BusinessIndexFields;
        protected IRelationshipBlueprintRepository RelationshipRepository => BlueprintUnitOfWork.Relationships;
        protected IRelationshipFieldBlueprintRepository RelationshipFieldRepository => BlueprintUnitOfWork.RelationshipFields;
        protected ILogicalRelationshipFieldBlueprintRepository LogicalRelationshipFieldRepository => BlueprintUnitOfWork.LogicalRelationshipFields;
        protected ILogicalBusinessRelationshipFieldBlueprintRepository LogicalBusinessRelationshipFieldRepository => BlueprintUnitOfWork.LogicalBusinessRelationshipFields;
        protected IBusinessRelationshipFieldBlueprintRepository BusinessRelationshipFieldRepository => BlueprintUnitOfWork.BusinessRelationshipFields;

        #endregion

        #region Constructors
        public ModelBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbAggregateRootRepository<DbEntities.Model> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion

        #region Private methods

        /// <summary>
        /// Identify the items as they currently exist in the data store
        /// </summary>
        /// <param name="oldModelAggregates"></param>
        /// <param name="model_ItemsOld"></param>
        /// <param name="model_DataTypes_ItemsOld"></param>
        /// <param name="model_Entities_ItemsOld"></param>
        /// <param name="model_Enumerations_ItemsOld"></param>
        /// <param name="model_Entities_Includes_ItemsOld"></param>
        /// <param name="model_Entities_FieldFamilies_ItemsOld"></param>
        /// <param name="model_Entities_SubTypes_ItemsOld"></param>
        /// <param name="model_Entities_Indexes_ItemsOld"></param>
        /// <param name="model_Enumerations_EnumeratedValues_ItemsOld"></param>
        /// <param name="model_Domains_ItemsOld"></param>
        /// <param name="model_Entities_SubTypes_SubTypeFieldFamilies_ItemsOld"></param>
        /// <param name="model_Relationships_ItemsOld"></param>
        /// <param name="model_Entities_Fields_ItemsOld"></param>
        /// <param name="model_Entities_Indexes_IndexFields_ItemsOld"></param>
        /// <param name="model_Entities_Indexes_LogicalIndexFields_ItemsOld"></param>
        /// <param name="model_Entities_Indexes_LogicalBusinessFields_ItemsOld"></param>
        /// <param name="model_Entities_Indexes_BusinessFields_ItemsOld"></param>
        /// <param name="model_Relationships_RelationshipFields_ItemsOld"></param>
        /// <param name="model_Relationships_LogicalRelationshipFields_ItemsOld"></param>
        /// <param name="model_Relationships_LogicalBusinessRelationshipFields_ItemsOld"></param>
        /// <param name="model_Relationships_BusinessRelationshipFields_ItemsOld"></param>
        private void IdentifyOldItems(
            IQueryable<BlueprintModels.Model> oldModelAggregates,
            out IEnumerable<BlueprintModels.Model> model_ItemsOld,
            out IEnumerable<BlueprintModels.DataType> model_DataTypes_ItemsOld,
            out IEnumerable<BlueprintModels.Entity> model_Entities_ItemsOld,
            out IEnumerable<BlueprintModels.Enumeration> model_Enumerations_ItemsOld,
            out IEnumerable<BlueprintModels.EntityIncludePath> model_Entities_Includes_ItemsOld,
            out IEnumerable<BlueprintModels.FieldFamily> model_Entities_FieldFamilies_ItemsOld,
            out IEnumerable<BlueprintModels.SubType> model_Entities_SubTypes_ItemsOld,
            out IEnumerable<BlueprintModels.Index> model_Entities_Indexes_ItemsOld,
            out IEnumerable<BlueprintModels.EnumerationMember> model_Enumerations_EnumeratedValues_ItemsOld,
            out IEnumerable<BlueprintModels.Domain> model_Domains_ItemsOld,
            out IEnumerable<BlueprintModels.SubTypeFieldFamily> model_Entities_SubTypes_SubTypeFieldFamilies_ItemsOld,
            out IEnumerable<BlueprintModels.Relationship> model_Relationships_ItemsOld,
            out IEnumerable<BlueprintModels.Field> model_Entities_Fields_ItemsOld,
            out IEnumerable<BlueprintModels.IndexField> model_Entities_Indexes_IndexFields_ItemsOld,
            out IEnumerable<BlueprintModels.LogicalIndexField> model_Entities_Indexes_LogicalIndexFields_ItemsOld,
            out IEnumerable<BlueprintModels.LogicalBusinessIndexField> model_Entities_Indexes_LogicalBusinessFields_ItemsOld,
            out IEnumerable<BlueprintModels.BusinessIndexField> model_Entities_Indexes_BusinessFields_ItemsOld,
            out IEnumerable<BlueprintModels.RelationshipField> model_Relationships_RelationshipFields_ItemsOld,
            out IEnumerable<BlueprintModels.LogicalRelationshipField> model_Relationships_LogicalRelationshipFields_ItemsOld,
            out IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> model_Relationships_LogicalBusinessRelationshipFields_ItemsOld,
            out IEnumerable<BlueprintModels.BusinessRelationshipField> model_Relationships_BusinessRelationshipFields_ItemsOld)
        {
            //-------
            // Identify old items
            //-------

            // identify old items for Model (Aggregate Root)
            model_ItemsOld = oldModelAggregates
                    .ToList();

            // identify old items for DataTypes (Level 1)
            model_DataTypes_ItemsOld = oldModelAggregates
                    .Where(model => model.DataTypes != null)
                    .SelectMany(model => model.DataTypes)
                    .ToList();

            // identify old items for Entities (Level 1)
            model_Entities_ItemsOld = oldModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .ToList();

            // identify old items for Enumerations (Level 2)
            model_Enumerations_ItemsOld = oldModelAggregates
                    .Where(model => model.Enumerations != null)
                    .SelectMany(model => model.Enumerations)
                    .ToList();

            // identify old items for Entities.Includes (Level 2)
            model_Entities_Includes_ItemsOld = oldModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Includes != null)
                    .SelectMany(entity => entity.Includes)
                    .ToList();

            // identify old items for Entities.FieldFamilies (Level 2)
            model_Entities_FieldFamilies_ItemsOld = oldModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.FieldFamilies != null)
                    .SelectMany(entity => entity.FieldFamilies)
                    .ToList();

            // identify old items for Entities.SubTypes (Level 2)
            model_Entities_SubTypes_ItemsOld = oldModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.SubTypes != null)
                    .SelectMany(entity => entity.SubTypes)
                    .ToList();

            // identify old items for Entities.Indexes (Level 2)
            model_Entities_Indexes_ItemsOld = oldModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .ToList();

            // identify old items for Enumerations.EnumeratedValues (Level 3)
            model_Enumerations_EnumeratedValues_ItemsOld = oldModelAggregates
                    .Where(model => model.Enumerations != null)
                    .SelectMany(model => model.Enumerations)
                    .Where(enumeration => enumeration.EnumeratedValues != null)
                    .SelectMany(enumeration => enumeration.EnumeratedValues)
                    .ToList();

            // identify old items for Domains (Level 3)
            model_Domains_ItemsOld = oldModelAggregates
                    .Where(model => model.Domains != null)
                    .SelectMany(model => model.Domains)
                    .ToList();

            // identify old items for Entities.SubTypes.SubTypeFieldFamilies (Level 3)
            model_Entities_SubTypes_SubTypeFieldFamilies_ItemsOld = oldModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.SubTypes != null)
                    .SelectMany(entity => entity.SubTypes)
                    .Where(subType => subType.SubTypeFieldFamilies != null)
                    .SelectMany(subType => subType.SubTypeFieldFamilies)
                    .ToList();

            // identify old items for Relationships (Level 3)
            model_Relationships_ItemsOld = oldModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .ToList();

            // identify old items for Entities.Fields (Level 4)
            model_Entities_Fields_ItemsOld = oldModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Fields != null)
                    .SelectMany(entity => entity.Fields)
                    .ToList();

            // identify old items for Entities.Indexes.IndexFields (Level 5)
            model_Entities_Indexes_IndexFields_ItemsOld = oldModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.IndexFields != null)
                    .SelectMany(index => index.IndexFields)
                    .ToList();

            // identify old items for Entities.Indexes.LogicalIndexFields (Level 5)
            model_Entities_Indexes_LogicalIndexFields_ItemsOld = oldModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.LogicalIndexFields != null)
                    .SelectMany(index => index.LogicalIndexFields)
                    .ToList();

            // identify old items for Entities.Indexes.LogicalBusinessFields (Level 5)
            model_Entities_Indexes_LogicalBusinessFields_ItemsOld = oldModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.LogicalBusinessFields != null)
                    .SelectMany(index => index.LogicalBusinessFields)
                    .ToList();

            // identify old items for Entities.Indexes.BusinessFields (Level 5)
            model_Entities_Indexes_BusinessFields_ItemsOld = oldModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.BusinessFields != null)
                    .SelectMany(index => index.BusinessFields)
                    .ToList();

            // identify old items for Relationships.RelationshipFields (Level 6)
            model_Relationships_RelationshipFields_ItemsOld = oldModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.RelationshipFields != null)
                    .SelectMany(relationship => relationship.RelationshipFields)
                    .ToList();

            // identify old items for Relationships.LogicalRelationshipFields (Level 6)
            model_Relationships_LogicalRelationshipFields_ItemsOld = oldModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.LogicalRelationshipFields != null)
                    .SelectMany(relationship => relationship.LogicalRelationshipFields)
                    .ToList();

            // identify old items for Relationships.LogicalBusinessRelationshipFields (Level 6)
            model_Relationships_LogicalBusinessRelationshipFields_ItemsOld = oldModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.LogicalBusinessRelationshipFields != null)
                    .SelectMany(relationship => relationship.LogicalBusinessRelationshipFields)
                    .ToList();

            // identify old items for Relationships.BusinessRelationshipFields (Level 6)
            model_Relationships_BusinessRelationshipFields_ItemsOld = oldModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.BusinessRelationshipFields != null)
                    .SelectMany(relationship => relationship.BusinessRelationshipFields)
                    .ToList();
        }
        private void PopulateModelKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Model (Aggregate Root)
            PopulateForeignKeyValuesFromParents(
                newModelAggregates);

            // populate missing primary keys for Model (Aggregate Root)
            PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates);
        }
        private async Task PopulateModelKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Model (Aggregate Root)
            await PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates);

            // populate missing primary keys for Model (Aggregate Root)
            await PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates);
        }
        private void PropagateModelKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // ensure logical business keys for Model (Aggregate Root) are propagated to children
            CopyLogicalBusinessKeysToNestedObjects(
                newModelAggregates);
        }
        private void PopulateDataTypesKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for DataTypes (Level 1)
            DataTypeRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.DataTypes != null)
                    .SelectMany(model => model.DataTypes));

            // populate missing primary keys for DataTypes (Level 1)
            DataTypeRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.DataTypes != null)
                    .SelectMany(model => model.DataTypes));
        }
        private async Task PopulateDataTypesKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for DataTypes (Level 1)
            await DataTypeRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.DataTypes != null)
                    .SelectMany(model => model.DataTypes));

            // populate missing primary keys for DataTypes (Level 1)
            await DataTypeRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.DataTypes != null)
                    .SelectMany(model => model.DataTypes));
        }
        private void PropagateDataTypesKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // ensure logical business keys for DataTypes (Level 1) are propagated to children
            DataTypeRepository.CopyLogicalBusinessKeysToNestedObjects(
                newModelAggregates
                    .Where(model => model.DataTypes != null)
                    .SelectMany(model => model.DataTypes));
        }
        private void PopulateEntitiesKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities (Level 1)
            EntityRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities));

            // populate missing primary keys for Entities (Level 1)
            EntityRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities));
        }
        private async Task PopulateEntitiesKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities (Level 1)
            await EntityRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities));

            // populate missing primary keys for Entities (Level 1)
            await EntityRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities));
        }
        private void PropagateEntitiesKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // ensure logical business keys for Entities (Level 1) are propagated to children
            EntityRepository.CopyLogicalBusinessKeysToNestedObjects(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities));
        }
        private void PopulateEnumerationsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Enumerations (Level 2)
            EnumerationRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Enumerations != null)
                    .SelectMany(model => model.Enumerations));

            // populate missing primary keys for Enumerations (Level 2)
            EnumerationRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Enumerations != null)
                    .SelectMany(model => model.Enumerations));
        }
        private async Task PopulateEnumerationsKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Enumerations (Level 2)
            await EnumerationRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Enumerations != null)
                    .SelectMany(model => model.Enumerations));

            // populate missing primary keys for Enumerations (Level 2)
            await EnumerationRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Enumerations != null)
                    .SelectMany(model => model.Enumerations));
        }
        private void PropagateEnumerationsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // ensure logical business keys for Enumerations (Level 2) are propagated to children
            EnumerationRepository.CopyLogicalBusinessKeysToNestedObjects(
                newModelAggregates
                    .Where(model => model.Enumerations != null)
                    .SelectMany(model => model.Enumerations));
        }
        private void PopulateEntities_IncludesKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.Includes (Level 2)
            EntityIncludePathRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Includes != null)
                    .SelectMany(entity => entity.Includes));

            // populate missing primary keys for Entities.Includes (Level 2)
            EntityIncludePathRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Includes != null)
                    .SelectMany(entity => entity.Includes));
        }
        private async Task PopulateEntities_IncludesKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.Includes (Level 2)
            await EntityIncludePathRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Includes != null)
                    .SelectMany(entity => entity.Includes));

            // populate missing primary keys for Entities.Includes (Level 2)
            await EntityIncludePathRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Includes != null)
                    .SelectMany(entity => entity.Includes));
        }
        private void PopulateEntities_FieldFamiliesKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.FieldFamilies (Level 2)
            FieldFamilyRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.FieldFamilies != null)
                    .SelectMany(entity => entity.FieldFamilies));

            // populate missing primary keys for Entities.FieldFamilies (Level 2)
            FieldFamilyRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.FieldFamilies != null)
                    .SelectMany(entity => entity.FieldFamilies));
        }
        private async Task PopulateEntities_FieldFamiliesKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.FieldFamilies (Level 2)
            await FieldFamilyRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.FieldFamilies != null)
                    .SelectMany(entity => entity.FieldFamilies));

            // populate missing primary keys for Entities.FieldFamilies (Level 2)
            await FieldFamilyRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.FieldFamilies != null)
                    .SelectMany(entity => entity.FieldFamilies));
        }
        private void PropagateEntities_FieldFamiliesKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // ensure logical business keys for Entities.FieldFamilies (Level 2) are propagated to children
            FieldFamilyRepository.CopyLogicalBusinessKeysToNestedObjects(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.FieldFamilies != null)
                    .SelectMany(entity => entity.FieldFamilies));
        }
        private void PopulateEntities_SubTypesKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.SubTypes (Level 2)
            SubTypeRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.SubTypes != null)
                    .SelectMany(entity => entity.SubTypes));

            // populate missing primary keys for Entities.SubTypes (Level 2)
            SubTypeRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.SubTypes != null)
                    .SelectMany(entity => entity.SubTypes));
        }
        private async Task PopulateEntities_SubTypesKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.SubTypes (Level 2)
            await SubTypeRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.SubTypes != null)
                    .SelectMany(entity => entity.SubTypes));

            // populate missing primary keys for Entities.SubTypes (Level 2)
            await SubTypeRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.SubTypes != null)
                    .SelectMany(entity => entity.SubTypes));
        }
        private void PropagateEntities_SubTypesKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // ensure logical business keys for Entities.SubTypes (Level 2) are propagated to children
            SubTypeRepository.CopyLogicalBusinessKeysToNestedObjects(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.SubTypes != null)
                    .SelectMany(entity => entity.SubTypes));
        }
        private void PopulateEntities_IndexesKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.Indexes (Level 2)
            IndexRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes));

            // populate missing primary keys for Entities.Indexes (Level 2)
            IndexRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes));
        }
        private async Task PopulateEntities_IndexesKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.Indexes (Level 2)
            await IndexRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes));

            // populate missing primary keys for Entities.Indexes (Level 2)
            await IndexRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes));
        }
        private void PropagateEntities_IndexesKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // ensure logical business keys for Entities.Indexes (Level 2) are propagated to children
            IndexRepository.CopyLogicalBusinessKeysToNestedObjects(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes));
        }
        private void PopulateEnumerations_EnumeratedValuesKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Enumerations.EnumeratedValues (Level 3)
            EnumerationMemberRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Enumerations != null)
                    .SelectMany(model => model.Enumerations)
                    .Where(enumeration => enumeration.EnumeratedValues != null)
                    .SelectMany(enumeration => enumeration.EnumeratedValues));

            // populate missing primary keys for Enumerations.EnumeratedValues (Level 3)
            EnumerationMemberRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Enumerations != null)
                    .SelectMany(model => model.Enumerations)
                    .Where(enumeration => enumeration.EnumeratedValues != null)
                    .SelectMany(enumeration => enumeration.EnumeratedValues));
        }
        private async Task PopulateEnumerations_EnumeratedValuesKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Enumerations.EnumeratedValues (Level 3)
            await EnumerationMemberRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Enumerations != null)
                    .SelectMany(model => model.Enumerations)
                    .Where(enumeration => enumeration.EnumeratedValues != null)
                    .SelectMany(enumeration => enumeration.EnumeratedValues));

            // populate missing primary keys for Enumerations.EnumeratedValues (Level 3)
            await EnumerationMemberRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Enumerations != null)
                    .SelectMany(model => model.Enumerations)
                    .Where(enumeration => enumeration.EnumeratedValues != null)
                    .SelectMany(enumeration => enumeration.EnumeratedValues));
        }
        private void PopulateDomainsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Domains (Level 3)
            DomainRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Domains != null)
                    .SelectMany(model => model.Domains));

            // populate missing primary keys for Domains (Level 3)
            DomainRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Domains != null)
                    .SelectMany(model => model.Domains));
        }
        private async Task PopulateDomainsKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Domains (Level 3)
            await DomainRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Domains != null)
                    .SelectMany(model => model.Domains));

            // populate missing primary keys for Domains (Level 3)
            await DomainRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Domains != null)
                    .SelectMany(model => model.Domains));
        }
        private void PropagateDomainsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // ensure logical business keys for Domains (Level 3) are propagated to children
            DomainRepository.CopyLogicalBusinessKeysToNestedObjects(
                newModelAggregates
                    .Where(model => model.Domains != null)
                    .SelectMany(model => model.Domains));
        }
        private void PopulateEntities_SubTypes_SubTypeFieldFamiliesKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.SubTypes.SubTypeFieldFamilies (Level 3)
            SubTypeFieldFamilyRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.SubTypes != null)
                    .SelectMany(entity => entity.SubTypes)
                    .Where(subType => subType.SubTypeFieldFamilies != null)
                    .SelectMany(subType => subType.SubTypeFieldFamilies));

            // populate missing primary keys for Entities.SubTypes.SubTypeFieldFamilies (Level 3)
            SubTypeFieldFamilyRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.SubTypes != null)
                    .SelectMany(entity => entity.SubTypes)
                    .Where(subType => subType.SubTypeFieldFamilies != null)
                    .SelectMany(subType => subType.SubTypeFieldFamilies));
        }
        private async Task PopulateEntities_SubTypes_SubTypeFieldFamiliesKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.SubTypes.SubTypeFieldFamilies (Level 3)
            await SubTypeFieldFamilyRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.SubTypes != null)
                    .SelectMany(entity => entity.SubTypes)
                    .Where(subType => subType.SubTypeFieldFamilies != null)
                    .SelectMany(subType => subType.SubTypeFieldFamilies));

            // populate missing primary keys for Entities.SubTypes.SubTypeFieldFamilies (Level 3)
            await SubTypeFieldFamilyRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.SubTypes != null)
                    .SelectMany(entity => entity.SubTypes)
                    .Where(subType => subType.SubTypeFieldFamilies != null)
                    .SelectMany(subType => subType.SubTypeFieldFamilies));
        }
        private void PopulateRelationshipsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Relationships (Level 3)
            RelationshipRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships));

            // populate missing primary keys for Relationships (Level 3)
            RelationshipRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships));
        }
        private async Task PopulateRelationshipsKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Relationships (Level 3)
            await RelationshipRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships));

            // populate missing primary keys for Relationships (Level 3)
            await RelationshipRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships));
        }
        private void PropagateRelationshipsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // ensure logical business keys for Relationships (Level 3) are propagated to children
            RelationshipRepository.CopyLogicalBusinessKeysToNestedObjects(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships));
        }
        private void PopulateEntities_FieldsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.Fields (Level 4)
            FieldRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Fields != null)
                    .SelectMany(entity => entity.Fields));

            // populate missing primary keys for Entities.Fields (Level 4)
            FieldRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Fields != null)
                    .SelectMany(entity => entity.Fields));
        }
        private async Task PopulateEntities_FieldsKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.Fields (Level 4)
            await FieldRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Fields != null)
                    .SelectMany(entity => entity.Fields));

            // populate missing primary keys for Entities.Fields (Level 4)
            await FieldRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Fields != null)
                    .SelectMany(entity => entity.Fields));
        }
        private void PropagateEntities_FieldsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // ensure logical business keys for Entities.Fields (Level 4) are propagated to children
            FieldRepository.CopyLogicalBusinessKeysToNestedObjects(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Fields != null)
                    .SelectMany(entity => entity.Fields));
        }
        private void PopulateEntities_Indexes_IndexFieldsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.Indexes.IndexFields (Level 5)
            IndexFieldRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.IndexFields != null)
                    .SelectMany(index => index.IndexFields));

            // populate missing primary keys for Entities.Indexes.IndexFields (Level 5)
            IndexFieldRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.IndexFields != null)
                    .SelectMany(index => index.IndexFields));
        }
        private async Task PopulateEntities_Indexes_IndexFieldsKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.Indexes.IndexFields (Level 5)
            await IndexFieldRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.IndexFields != null)
                    .SelectMany(index => index.IndexFields));

            // populate missing primary keys for Entities.Indexes.IndexFields (Level 5)
            await IndexFieldRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.IndexFields != null)
                    .SelectMany(index => index.IndexFields));
        }
        private void PropagateEntities_Indexes_IndexFieldsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // ensure logical business keys for Entities.Indexes.IndexFields (Level 5) are propagated to children
            IndexFieldRepository.CopyLogicalBusinessKeysToNestedObjects(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.IndexFields != null)
                    .SelectMany(index => index.IndexFields));
        }
        private void PopulateEntities_Indexes_LogicalIndexFieldsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.Indexes.LogicalIndexFields (Level 5)
            LogicalIndexFieldRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.LogicalIndexFields != null)
                    .SelectMany(index => index.LogicalIndexFields));

            // populate missing primary keys for Entities.Indexes.LogicalIndexFields (Level 5)
            LogicalIndexFieldRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.LogicalIndexFields != null)
                    .SelectMany(index => index.LogicalIndexFields));
        }
        private async Task PopulateEntities_Indexes_LogicalIndexFieldsKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.Indexes.LogicalIndexFields (Level 5)
            await LogicalIndexFieldRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.LogicalIndexFields != null)
                    .SelectMany(index => index.LogicalIndexFields));

            // populate missing primary keys for Entities.Indexes.LogicalIndexFields (Level 5)
            await LogicalIndexFieldRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.LogicalIndexFields != null)
                    .SelectMany(index => index.LogicalIndexFields));
        }
        private void PropagateEntities_Indexes_LogicalIndexFieldsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // ensure logical business keys for Entities.Indexes.LogicalIndexFields (Level 5) are propagated to children
            LogicalIndexFieldRepository.CopyLogicalBusinessKeysToNestedObjects(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.LogicalIndexFields != null)
                    .SelectMany(index => index.LogicalIndexFields));
        }
        private void PopulateEntities_Indexes_LogicalBusinessFieldsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.Indexes.LogicalBusinessFields (Level 5)
            LogicalBusinessIndexFieldRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.LogicalBusinessFields != null)
                    .SelectMany(index => index.LogicalBusinessFields));

            // populate missing primary keys for Entities.Indexes.LogicalBusinessFields (Level 5)
            LogicalBusinessIndexFieldRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.LogicalBusinessFields != null)
                    .SelectMany(index => index.LogicalBusinessFields));
        }
        private async Task PopulateEntities_Indexes_LogicalBusinessFieldsKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.Indexes.LogicalBusinessFields (Level 5)
            await LogicalBusinessIndexFieldRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.LogicalBusinessFields != null)
                    .SelectMany(index => index.LogicalBusinessFields));

            // populate missing primary keys for Entities.Indexes.LogicalBusinessFields (Level 5)
            await LogicalBusinessIndexFieldRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.LogicalBusinessFields != null)
                    .SelectMany(index => index.LogicalBusinessFields));
        }
        private void PropagateEntities_Indexes_LogicalBusinessFieldsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // ensure logical business keys for Entities.Indexes.LogicalBusinessFields (Level 5) are propagated to children
            LogicalBusinessIndexFieldRepository.CopyLogicalBusinessKeysToNestedObjects(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.LogicalBusinessFields != null)
                    .SelectMany(index => index.LogicalBusinessFields));
        }
        private void PopulateEntities_Indexes_BusinessFieldsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.Indexes.BusinessFields (Level 5)
            BusinessIndexFieldRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.BusinessFields != null)
                    .SelectMany(index => index.BusinessFields));

            // populate missing primary keys for Entities.Indexes.BusinessFields (Level 5)
            BusinessIndexFieldRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.BusinessFields != null)
                    .SelectMany(index => index.BusinessFields));
        }
        private async Task PopulateEntities_Indexes_BusinessFieldsKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Entities.Indexes.BusinessFields (Level 5)
            await BusinessIndexFieldRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.BusinessFields != null)
                    .SelectMany(index => index.BusinessFields));

            // populate missing primary keys for Entities.Indexes.BusinessFields (Level 5)
            await BusinessIndexFieldRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.BusinessFields != null)
                    .SelectMany(index => index.BusinessFields));
        }
        private void PropagateEntities_Indexes_BusinessFieldsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // ensure logical business keys for Entities.Indexes.BusinessFields (Level 5) are propagated to children
            BusinessIndexFieldRepository.CopyLogicalBusinessKeysToNestedObjects(
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.BusinessFields != null)
                    .SelectMany(index => index.BusinessFields));
        }
        private void PopulateRelationships_RelationshipFieldsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Relationships.RelationshipFields (Level 6)
            RelationshipFieldRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.RelationshipFields != null)
                    .SelectMany(relationship => relationship.RelationshipFields));

            // populate missing primary keys for Relationships.RelationshipFields (Level 6)
            RelationshipFieldRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.RelationshipFields != null)
                    .SelectMany(relationship => relationship.RelationshipFields));
        }
        private async Task PopulateRelationships_RelationshipFieldsKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Relationships.RelationshipFields (Level 6)
            await RelationshipFieldRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.RelationshipFields != null)
                    .SelectMany(relationship => relationship.RelationshipFields));

            // populate missing primary keys for Relationships.RelationshipFields (Level 6)
            await RelationshipFieldRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.RelationshipFields != null)
                    .SelectMany(relationship => relationship.RelationshipFields));
        }
        private void PopulateRelationships_LogicalRelationshipFieldsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Relationships.LogicalRelationshipFields (Level 6)
            LogicalRelationshipFieldRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.LogicalRelationshipFields != null)
                    .SelectMany(relationship => relationship.LogicalRelationshipFields));

            // populate missing primary keys for Relationships.LogicalRelationshipFields (Level 6)
            LogicalRelationshipFieldRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.LogicalRelationshipFields != null)
                    .SelectMany(relationship => relationship.LogicalRelationshipFields));
        }
        private async Task PopulateRelationships_LogicalRelationshipFieldsKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Relationships.LogicalRelationshipFields (Level 6)
            await LogicalRelationshipFieldRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.LogicalRelationshipFields != null)
                    .SelectMany(relationship => relationship.LogicalRelationshipFields));

            // populate missing primary keys for Relationships.LogicalRelationshipFields (Level 6)
            await LogicalRelationshipFieldRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.LogicalRelationshipFields != null)
                    .SelectMany(relationship => relationship.LogicalRelationshipFields));
        }
        private void PopulateRelationships_LogicalBusinessRelationshipFieldsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Relationships.LogicalBusinessRelationshipFields (Level 6)
            LogicalBusinessRelationshipFieldRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.LogicalBusinessRelationshipFields != null)
                    .SelectMany(relationship => relationship.LogicalBusinessRelationshipFields));

            // populate missing primary keys for Relationships.LogicalBusinessRelationshipFields (Level 6)
            LogicalBusinessRelationshipFieldRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.LogicalBusinessRelationshipFields != null)
                    .SelectMany(relationship => relationship.LogicalBusinessRelationshipFields));
        }
        private async Task PopulateRelationships_LogicalBusinessRelationshipFieldsKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Relationships.LogicalBusinessRelationshipFields (Level 6)
            await LogicalBusinessRelationshipFieldRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.LogicalBusinessRelationshipFields != null)
                    .SelectMany(relationship => relationship.LogicalBusinessRelationshipFields));

            // populate missing primary keys for Relationships.LogicalBusinessRelationshipFields (Level 6)
            await LogicalBusinessRelationshipFieldRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.LogicalBusinessRelationshipFields != null)
                    .SelectMany(relationship => relationship.LogicalBusinessRelationshipFields));
        }
        private void PopulateRelationships_BusinessRelationshipFieldsKeys(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Relationships.BusinessRelationshipFields (Level 6)
            BusinessRelationshipFieldRepository.PopulateForeignKeyValuesFromParents(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.BusinessRelationshipFields != null)
                    .SelectMany(relationship => relationship.BusinessRelationshipFields));

            // populate missing primary keys for Relationships.BusinessRelationshipFields (Level 6)
            BusinessRelationshipFieldRepository.PopulateMissingPrimaryKeysIfKnown(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.BusinessRelationshipFields != null)
                    .SelectMany(relationship => relationship.BusinessRelationshipFields));
        }
        private async Task PopulateRelationships_BusinessRelationshipFieldsKeysAsync(IQueryable<BlueprintModels.Model> newModelAggregates)
        {
            // populate foreign keys for Relationships.BusinessRelationshipFields (Level 6)
            await BusinessRelationshipFieldRepository.PopulateForeignKeyValuesFromParentsAsync(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.BusinessRelationshipFields != null)
                    .SelectMany(relationship => relationship.BusinessRelationshipFields));

            // populate missing primary keys for Relationships.BusinessRelationshipFields (Level 6)
            await BusinessRelationshipFieldRepository.PopulateMissingPrimaryKeysIfKnownAsync(
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.BusinessRelationshipFields != null)
                    .SelectMany(relationship => relationship.BusinessRelationshipFields));
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Method to identify and perform necessary changes
        /// </summary>
        /// <param name="oldItems"></param>
        /// <param name="newItems"></param>
        protected override void AddAndUpdateAndRemoveEntitiesForAggregates(
            IEnumerable<BlueprintModels.Model> oldItems,
            IEnumerable<BlueprintModels.Model> newItems)
        {
            // renumber items as required
            RenumberNestedObjects(newItems, true);

            IQueryable<BlueprintModels.Model> newModelAggregates = newItems.AsQueryable();
            IQueryable<BlueprintModels.Model> oldModelAggregates = oldItems.AsQueryable();

            //-------
            // Identify old items
            //-------

            IdentifyOldItems(
                oldModelAggregates,
                out IEnumerable<BlueprintModels.Model> model_ItemsOld,
                out IEnumerable<BlueprintModels.DataType> model_DataTypes_ItemsOld,
                out IEnumerable<BlueprintModels.Entity> model_Entities_ItemsOld,
                out IEnumerable<BlueprintModels.Enumeration> model_Enumerations_ItemsOld,
                out IEnumerable<BlueprintModels.EntityIncludePath> model_Entities_Includes_ItemsOld,
                out IEnumerable<BlueprintModels.FieldFamily> model_Entities_FieldFamilies_ItemsOld,
                out IEnumerable<BlueprintModels.SubType> model_Entities_SubTypes_ItemsOld,
                out IEnumerable<BlueprintModels.Index> model_Entities_Indexes_ItemsOld,
                out IEnumerable<BlueprintModels.EnumerationMember> model_Enumerations_EnumeratedValues_ItemsOld,
                out IEnumerable<BlueprintModels.Domain> model_Domains_ItemsOld,
                out IEnumerable<BlueprintModels.SubTypeFieldFamily> model_Entities_SubTypes_SubTypeFieldFamilies_ItemsOld,
                out IEnumerable<BlueprintModels.Relationship> model_Relationships_ItemsOld,
                out IEnumerable<BlueprintModels.Field> model_Entities_Fields_ItemsOld,
                out IEnumerable<BlueprintModels.IndexField> model_Entities_Indexes_IndexFields_ItemsOld,
                out IEnumerable<BlueprintModels.LogicalIndexField> model_Entities_Indexes_LogicalIndexFields_ItemsOld,
                out IEnumerable<BlueprintModels.LogicalBusinessIndexField> model_Entities_Indexes_LogicalBusinessFields_ItemsOld,
                out IEnumerable<BlueprintModels.BusinessIndexField> model_Entities_Indexes_BusinessFields_ItemsOld,
                out IEnumerable<BlueprintModels.RelationshipField> model_Relationships_RelationshipFields_ItemsOld,
                out IEnumerable<BlueprintModels.LogicalRelationshipField> model_Relationships_LogicalRelationshipFields_ItemsOld,
                out IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> model_Relationships_LogicalBusinessRelationshipFields_ItemsOld,
                out IEnumerable<BlueprintModels.BusinessRelationshipField> model_Relationships_BusinessRelationshipFields_ItemsOld);

            //-------
            // Handle Level 0 PRE SAVE
            //-------

            // populate keys for Model (Aggregate Root)
            PopulateModelKeys(newModelAggregates);

            // identify items to add, update and remove for Model (Aggregate Root)
            IdentifyItemsPerAction(
                model_ItemsOld,
                newModelAggregates,
                out IEnumerable<BlueprintModels.Model> model_ItemsToAdd,
                out IEnumerable<BlueprintModels.Model> model_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.Model> model_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.Model> model_ItemsToRemove);

            // perform sterile additions and updates for Model (Aggregate Root) - extra keys will be added in a later pass where appropriate
            AddSterilisedRange(model_ItemsToAdd);
            UpdateSterilisedRange(model_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            UpdateSterilisedRange(model_ItemsToRemove);

            //-------
            // Save Level 0
            //-------

            // save the changes to Level 0 objects
            DbUnitOfWork.SaveChanges();

            //-------
            // Handle Level 0 POST SAVE
            //-------

            // the act of saving means all newly added Level 0 items will now have unique keys.
            // propagate newly allocated keys of Level 0 items to child objects
            PropagateModelKeys(newModelAggregates);

            //-------
            // Handle Level 1 PRE SAVE
            //-------

            // populate keys for DataTypes (Level 1)
            PopulateDataTypesKeys(newModelAggregates);

            // identify items to add, update and remove for DataTypes (Level 1)
            DataTypeRepository.IdentifyItemsPerAction(
                model_DataTypes_ItemsOld,
                newModelAggregates
                    .Where(model => model.DataTypes != null)
                    .SelectMany(model => model.DataTypes),
                out IEnumerable<BlueprintModels.DataType> model_DataTypes_ItemsToAdd,
                out IEnumerable<BlueprintModels.DataType> model_DataTypes_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.DataType> model_DataTypes_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.DataType> model_DataTypes_ItemsToRemove);

            // perform sterile additions and updates for DataTypes (Level 1) - extra keys will be added in a later pass where appropriate
            DataTypeRepository.AddSterilisedRange(model_DataTypes_ItemsToAdd);
            DataTypeRepository.UpdateSterilisedRange(model_DataTypes_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            DataTypeRepository.UpdateSterilisedRange(model_DataTypes_ItemsToRemove);

            // populate keys for Entities (Level 1)
            PopulateEntitiesKeys(newModelAggregates);

            // identify items to add, update and remove for Entities (Level 1)
            EntityRepository.IdentifyItemsPerAction(
                model_Entities_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities),
                out IEnumerable<BlueprintModels.Entity> model_Entities_ItemsToAdd,
                out IEnumerable<BlueprintModels.Entity> model_Entities_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.Entity> model_Entities_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.Entity> model_Entities_ItemsToRemove);

            // perform sterile additions and updates for Entities (Level 1) - extra keys will be added in a later pass where appropriate
            EntityRepository.AddSterilisedRange(model_Entities_ItemsToAdd);
            EntityRepository.UpdateSterilisedRange(model_Entities_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            EntityRepository.UpdateSterilisedRange(model_Entities_ItemsToRemove);

            //-------
            // Save Level 1
            //-------

            // save the changes to Level 1 objects
            DbUnitOfWork.SaveChanges();

            //-------
            // Handle Level 1 POST SAVE
            //-------

            // the act of saving means all newly added Level 1 items will now have unique keys.
            // propagate newly allocated keys of Level 1 items to child objects
            PropagateDataTypesKeys(newModelAggregates);
            PropagateEntitiesKeys(newModelAggregates);

            //-------
            // Handle Level 2 PRE SAVE
            //-------

            // populate keys for Enumerations (Level 2)
            PopulateEnumerationsKeys(newModelAggregates);

            // identify items to add, update and remove for Enumerations (Level 2)
            EnumerationRepository.IdentifyItemsPerAction(
                model_Enumerations_ItemsOld,
                newModelAggregates
                    .Where(model => model.Enumerations != null)
                    .SelectMany(model => model.Enumerations),
                out IEnumerable<BlueprintModels.Enumeration> model_Enumerations_ItemsToAdd,
                out IEnumerable<BlueprintModels.Enumeration> model_Enumerations_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.Enumeration> model_Enumerations_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.Enumeration> model_Enumerations_ItemsToRemove);

            // perform sterile additions and updates for Enumerations (Level 2) - extra keys will be added in a later pass where appropriate
            EnumerationRepository.AddSterilisedRange(model_Enumerations_ItemsToAdd);
            EnumerationRepository.UpdateSterilisedRange(model_Enumerations_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            EnumerationRepository.UpdateSterilisedRange(model_Enumerations_ItemsToRemove);

            // populate keys for Entities.Includes (Level 2)
            PopulateEntities_IncludesKeys(newModelAggregates);

            // identify items to add, update and remove for Entities.Includes (Level 2)
            EntityIncludePathRepository.IdentifyItemsPerAction(
                model_Entities_Includes_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Includes != null)
                    .SelectMany(entity => entity.Includes),
                out IEnumerable<BlueprintModels.EntityIncludePath> model_Entities_Includes_ItemsToAdd,
                out IEnumerable<BlueprintModels.EntityIncludePath> model_Entities_Includes_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.EntityIncludePath> model_Entities_Includes_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.EntityIncludePath> model_Entities_Includes_ItemsToRemove);

            // perform sterile additions and updates for Entities.Includes (Level 2) - extra keys will be added in a later pass where appropriate
            EntityIncludePathRepository.AddSterilisedRange(model_Entities_Includes_ItemsToAdd);
            EntityIncludePathRepository.UpdateSterilisedRange(model_Entities_Includes_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            EntityIncludePathRepository.UpdateSterilisedRange(model_Entities_Includes_ItemsToRemove);

            // populate keys for Entities.FieldFamilies (Level 2)
            PopulateEntities_FieldFamiliesKeys(newModelAggregates);

            // identify items to add, update and remove for Entities.FieldFamilies (Level 2)
            FieldFamilyRepository.IdentifyItemsPerAction(
                model_Entities_FieldFamilies_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.FieldFamilies != null)
                    .SelectMany(entity => entity.FieldFamilies),
                out IEnumerable<BlueprintModels.FieldFamily> model_Entities_FieldFamilies_ItemsToAdd,
                out IEnumerable<BlueprintModels.FieldFamily> model_Entities_FieldFamilies_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.FieldFamily> model_Entities_FieldFamilies_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.FieldFamily> model_Entities_FieldFamilies_ItemsToRemove);

            // perform sterile additions and updates for Entities.FieldFamilies (Level 2) - extra keys will be added in a later pass where appropriate
            FieldFamilyRepository.AddSterilisedRange(model_Entities_FieldFamilies_ItemsToAdd);
            FieldFamilyRepository.UpdateSterilisedRange(model_Entities_FieldFamilies_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            FieldFamilyRepository.UpdateSterilisedRange(model_Entities_FieldFamilies_ItemsToRemove);

            // populate keys for Entities.SubTypes (Level 2)
            PopulateEntities_SubTypesKeys(newModelAggregates);

            // identify items to add, update and remove for Entities.SubTypes (Level 2)
            SubTypeRepository.IdentifyItemsPerAction(
                model_Entities_SubTypes_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.SubTypes != null)
                    .SelectMany(entity => entity.SubTypes),
                out IEnumerable<BlueprintModels.SubType> model_Entities_SubTypes_ItemsToAdd,
                out IEnumerable<BlueprintModels.SubType> model_Entities_SubTypes_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.SubType> model_Entities_SubTypes_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.SubType> model_Entities_SubTypes_ItemsToRemove);

            // perform sterile additions and updates for Entities.SubTypes (Level 2) - extra keys will be added in a later pass where appropriate
            SubTypeRepository.AddSterilisedRange(model_Entities_SubTypes_ItemsToAdd);
            SubTypeRepository.UpdateSterilisedRange(model_Entities_SubTypes_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            SubTypeRepository.UpdateSterilisedRange(model_Entities_SubTypes_ItemsToRemove);

            // populate keys for Entities.Indexes (Level 2)
            PopulateEntities_IndexesKeys(newModelAggregates);

            // identify items to add, update and remove for Entities.Indexes (Level 2)
            IndexRepository.IdentifyItemsPerAction(
                model_Entities_Indexes_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes),
                out IEnumerable<BlueprintModels.Index> model_Entities_Indexes_ItemsToAdd,
                out IEnumerable<BlueprintModels.Index> model_Entities_Indexes_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.Index> model_Entities_Indexes_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.Index> model_Entities_Indexes_ItemsToRemove);

            // perform sterile additions and updates for Entities.Indexes (Level 2) - extra keys will be added in a later pass where appropriate
            IndexRepository.AddSterilisedRange(model_Entities_Indexes_ItemsToAdd);
            IndexRepository.UpdateSterilisedRange(model_Entities_Indexes_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            IndexRepository.UpdateSterilisedRange(model_Entities_Indexes_ItemsToRemove);

            //-------
            // Save Level 2
            //-------

            // save the changes to Level 2 objects
            DbUnitOfWork.SaveChanges();

            //-------
            // Handle Level 2 POST SAVE
            //-------

            // the act of saving means all newly added Level 2 items will now have unique keys.
            // propagate newly allocated keys of Level 2 items to child objects
            PropagateEnumerationsKeys(newModelAggregates);
            PropagateEntities_FieldFamiliesKeys(newModelAggregates);
            PropagateEntities_SubTypesKeys(newModelAggregates);
            PropagateEntities_IndexesKeys(newModelAggregates);

            //-------
            // Handle Level 3 PRE SAVE
            //-------

            // populate keys for Enumerations.EnumeratedValues (Level 3)
            PopulateEnumerations_EnumeratedValuesKeys(newModelAggregates);

            // identify items to add, update and remove for Enumerations.EnumeratedValues (Level 3)
            EnumerationMemberRepository.IdentifyItemsPerAction(
                model_Enumerations_EnumeratedValues_ItemsOld,
                newModelAggregates
                    .Where(model => model.Enumerations != null)
                    .SelectMany(model => model.Enumerations)
                    .Where(enumeration => enumeration.EnumeratedValues != null)
                    .SelectMany(enumeration => enumeration.EnumeratedValues),
                out IEnumerable<BlueprintModels.EnumerationMember> model_Enumerations_EnumeratedValues_ItemsToAdd,
                out IEnumerable<BlueprintModels.EnumerationMember> model_Enumerations_EnumeratedValues_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.EnumerationMember> model_Enumerations_EnumeratedValues_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.EnumerationMember> model_Enumerations_EnumeratedValues_ItemsToRemove);

            // perform sterile additions and updates for Enumerations.EnumeratedValues (Level 3) - extra keys will be added in a later pass where appropriate
            EnumerationMemberRepository.AddSterilisedRange(model_Enumerations_EnumeratedValues_ItemsToAdd);
            EnumerationMemberRepository.UpdateSterilisedRange(model_Enumerations_EnumeratedValues_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            EnumerationMemberRepository.UpdateSterilisedRange(model_Enumerations_EnumeratedValues_ItemsToRemove);

            // populate keys for Domains (Level 3)
            PopulateDomainsKeys(newModelAggregates);

            // identify items to add, update and remove for Domains (Level 3)
            DomainRepository.IdentifyItemsPerAction(
                model_Domains_ItemsOld,
                newModelAggregates
                    .Where(model => model.Domains != null)
                    .SelectMany(model => model.Domains),
                out IEnumerable<BlueprintModels.Domain> model_Domains_ItemsToAdd,
                out IEnumerable<BlueprintModels.Domain> model_Domains_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.Domain> model_Domains_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.Domain> model_Domains_ItemsToRemove);

            // perform sterile additions and updates for Domains (Level 3) - extra keys will be added in a later pass where appropriate
            DomainRepository.AddSterilisedRange(model_Domains_ItemsToAdd);
            DomainRepository.UpdateSterilisedRange(model_Domains_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            DomainRepository.UpdateSterilisedRange(model_Domains_ItemsToRemove);

            // populate keys for Entities.SubTypes.SubTypeFieldFamilies (Level 3)
            PopulateEntities_SubTypes_SubTypeFieldFamiliesKeys(newModelAggregates);

            // identify items to add, update and remove for Entities.SubTypes.SubTypeFieldFamilies (Level 3)
            SubTypeFieldFamilyRepository.IdentifyItemsPerAction(
                model_Entities_SubTypes_SubTypeFieldFamilies_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.SubTypes != null)
                    .SelectMany(entity => entity.SubTypes)
                    .Where(subType => subType.SubTypeFieldFamilies != null)
                    .SelectMany(subType => subType.SubTypeFieldFamilies),
                out IEnumerable<BlueprintModels.SubTypeFieldFamily> model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToAdd,
                out IEnumerable<BlueprintModels.SubTypeFieldFamily> model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.SubTypeFieldFamily> model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.SubTypeFieldFamily> model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToRemove);

            // perform sterile additions and updates for Entities.SubTypes.SubTypeFieldFamilies (Level 3) - extra keys will be added in a later pass where appropriate
            SubTypeFieldFamilyRepository.AddSterilisedRange(model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToAdd);
            SubTypeFieldFamilyRepository.UpdateSterilisedRange(model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            SubTypeFieldFamilyRepository.UpdateSterilisedRange(model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToRemove);

            // populate keys for Relationships (Level 3)
            PopulateRelationshipsKeys(newModelAggregates);

            // identify items to add, update and remove for Relationships (Level 3)
            RelationshipRepository.IdentifyItemsPerAction(
                model_Relationships_ItemsOld,
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships),
                out IEnumerable<BlueprintModels.Relationship> model_Relationships_ItemsToAdd,
                out IEnumerable<BlueprintModels.Relationship> model_Relationships_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.Relationship> model_Relationships_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.Relationship> model_Relationships_ItemsToRemove);

            // perform sterile additions and updates for Relationships (Level 3) - extra keys will be added in a later pass where appropriate
            RelationshipRepository.AddSterilisedRange(model_Relationships_ItemsToAdd);
            RelationshipRepository.UpdateSterilisedRange(model_Relationships_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            RelationshipRepository.UpdateSterilisedRange(model_Relationships_ItemsToRemove);

            //-------
            // Save Level 3
            //-------

            // save the changes to Level 3 objects
            DbUnitOfWork.SaveChanges();

            //-------
            // Handle Level 3 POST SAVE
            //-------

            // the act of saving means all newly added Level 3 items will now have unique keys.
            // propagate newly allocated keys of Level 3 items to child objects
            PropagateDomainsKeys(newModelAggregates);
            PropagateRelationshipsKeys(newModelAggregates);

            //-------
            // Handle Level 4 PRE SAVE
            //-------

            // populate keys for Entities.Fields (Level 4)
            PopulateEntities_FieldsKeys(newModelAggregates);

            // identify items to add, update and remove for Entities.Fields (Level 4)
            FieldRepository.IdentifyItemsPerAction(
                model_Entities_Fields_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Fields != null)
                    .SelectMany(entity => entity.Fields),
                out IEnumerable<BlueprintModels.Field> model_Entities_Fields_ItemsToAdd,
                out IEnumerable<BlueprintModels.Field> model_Entities_Fields_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.Field> model_Entities_Fields_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.Field> model_Entities_Fields_ItemsToRemove);

            // perform sterile additions and updates for Entities.Fields (Level 4) - extra keys will be added in a later pass where appropriate
            FieldRepository.AddSterilisedRange(model_Entities_Fields_ItemsToAdd);
            FieldRepository.UpdateSterilisedRange(model_Entities_Fields_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            FieldRepository.UpdateSterilisedRange(model_Entities_Fields_ItemsToRemove);

            //-------
            // Save Level 4
            //-------

            // save the changes to Level 4 objects
            DbUnitOfWork.SaveChanges();

            //-------
            // Handle Level 4 POST SAVE
            //-------

            // the act of saving means all newly added Level 4 items will now have unique keys.
            // propagate newly allocated keys of Level 4 items to child objects
            PropagateEntities_FieldsKeys(newModelAggregates);

            //-------
            // Handle Level 5 PRE SAVE
            //-------

            // populate keys for Entities.Indexes.IndexFields (Level 5)
            PopulateEntities_Indexes_IndexFieldsKeys(newModelAggregates);

            // identify items to add, update and remove for Entities.Indexes.IndexFields (Level 5)
            IndexFieldRepository.IdentifyItemsPerAction(
                model_Entities_Indexes_IndexFields_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.IndexFields != null)
                    .SelectMany(index => index.IndexFields),
                out IEnumerable<BlueprintModels.IndexField> model_Entities_Indexes_IndexFields_ItemsToAdd,
                out IEnumerable<BlueprintModels.IndexField> model_Entities_Indexes_IndexFields_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.IndexField> model_Entities_Indexes_IndexFields_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.IndexField> model_Entities_Indexes_IndexFields_ItemsToRemove);

            // perform sterile additions and updates for Entities.Indexes.IndexFields (Level 5) - extra keys will be added in a later pass where appropriate
            IndexFieldRepository.AddSterilisedRange(model_Entities_Indexes_IndexFields_ItemsToAdd);
            IndexFieldRepository.UpdateSterilisedRange(model_Entities_Indexes_IndexFields_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            IndexFieldRepository.UpdateSterilisedRange(model_Entities_Indexes_IndexFields_ItemsToRemove);

            // populate keys for Entities.Indexes.LogicalIndexFields (Level 5)
            PopulateEntities_Indexes_LogicalIndexFieldsKeys(newModelAggregates);

            // identify items to add, update and remove for Entities.Indexes.LogicalIndexFields (Level 5)
            LogicalIndexFieldRepository.IdentifyItemsPerAction(
                model_Entities_Indexes_LogicalIndexFields_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.LogicalIndexFields != null)
                    .SelectMany(index => index.LogicalIndexFields),
                out IEnumerable<BlueprintModels.LogicalIndexField> model_Entities_Indexes_LogicalIndexFields_ItemsToAdd,
                out IEnumerable<BlueprintModels.LogicalIndexField> model_Entities_Indexes_LogicalIndexFields_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.LogicalIndexField> model_Entities_Indexes_LogicalIndexFields_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.LogicalIndexField> model_Entities_Indexes_LogicalIndexFields_ItemsToRemove);

            // perform sterile additions and updates for Entities.Indexes.LogicalIndexFields (Level 5) - extra keys will be added in a later pass where appropriate
            LogicalIndexFieldRepository.AddSterilisedRange(model_Entities_Indexes_LogicalIndexFields_ItemsToAdd);
            LogicalIndexFieldRepository.UpdateSterilisedRange(model_Entities_Indexes_LogicalIndexFields_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            LogicalIndexFieldRepository.UpdateSterilisedRange(model_Entities_Indexes_LogicalIndexFields_ItemsToRemove);

            // populate keys for Entities.Indexes.LogicalBusinessFields (Level 5)
            PopulateEntities_Indexes_LogicalBusinessFieldsKeys(newModelAggregates);

            // identify items to add, update and remove for Entities.Indexes.LogicalBusinessFields (Level 5)
            LogicalBusinessIndexFieldRepository.IdentifyItemsPerAction(
                model_Entities_Indexes_LogicalBusinessFields_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.LogicalBusinessFields != null)
                    .SelectMany(index => index.LogicalBusinessFields),
                out IEnumerable<BlueprintModels.LogicalBusinessIndexField> model_Entities_Indexes_LogicalBusinessFields_ItemsToAdd,
                out IEnumerable<BlueprintModels.LogicalBusinessIndexField> model_Entities_Indexes_LogicalBusinessFields_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.LogicalBusinessIndexField> model_Entities_Indexes_LogicalBusinessFields_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.LogicalBusinessIndexField> model_Entities_Indexes_LogicalBusinessFields_ItemsToRemove);

            // perform sterile additions and updates for Entities.Indexes.LogicalBusinessFields (Level 5) - extra keys will be added in a later pass where appropriate
            LogicalBusinessIndexFieldRepository.AddSterilisedRange(model_Entities_Indexes_LogicalBusinessFields_ItemsToAdd);
            LogicalBusinessIndexFieldRepository.UpdateSterilisedRange(model_Entities_Indexes_LogicalBusinessFields_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            LogicalBusinessIndexFieldRepository.UpdateSterilisedRange(model_Entities_Indexes_LogicalBusinessFields_ItemsToRemove);

            // populate keys for Entities.Indexes.BusinessFields (Level 5)
            PopulateEntities_Indexes_BusinessFieldsKeys(newModelAggregates);

            // identify items to add, update and remove for Entities.Indexes.BusinessFields (Level 5)
            BusinessIndexFieldRepository.IdentifyItemsPerAction(
                model_Entities_Indexes_BusinessFields_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.BusinessFields != null)
                    .SelectMany(index => index.BusinessFields),
                out IEnumerable<BlueprintModels.BusinessIndexField> model_Entities_Indexes_BusinessFields_ItemsToAdd,
                out IEnumerable<BlueprintModels.BusinessIndexField> model_Entities_Indexes_BusinessFields_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.BusinessIndexField> model_Entities_Indexes_BusinessFields_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.BusinessIndexField> model_Entities_Indexes_BusinessFields_ItemsToRemove);

            // perform sterile additions and updates for Entities.Indexes.BusinessFields (Level 5) - extra keys will be added in a later pass where appropriate
            BusinessIndexFieldRepository.AddSterilisedRange(model_Entities_Indexes_BusinessFields_ItemsToAdd);
            BusinessIndexFieldRepository.UpdateSterilisedRange(model_Entities_Indexes_BusinessFields_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            BusinessIndexFieldRepository.UpdateSterilisedRange(model_Entities_Indexes_BusinessFields_ItemsToRemove);

            //-------
            // Save Level 5
            //-------

            // save the changes to Level 5 objects
            DbUnitOfWork.SaveChanges();

            //-------
            // Handle Level 5 POST SAVE
            //-------

            // the act of saving means all newly added Level 5 items will now have unique keys.
            // propagate newly allocated keys of Level 5 items to child objects
            PropagateEntities_Indexes_IndexFieldsKeys(newModelAggregates);
            PropagateEntities_Indexes_LogicalIndexFieldsKeys(newModelAggregates);
            PropagateEntities_Indexes_LogicalBusinessFieldsKeys(newModelAggregates);
            PropagateEntities_Indexes_BusinessFieldsKeys(newModelAggregates);

            //-------
            // Handle Level 6 PRE SAVE
            //-------

            // populate keys for Relationships.RelationshipFields (Level 6)
            PopulateRelationships_RelationshipFieldsKeys(newModelAggregates);

            // identify items to add, update and remove for Relationships.RelationshipFields (Level 6)
            RelationshipFieldRepository.IdentifyItemsPerAction(
                model_Relationships_RelationshipFields_ItemsOld,
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.RelationshipFields != null)
                    .SelectMany(relationship => relationship.RelationshipFields),
                out IEnumerable<BlueprintModels.RelationshipField> model_Relationships_RelationshipFields_ItemsToAdd,
                out IEnumerable<BlueprintModels.RelationshipField> model_Relationships_RelationshipFields_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.RelationshipField> model_Relationships_RelationshipFields_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.RelationshipField> model_Relationships_RelationshipFields_ItemsToRemove);

            // perform sterile additions and updates for Relationships.RelationshipFields (Level 6) - extra keys will be added in a later pass where appropriate
            RelationshipFieldRepository.AddSterilisedRange(model_Relationships_RelationshipFields_ItemsToAdd);
            RelationshipFieldRepository.UpdateSterilisedRange(model_Relationships_RelationshipFields_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            RelationshipFieldRepository.UpdateSterilisedRange(model_Relationships_RelationshipFields_ItemsToRemove);

            // populate keys for Relationships.LogicalRelationshipFields (Level 6)
            PopulateRelationships_LogicalRelationshipFieldsKeys(newModelAggregates);

            // identify items to add, update and remove for Relationships.LogicalRelationshipFields (Level 6)
            LogicalRelationshipFieldRepository.IdentifyItemsPerAction(
                model_Relationships_LogicalRelationshipFields_ItemsOld,
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.LogicalRelationshipFields != null)
                    .SelectMany(relationship => relationship.LogicalRelationshipFields),
                out IEnumerable<BlueprintModels.LogicalRelationshipField> model_Relationships_LogicalRelationshipFields_ItemsToAdd,
                out IEnumerable<BlueprintModels.LogicalRelationshipField> model_Relationships_LogicalRelationshipFields_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.LogicalRelationshipField> model_Relationships_LogicalRelationshipFields_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.LogicalRelationshipField> model_Relationships_LogicalRelationshipFields_ItemsToRemove);

            // perform sterile additions and updates for Relationships.LogicalRelationshipFields (Level 6) - extra keys will be added in a later pass where appropriate
            LogicalRelationshipFieldRepository.AddSterilisedRange(model_Relationships_LogicalRelationshipFields_ItemsToAdd);
            LogicalRelationshipFieldRepository.UpdateSterilisedRange(model_Relationships_LogicalRelationshipFields_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            LogicalRelationshipFieldRepository.UpdateSterilisedRange(model_Relationships_LogicalRelationshipFields_ItemsToRemove);

            // populate keys for Relationships.LogicalBusinessRelationshipFields (Level 6)
            PopulateRelationships_LogicalBusinessRelationshipFieldsKeys(newModelAggregates);

            // identify items to add, update and remove for Relationships.LogicalBusinessRelationshipFields (Level 6)
            LogicalBusinessRelationshipFieldRepository.IdentifyItemsPerAction(
                model_Relationships_LogicalBusinessRelationshipFields_ItemsOld,
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.LogicalBusinessRelationshipFields != null)
                    .SelectMany(relationship => relationship.LogicalBusinessRelationshipFields),
                out IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> model_Relationships_LogicalBusinessRelationshipFields_ItemsToAdd,
                out IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> model_Relationships_LogicalBusinessRelationshipFields_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> model_Relationships_LogicalBusinessRelationshipFields_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> model_Relationships_LogicalBusinessRelationshipFields_ItemsToRemove);

            // perform sterile additions and updates for Relationships.LogicalBusinessRelationshipFields (Level 6) - extra keys will be added in a later pass where appropriate
            LogicalBusinessRelationshipFieldRepository.AddSterilisedRange(model_Relationships_LogicalBusinessRelationshipFields_ItemsToAdd);
            LogicalBusinessRelationshipFieldRepository.UpdateSterilisedRange(model_Relationships_LogicalBusinessRelationshipFields_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            LogicalBusinessRelationshipFieldRepository.UpdateSterilisedRange(model_Relationships_LogicalBusinessRelationshipFields_ItemsToRemove);

            // populate keys for Relationships.BusinessRelationshipFields (Level 6)
            PopulateRelationships_BusinessRelationshipFieldsKeys(newModelAggregates);

            // identify items to add, update and remove for Relationships.BusinessRelationshipFields (Level 6)
            BusinessRelationshipFieldRepository.IdentifyItemsPerAction(
                model_Relationships_BusinessRelationshipFields_ItemsOld,
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.BusinessRelationshipFields != null)
                    .SelectMany(relationship => relationship.BusinessRelationshipFields),
                out IEnumerable<BlueprintModels.BusinessRelationshipField> model_Relationships_BusinessRelationshipFields_ItemsToAdd,
                out IEnumerable<BlueprintModels.BusinessRelationshipField> model_Relationships_BusinessRelationshipFields_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.BusinessRelationshipField> model_Relationships_BusinessRelationshipFields_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.BusinessRelationshipField> model_Relationships_BusinessRelationshipFields_ItemsToRemove);

            // perform sterile additions and updates for Relationships.BusinessRelationshipFields (Level 6) - extra keys will be added in a later pass where appropriate
            BusinessRelationshipFieldRepository.AddSterilisedRange(model_Relationships_BusinessRelationshipFields_ItemsToAdd);
            BusinessRelationshipFieldRepository.UpdateSterilisedRange(model_Relationships_BusinessRelationshipFields_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            BusinessRelationshipFieldRepository.UpdateSterilisedRange(model_Relationships_BusinessRelationshipFields_ItemsToRemove);

            //-------
            // Save Level 6
            //-------

            // save changes...
            DbUnitOfWork.SaveChanges();

            // ...and clear the cache so that entities are no longer tracked
            DbUnitOfWork.ClearCache();

            //-------
            // Perform removals and a second round of updates
            //-------

            // now perform removals and a second round of updates working from the bottom up
            // Level 6

            if (model_Relationships_RelationshipFields_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Relationships_RelationshipFields that require further updates (Level 6)
                RelationshipFieldRepository.PopulateForeignKeyValuesFromParents(model_Relationships_RelationshipFields_ItemsToUpdate2);
                RelationshipFieldRepository.PopulateMissingPrimaryKeysIfKnown(model_Relationships_RelationshipFields_ItemsToUpdate2);
                // and perform the updates
                RelationshipFieldRepository.UpdateRange(model_Relationships_RelationshipFields_ItemsToUpdate2);
            }
            RelationshipFieldRepository.RemoveRange(model_Relationships_RelationshipFields_ItemsToRemove);

            if (model_Relationships_LogicalRelationshipFields_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Relationships_LogicalRelationshipFields that require further updates (Level 6)
                LogicalRelationshipFieldRepository.PopulateForeignKeyValuesFromParents(model_Relationships_LogicalRelationshipFields_ItemsToUpdate2);
                LogicalRelationshipFieldRepository.PopulateMissingPrimaryKeysIfKnown(model_Relationships_LogicalRelationshipFields_ItemsToUpdate2);
                // and perform the updates
                LogicalRelationshipFieldRepository.UpdateRange(model_Relationships_LogicalRelationshipFields_ItemsToUpdate2);
            }
            LogicalRelationshipFieldRepository.RemoveRange(model_Relationships_LogicalRelationshipFields_ItemsToRemove);

            if (model_Relationships_LogicalBusinessRelationshipFields_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Relationships_LogicalBusinessRelationshipFields that require further updates (Level 6)
                LogicalBusinessRelationshipFieldRepository.PopulateForeignKeyValuesFromParents(model_Relationships_LogicalBusinessRelationshipFields_ItemsToUpdate2);
                LogicalBusinessRelationshipFieldRepository.PopulateMissingPrimaryKeysIfKnown(model_Relationships_LogicalBusinessRelationshipFields_ItemsToUpdate2);
                // and perform the updates
                LogicalBusinessRelationshipFieldRepository.UpdateRange(model_Relationships_LogicalBusinessRelationshipFields_ItemsToUpdate2);
            }
            LogicalBusinessRelationshipFieldRepository.RemoveRange(model_Relationships_LogicalBusinessRelationshipFields_ItemsToRemove);

            if (model_Relationships_BusinessRelationshipFields_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Relationships_BusinessRelationshipFields that require further updates (Level 6)
                BusinessRelationshipFieldRepository.PopulateForeignKeyValuesFromParents(model_Relationships_BusinessRelationshipFields_ItemsToUpdate2);
                BusinessRelationshipFieldRepository.PopulateMissingPrimaryKeysIfKnown(model_Relationships_BusinessRelationshipFields_ItemsToUpdate2);
                // and perform the updates
                BusinessRelationshipFieldRepository.UpdateRange(model_Relationships_BusinessRelationshipFields_ItemsToUpdate2);
            }
            BusinessRelationshipFieldRepository.RemoveRange(model_Relationships_BusinessRelationshipFields_ItemsToRemove);

            // save changes...
            DbUnitOfWork.SaveChanges();

            // ...and clear the cache so that entities are no longer tracked
            DbUnitOfWork.ClearCache();

            // Level 5

            if (model_Entities_Indexes_IndexFields_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_Indexes_IndexFields that require further updates (Level 5)
                IndexFieldRepository.PopulateForeignKeyValuesFromParents(model_Entities_Indexes_IndexFields_ItemsToUpdate2);
                IndexFieldRepository.PopulateMissingPrimaryKeysIfKnown(model_Entities_Indexes_IndexFields_ItemsToUpdate2);
                // and perform the updates
                IndexFieldRepository.UpdateRange(model_Entities_Indexes_IndexFields_ItemsToUpdate2);
            }
            IndexFieldRepository.RemoveRange(model_Entities_Indexes_IndexFields_ItemsToRemove);

            if (model_Entities_Indexes_LogicalIndexFields_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_Indexes_LogicalIndexFields that require further updates (Level 5)
                LogicalIndexFieldRepository.PopulateForeignKeyValuesFromParents(model_Entities_Indexes_LogicalIndexFields_ItemsToUpdate2);
                LogicalIndexFieldRepository.PopulateMissingPrimaryKeysIfKnown(model_Entities_Indexes_LogicalIndexFields_ItemsToUpdate2);
                // and perform the updates
                LogicalIndexFieldRepository.UpdateRange(model_Entities_Indexes_LogicalIndexFields_ItemsToUpdate2);
            }
            LogicalIndexFieldRepository.RemoveRange(model_Entities_Indexes_LogicalIndexFields_ItemsToRemove);

            if (model_Entities_Indexes_LogicalBusinessFields_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_Indexes_LogicalBusinessFields that require further updates (Level 5)
                LogicalBusinessIndexFieldRepository.PopulateForeignKeyValuesFromParents(model_Entities_Indexes_LogicalBusinessFields_ItemsToUpdate2);
                LogicalBusinessIndexFieldRepository.PopulateMissingPrimaryKeysIfKnown(model_Entities_Indexes_LogicalBusinessFields_ItemsToUpdate2);
                // and perform the updates
                LogicalBusinessIndexFieldRepository.UpdateRange(model_Entities_Indexes_LogicalBusinessFields_ItemsToUpdate2);
            }
            LogicalBusinessIndexFieldRepository.RemoveRange(model_Entities_Indexes_LogicalBusinessFields_ItemsToRemove);

            if (model_Entities_Indexes_BusinessFields_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_Indexes_BusinessFields that require further updates (Level 5)
                BusinessIndexFieldRepository.PopulateForeignKeyValuesFromParents(model_Entities_Indexes_BusinessFields_ItemsToUpdate2);
                BusinessIndexFieldRepository.PopulateMissingPrimaryKeysIfKnown(model_Entities_Indexes_BusinessFields_ItemsToUpdate2);
                // and perform the updates
                BusinessIndexFieldRepository.UpdateRange(model_Entities_Indexes_BusinessFields_ItemsToUpdate2);
            }
            BusinessIndexFieldRepository.RemoveRange(model_Entities_Indexes_BusinessFields_ItemsToRemove);

            // save changes...
            DbUnitOfWork.SaveChanges();

            // ...and clear the cache so that entities are no longer tracked
            DbUnitOfWork.ClearCache();

            // Level 4

            if (model_Entities_Fields_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_Fields that require further updates (Level 4)
                FieldRepository.PopulateForeignKeyValuesFromParents(model_Entities_Fields_ItemsToUpdate2);
                FieldRepository.PopulateMissingPrimaryKeysIfKnown(model_Entities_Fields_ItemsToUpdate2);
                // and perform the updates
                FieldRepository.UpdateRange(model_Entities_Fields_ItemsToUpdate2);
            }
            FieldRepository.RemoveRange(model_Entities_Fields_ItemsToRemove);

            // save changes...
            DbUnitOfWork.SaveChanges();

            // ...and clear the cache so that entities are no longer tracked
            DbUnitOfWork.ClearCache();

            // Level 3

            if (model_Enumerations_EnumeratedValues_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Enumerations_EnumeratedValues that require further updates (Level 3)
                EnumerationMemberRepository.PopulateForeignKeyValuesFromParents(model_Enumerations_EnumeratedValues_ItemsToUpdate2);
                EnumerationMemberRepository.PopulateMissingPrimaryKeysIfKnown(model_Enumerations_EnumeratedValues_ItemsToUpdate2);
                // and perform the updates
                EnumerationMemberRepository.UpdateRange(model_Enumerations_EnumeratedValues_ItemsToUpdate2);
            }
            EnumerationMemberRepository.RemoveRange(model_Enumerations_EnumeratedValues_ItemsToRemove);

            if (model_Domains_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Domains that require further updates (Level 3)
                DomainRepository.PopulateForeignKeyValuesFromParents(model_Domains_ItemsToUpdate2);
                DomainRepository.PopulateMissingPrimaryKeysIfKnown(model_Domains_ItemsToUpdate2);
                // and perform the updates
                DomainRepository.UpdateRange(model_Domains_ItemsToUpdate2);
            }
            DomainRepository.RemoveRange(model_Domains_ItemsToRemove);

            if (model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_SubTypes_SubTypeFieldFamilies that require further updates (Level 3)
                SubTypeFieldFamilyRepository.PopulateForeignKeyValuesFromParents(model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToUpdate2);
                SubTypeFieldFamilyRepository.PopulateMissingPrimaryKeysIfKnown(model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToUpdate2);
                // and perform the updates
                SubTypeFieldFamilyRepository.UpdateRange(model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToUpdate2);
            }
            SubTypeFieldFamilyRepository.RemoveRange(model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToRemove);

            if (model_Relationships_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Relationships that require further updates (Level 3)
                RelationshipRepository.PopulateForeignKeyValuesFromParents(model_Relationships_ItemsToUpdate2);
                RelationshipRepository.PopulateMissingPrimaryKeysIfKnown(model_Relationships_ItemsToUpdate2);
                // and perform the updates
                RelationshipRepository.UpdateRange(model_Relationships_ItemsToUpdate2);
            }
            RelationshipRepository.RemoveRange(model_Relationships_ItemsToRemove);

            // save changes...
            DbUnitOfWork.SaveChanges();

            // ...and clear the cache so that entities are no longer tracked
            DbUnitOfWork.ClearCache();

            // Level 2

            if (model_Enumerations_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Enumerations that require further updates (Level 2)
                EnumerationRepository.PopulateForeignKeyValuesFromParents(model_Enumerations_ItemsToUpdate2);
                EnumerationRepository.PopulateMissingPrimaryKeysIfKnown(model_Enumerations_ItemsToUpdate2);
                // and perform the updates
                EnumerationRepository.UpdateRange(model_Enumerations_ItemsToUpdate2);
            }
            EnumerationRepository.RemoveRange(model_Enumerations_ItemsToRemove);

            if (model_Entities_Includes_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_Includes that require further updates (Level 2)
                EntityIncludePathRepository.PopulateForeignKeyValuesFromParents(model_Entities_Includes_ItemsToUpdate2);
                EntityIncludePathRepository.PopulateMissingPrimaryKeysIfKnown(model_Entities_Includes_ItemsToUpdate2);
                // and perform the updates
                EntityIncludePathRepository.UpdateRange(model_Entities_Includes_ItemsToUpdate2);
            }
            EntityIncludePathRepository.RemoveRange(model_Entities_Includes_ItemsToRemove);

            if (model_Entities_FieldFamilies_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_FieldFamilies that require further updates (Level 2)
                FieldFamilyRepository.PopulateForeignKeyValuesFromParents(model_Entities_FieldFamilies_ItemsToUpdate2);
                FieldFamilyRepository.PopulateMissingPrimaryKeysIfKnown(model_Entities_FieldFamilies_ItemsToUpdate2);
                // and perform the updates
                FieldFamilyRepository.UpdateRange(model_Entities_FieldFamilies_ItemsToUpdate2);
            }
            FieldFamilyRepository.RemoveRange(model_Entities_FieldFamilies_ItemsToRemove);

            if (model_Entities_SubTypes_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_SubTypes that require further updates (Level 2)
                SubTypeRepository.PopulateForeignKeyValuesFromParents(model_Entities_SubTypes_ItemsToUpdate2);
                SubTypeRepository.PopulateMissingPrimaryKeysIfKnown(model_Entities_SubTypes_ItemsToUpdate2);
                // and perform the updates
                SubTypeRepository.UpdateRange(model_Entities_SubTypes_ItemsToUpdate2);
            }
            SubTypeRepository.RemoveRange(model_Entities_SubTypes_ItemsToRemove);

            if (model_Entities_Indexes_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_Indexes that require further updates (Level 2)
                IndexRepository.PopulateForeignKeyValuesFromParents(model_Entities_Indexes_ItemsToUpdate2);
                IndexRepository.PopulateMissingPrimaryKeysIfKnown(model_Entities_Indexes_ItemsToUpdate2);
                // and perform the updates
                IndexRepository.UpdateRange(model_Entities_Indexes_ItemsToUpdate2);
            }
            IndexRepository.RemoveRange(model_Entities_Indexes_ItemsToRemove);

            // save changes...
            DbUnitOfWork.SaveChanges();

            // ...and clear the cache so that entities are no longer tracked
            DbUnitOfWork.ClearCache();

            // Level 1

            if (model_DataTypes_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for DataTypes that require further updates (Level 1)
                DataTypeRepository.PopulateForeignKeyValuesFromParents(model_DataTypes_ItemsToUpdate2);
                DataTypeRepository.PopulateMissingPrimaryKeysIfKnown(model_DataTypes_ItemsToUpdate2);
                // and perform the updates
                DataTypeRepository.UpdateRange(model_DataTypes_ItemsToUpdate2);
            }
            DataTypeRepository.RemoveRange(model_DataTypes_ItemsToRemove);

            if (model_Entities_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities that require further updates (Level 1)
                EntityRepository.PopulateForeignKeyValuesFromParents(model_Entities_ItemsToUpdate2);
                EntityRepository.PopulateMissingPrimaryKeysIfKnown(model_Entities_ItemsToUpdate2);
                // and perform the updates
                EntityRepository.UpdateRange(model_Entities_ItemsToUpdate2);
            }
            EntityRepository.RemoveRange(model_Entities_ItemsToRemove);

            // save changes...
            DbUnitOfWork.SaveChanges();

            // ...and clear the cache so that entities are no longer tracked
            DbUnitOfWork.ClearCache();

            // Level 0

            if (model_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Model (Aggregate Root)
                PopulateForeignKeyValuesFromParents(model_ItemsToUpdate2);
                PopulateMissingPrimaryKeysIfKnown(model_ItemsToUpdate2);
                // and perform the updates
                UpdateRange(model_ItemsToUpdate2);
            }
            RemoveRange(model_ItemsToRemove);

            //-------
            // Save removals and second round of updates
            //-------

            // save changes
            DbUnitOfWork.SaveChanges();
        }

        /// <summary>
        /// Method to identify and perform necessary changes
        /// </summary>
        /// <param name="oldItems"></param>
        /// <param name="newItems"></param>
        /// <returns></returns>
        protected override async Task AddAndUpdateAndRemoveEntitiesForAggregatesAsync(
            IEnumerable<BlueprintModels.Model> oldItems,
            IEnumerable<BlueprintModels.Model> newItems)
        {
            // renumber items as required
            RenumberNestedObjects(newItems, true);

            IQueryable<BlueprintModels.Model> newModelAggregates = newItems.AsQueryable();
            IQueryable<BlueprintModels.Model> oldModelAggregates = oldItems.AsQueryable();

            //-------
            // Identify old items
            //-------

            IdentifyOldItems(
                oldModelAggregates,
                out IEnumerable<BlueprintModels.Model> model_ItemsOld,
                out IEnumerable<BlueprintModels.DataType> model_DataTypes_ItemsOld,
                out IEnumerable<BlueprintModels.Entity> model_Entities_ItemsOld,
                out IEnumerable<BlueprintModels.Enumeration> model_Enumerations_ItemsOld,
                out IEnumerable<BlueprintModels.EntityIncludePath> model_Entities_Includes_ItemsOld,
                out IEnumerable<BlueprintModels.FieldFamily> model_Entities_FieldFamilies_ItemsOld,
                out IEnumerable<BlueprintModels.SubType> model_Entities_SubTypes_ItemsOld,
                out IEnumerable<BlueprintModels.Index> model_Entities_Indexes_ItemsOld,
                out IEnumerable<BlueprintModels.EnumerationMember> model_Enumerations_EnumeratedValues_ItemsOld,
                out IEnumerable<BlueprintModels.Domain> model_Domains_ItemsOld,
                out IEnumerable<BlueprintModels.SubTypeFieldFamily> model_Entities_SubTypes_SubTypeFieldFamilies_ItemsOld,
                out IEnumerable<BlueprintModels.Relationship> model_Relationships_ItemsOld,
                out IEnumerable<BlueprintModels.Field> model_Entities_Fields_ItemsOld,
                out IEnumerable<BlueprintModels.IndexField> model_Entities_Indexes_IndexFields_ItemsOld,
                out IEnumerable<BlueprintModels.LogicalIndexField> model_Entities_Indexes_LogicalIndexFields_ItemsOld,
                out IEnumerable<BlueprintModels.LogicalBusinessIndexField> model_Entities_Indexes_LogicalBusinessFields_ItemsOld,
                out IEnumerable<BlueprintModels.BusinessIndexField> model_Entities_Indexes_BusinessFields_ItemsOld,
                out IEnumerable<BlueprintModels.RelationshipField> model_Relationships_RelationshipFields_ItemsOld,
                out IEnumerable<BlueprintModels.LogicalRelationshipField> model_Relationships_LogicalRelationshipFields_ItemsOld,
                out IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> model_Relationships_LogicalBusinessRelationshipFields_ItemsOld,
                out IEnumerable<BlueprintModels.BusinessRelationshipField> model_Relationships_BusinessRelationshipFields_ItemsOld);

            //-------
            // Handle Level 0 PRE SAVE
            //-------

            // populate keys for Model (Aggregate Root)
            await PopulateModelKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Model (Aggregate Root)
            IdentifyItemsPerAction(
                model_ItemsOld,
                newModelAggregates,
                out IEnumerable<BlueprintModels.Model> model_ItemsToAdd,
                out IEnumerable<BlueprintModels.Model> model_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.Model> model_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.Model> model_ItemsToRemove);

            // perform sterile additions and updates for Model (Aggregate Root) - extra keys will be added in a later pass where appropriate
            AddSterilisedRange(model_ItemsToAdd);
            await UpdateSterilisedRangeAsync(model_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await UpdateSterilisedRangeAsync(model_ItemsToRemove);

            //-------
            // Save Level 0
            //-------

            // save the changes to Level 0 objects
            await DbUnitOfWork.SaveChangesAsync();

            //-------
            // Handle Level 0 POST SAVE
            //-------

            // the act of saving means all newly added Level 0 items will now have unique keys.
            // propagate newly allocated keys of Level 0 items to child objects
            PropagateModelKeys(newModelAggregates);

            //-------
            // Handle Level 1 PRE SAVE
            //-------

            // populate keys for DataTypes (Level 1)
            await PopulateDataTypesKeysAsync(newModelAggregates);

            // identify items to add, update and remove for DataTypes (Level 1)
            DataTypeRepository.IdentifyItemsPerAction(
                model_DataTypes_ItemsOld,
                newModelAggregates
                    .Where(model => model.DataTypes != null)
                    .SelectMany(model => model.DataTypes),
                out IEnumerable<BlueprintModels.DataType> model_DataTypes_ItemsToAdd,
                out IEnumerable<BlueprintModels.DataType> model_DataTypes_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.DataType> model_DataTypes_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.DataType> model_DataTypes_ItemsToRemove);

            // perform sterile additions and updates for DataTypes (Level 1) - extra keys will be added in a later pass where appropriate
            DataTypeRepository.AddSterilisedRange(model_DataTypes_ItemsToAdd);
            await DataTypeRepository.UpdateSterilisedRangeAsync(model_DataTypes_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await DataTypeRepository.UpdateSterilisedRangeAsync(model_DataTypes_ItemsToRemove);

            // populate keys for Entities (Level 1)
            await PopulateEntitiesKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Entities (Level 1)
            EntityRepository.IdentifyItemsPerAction(
                model_Entities_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities),
                out IEnumerable<BlueprintModels.Entity> model_Entities_ItemsToAdd,
                out IEnumerable<BlueprintModels.Entity> model_Entities_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.Entity> model_Entities_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.Entity> model_Entities_ItemsToRemove);

            // perform sterile additions and updates for Entities (Level 1) - extra keys will be added in a later pass where appropriate
            EntityRepository.AddSterilisedRange(model_Entities_ItemsToAdd);
            await EntityRepository.UpdateSterilisedRangeAsync(model_Entities_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await EntityRepository.UpdateSterilisedRangeAsync(model_Entities_ItemsToRemove);

            //-------
            // Save Level 1
            //-------

            // save the changes to Level 1 objects
            await DbUnitOfWork.SaveChangesAsync();

            //-------
            // Handle Level 1 POST SAVE
            //-------

            // the act of saving means all newly added Level 1 items will now have unique keys.
            // propagate newly allocated keys of Level 1 items to child objects
            PropagateDataTypesKeys(newModelAggregates);
            PropagateEntitiesKeys(newModelAggregates);

            //-------
            // Handle Level 2 PRE SAVE
            //-------

            // populate keys for Enumerations (Level 2)
            await PopulateEnumerationsKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Enumerations (Level 2)
            EnumerationRepository.IdentifyItemsPerAction(
                model_Enumerations_ItemsOld,
                newModelAggregates
                    .Where(model => model.Enumerations != null)
                    .SelectMany(model => model.Enumerations),
                out IEnumerable<BlueprintModels.Enumeration> model_Enumerations_ItemsToAdd,
                out IEnumerable<BlueprintModels.Enumeration> model_Enumerations_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.Enumeration> model_Enumerations_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.Enumeration> model_Enumerations_ItemsToRemove);

            // perform sterile additions and updates for Enumerations (Level 2) - extra keys will be added in a later pass where appropriate
            EnumerationRepository.AddSterilisedRange(model_Enumerations_ItemsToAdd);
            await EnumerationRepository.UpdateSterilisedRangeAsync(model_Enumerations_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await EnumerationRepository.UpdateSterilisedRangeAsync(model_Enumerations_ItemsToRemove);

            // populate keys for Entities.Includes (Level 2)
            await PopulateEntities_IncludesKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Entities.Includes (Level 2)
            EntityIncludePathRepository.IdentifyItemsPerAction(
                model_Entities_Includes_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Includes != null)
                    .SelectMany(entity => entity.Includes),
                out IEnumerable<BlueprintModels.EntityIncludePath> model_Entities_Includes_ItemsToAdd,
                out IEnumerable<BlueprintModels.EntityIncludePath> model_Entities_Includes_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.EntityIncludePath> model_Entities_Includes_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.EntityIncludePath> model_Entities_Includes_ItemsToRemove);

            // perform sterile additions and updates for Entities.Includes (Level 2) - extra keys will be added in a later pass where appropriate
            EntityIncludePathRepository.AddSterilisedRange(model_Entities_Includes_ItemsToAdd);
            await EntityIncludePathRepository.UpdateSterilisedRangeAsync(model_Entities_Includes_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await EntityIncludePathRepository.UpdateSterilisedRangeAsync(model_Entities_Includes_ItemsToRemove);

            // populate keys for Entities.FieldFamilies (Level 2)
            await PopulateEntities_FieldFamiliesKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Entities.FieldFamilies (Level 2)
            FieldFamilyRepository.IdentifyItemsPerAction(
                model_Entities_FieldFamilies_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.FieldFamilies != null)
                    .SelectMany(entity => entity.FieldFamilies),
                out IEnumerable<BlueprintModels.FieldFamily> model_Entities_FieldFamilies_ItemsToAdd,
                out IEnumerable<BlueprintModels.FieldFamily> model_Entities_FieldFamilies_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.FieldFamily> model_Entities_FieldFamilies_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.FieldFamily> model_Entities_FieldFamilies_ItemsToRemove);

            // perform sterile additions and updates for Entities.FieldFamilies (Level 2) - extra keys will be added in a later pass where appropriate
            FieldFamilyRepository.AddSterilisedRange(model_Entities_FieldFamilies_ItemsToAdd);
            await FieldFamilyRepository.UpdateSterilisedRangeAsync(model_Entities_FieldFamilies_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await FieldFamilyRepository.UpdateSterilisedRangeAsync(model_Entities_FieldFamilies_ItemsToRemove);

            // populate keys for Entities.SubTypes (Level 2)
            await PopulateEntities_SubTypesKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Entities.SubTypes (Level 2)
            SubTypeRepository.IdentifyItemsPerAction(
                model_Entities_SubTypes_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.SubTypes != null)
                    .SelectMany(entity => entity.SubTypes),
                out IEnumerable<BlueprintModels.SubType> model_Entities_SubTypes_ItemsToAdd,
                out IEnumerable<BlueprintModels.SubType> model_Entities_SubTypes_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.SubType> model_Entities_SubTypes_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.SubType> model_Entities_SubTypes_ItemsToRemove);

            // perform sterile additions and updates for Entities.SubTypes (Level 2) - extra keys will be added in a later pass where appropriate
            SubTypeRepository.AddSterilisedRange(model_Entities_SubTypes_ItemsToAdd);
            await SubTypeRepository.UpdateSterilisedRangeAsync(model_Entities_SubTypes_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await SubTypeRepository.UpdateSterilisedRangeAsync(model_Entities_SubTypes_ItemsToRemove);

            // populate keys for Entities.Indexes (Level 2)
            await PopulateEntities_IndexesKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Entities.Indexes (Level 2)
            IndexRepository.IdentifyItemsPerAction(
                model_Entities_Indexes_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes),
                out IEnumerable<BlueprintModels.Index> model_Entities_Indexes_ItemsToAdd,
                out IEnumerable<BlueprintModels.Index> model_Entities_Indexes_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.Index> model_Entities_Indexes_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.Index> model_Entities_Indexes_ItemsToRemove);

            // perform sterile additions and updates for Entities.Indexes (Level 2) - extra keys will be added in a later pass where appropriate
            IndexRepository.AddSterilisedRange(model_Entities_Indexes_ItemsToAdd);
            await IndexRepository.UpdateSterilisedRangeAsync(model_Entities_Indexes_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await IndexRepository.UpdateSterilisedRangeAsync(model_Entities_Indexes_ItemsToRemove);

            //-------
            // Save Level 2
            //-------

            // save the changes to Level 2 objects
            await DbUnitOfWork.SaveChangesAsync();

            //-------
            // Handle Level 2 POST SAVE
            //-------

            // the act of saving means all newly added Level 2 items will now have unique keys.
            // propagate newly allocated keys of Level 2 items to child objects
            PropagateEnumerationsKeys(newModelAggregates);
            PropagateEntities_FieldFamiliesKeys(newModelAggregates);
            PropagateEntities_SubTypesKeys(newModelAggregates);
            PropagateEntities_IndexesKeys(newModelAggregates);

            //-------
            // Handle Level 3 PRE SAVE
            //-------

            // populate keys for Enumerations.EnumeratedValues (Level 3)
            await PopulateEnumerations_EnumeratedValuesKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Enumerations.EnumeratedValues (Level 3)
            EnumerationMemberRepository.IdentifyItemsPerAction(
                model_Enumerations_EnumeratedValues_ItemsOld,
                newModelAggregates
                    .Where(model => model.Enumerations != null)
                    .SelectMany(model => model.Enumerations)
                    .Where(enumeration => enumeration.EnumeratedValues != null)
                    .SelectMany(enumeration => enumeration.EnumeratedValues),
                out IEnumerable<BlueprintModels.EnumerationMember> model_Enumerations_EnumeratedValues_ItemsToAdd,
                out IEnumerable<BlueprintModels.EnumerationMember> model_Enumerations_EnumeratedValues_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.EnumerationMember> model_Enumerations_EnumeratedValues_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.EnumerationMember> model_Enumerations_EnumeratedValues_ItemsToRemove);

            // perform sterile additions and updates for Enumerations.EnumeratedValues (Level 3) - extra keys will be added in a later pass where appropriate
            EnumerationMemberRepository.AddSterilisedRange(model_Enumerations_EnumeratedValues_ItemsToAdd);
            await EnumerationMemberRepository.UpdateSterilisedRangeAsync(model_Enumerations_EnumeratedValues_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await EnumerationMemberRepository.UpdateSterilisedRangeAsync(model_Enumerations_EnumeratedValues_ItemsToRemove);

            // populate keys for Domains (Level 3)
            await PopulateDomainsKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Domains (Level 3)
            DomainRepository.IdentifyItemsPerAction(
                model_Domains_ItemsOld,
                newModelAggregates
                    .Where(model => model.Domains != null)
                    .SelectMany(model => model.Domains),
                out IEnumerable<BlueprintModels.Domain> model_Domains_ItemsToAdd,
                out IEnumerable<BlueprintModels.Domain> model_Domains_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.Domain> model_Domains_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.Domain> model_Domains_ItemsToRemove);

            // perform sterile additions and updates for Domains (Level 3) - extra keys will be added in a later pass where appropriate
            DomainRepository.AddSterilisedRange(model_Domains_ItemsToAdd);
            await DomainRepository.UpdateSterilisedRangeAsync(model_Domains_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await DomainRepository.UpdateSterilisedRangeAsync(model_Domains_ItemsToRemove);

            // populate keys for Entities.SubTypes.SubTypeFieldFamilies (Level 3)
            await PopulateEntities_SubTypes_SubTypeFieldFamiliesKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Entities.SubTypes.SubTypeFieldFamilies (Level 3)
            SubTypeFieldFamilyRepository.IdentifyItemsPerAction(
                model_Entities_SubTypes_SubTypeFieldFamilies_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.SubTypes != null)
                    .SelectMany(entity => entity.SubTypes)
                    .Where(subType => subType.SubTypeFieldFamilies != null)
                    .SelectMany(subType => subType.SubTypeFieldFamilies),
                out IEnumerable<BlueprintModels.SubTypeFieldFamily> model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToAdd,
                out IEnumerable<BlueprintModels.SubTypeFieldFamily> model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.SubTypeFieldFamily> model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.SubTypeFieldFamily> model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToRemove);

            // perform sterile additions and updates for Entities.SubTypes.SubTypeFieldFamilies (Level 3) - extra keys will be added in a later pass where appropriate
            SubTypeFieldFamilyRepository.AddSterilisedRange(model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToAdd);
            await SubTypeFieldFamilyRepository.UpdateSterilisedRangeAsync(model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await SubTypeFieldFamilyRepository.UpdateSterilisedRangeAsync(model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToRemove);

            // populate keys for Relationships (Level 3)
            await PopulateRelationshipsKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Relationships (Level 3)
            RelationshipRepository.IdentifyItemsPerAction(
                model_Relationships_ItemsOld,
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships),
                out IEnumerable<BlueprintModels.Relationship> model_Relationships_ItemsToAdd,
                out IEnumerable<BlueprintModels.Relationship> model_Relationships_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.Relationship> model_Relationships_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.Relationship> model_Relationships_ItemsToRemove);

            // perform sterile additions and updates for Relationships (Level 3) - extra keys will be added in a later pass where appropriate
            RelationshipRepository.AddSterilisedRange(model_Relationships_ItemsToAdd);
            await RelationshipRepository.UpdateSterilisedRangeAsync(model_Relationships_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await RelationshipRepository.UpdateSterilisedRangeAsync(model_Relationships_ItemsToRemove);

            //-------
            // Save Level 3
            //-------

            // save the changes to Level 3 objects
            await DbUnitOfWork.SaveChangesAsync();

            //-------
            // Handle Level 3 POST SAVE
            //-------

            // the act of saving means all newly added Level 3 items will now have unique keys.
            // propagate newly allocated keys of Level 3 items to child objects
            PropagateDomainsKeys(newModelAggregates);
            PropagateRelationshipsKeys(newModelAggregates);

            //-------
            // Handle Level 4 PRE SAVE
            //-------

            // populate keys for Entities.Fields (Level 4)
            await PopulateEntities_FieldsKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Entities.Fields (Level 4)
            FieldRepository.IdentifyItemsPerAction(
                model_Entities_Fields_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Fields != null)
                    .SelectMany(entity => entity.Fields),
                out IEnumerable<BlueprintModels.Field> model_Entities_Fields_ItemsToAdd,
                out IEnumerable<BlueprintModels.Field> model_Entities_Fields_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.Field> model_Entities_Fields_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.Field> model_Entities_Fields_ItemsToRemove);

            // perform sterile additions and updates for Entities.Fields (Level 4) - extra keys will be added in a later pass where appropriate
            FieldRepository.AddSterilisedRange(model_Entities_Fields_ItemsToAdd);
            await FieldRepository.UpdateSterilisedRangeAsync(model_Entities_Fields_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await FieldRepository.UpdateSterilisedRangeAsync(model_Entities_Fields_ItemsToRemove);

            //-------
            // Save Level 4
            //-------

            // save the changes to Level 4 objects
            await DbUnitOfWork.SaveChangesAsync();

            //-------
            // Handle Level 4 POST SAVE
            //-------

            // the act of saving means all newly added Level 4 items will now have unique keys.
            // propagate newly allocated keys of Level 4 items to child objects
            PropagateEntities_FieldsKeys(newModelAggregates);

            //-------
            // Handle Level 5 PRE SAVE
            //-------

            // populate keys for Entities.Indexes.IndexFields (Level 5)
            await PopulateEntities_Indexes_IndexFieldsKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Entities.Indexes.IndexFields (Level 5)
            IndexFieldRepository.IdentifyItemsPerAction(
                model_Entities_Indexes_IndexFields_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.IndexFields != null)
                    .SelectMany(index => index.IndexFields),
                out IEnumerable<BlueprintModels.IndexField> model_Entities_Indexes_IndexFields_ItemsToAdd,
                out IEnumerable<BlueprintModels.IndexField> model_Entities_Indexes_IndexFields_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.IndexField> model_Entities_Indexes_IndexFields_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.IndexField> model_Entities_Indexes_IndexFields_ItemsToRemove);

            // perform sterile additions and updates for Entities.Indexes.IndexFields (Level 5) - extra keys will be added in a later pass where appropriate
            IndexFieldRepository.AddSterilisedRange(model_Entities_Indexes_IndexFields_ItemsToAdd);
            await IndexFieldRepository.UpdateSterilisedRangeAsync(model_Entities_Indexes_IndexFields_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await IndexFieldRepository.UpdateSterilisedRangeAsync(model_Entities_Indexes_IndexFields_ItemsToRemove);

            // populate keys for Entities.Indexes.LogicalIndexFields (Level 5)
            await PopulateEntities_Indexes_LogicalIndexFieldsKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Entities.Indexes.LogicalIndexFields (Level 5)
            LogicalIndexFieldRepository.IdentifyItemsPerAction(
                model_Entities_Indexes_LogicalIndexFields_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.LogicalIndexFields != null)
                    .SelectMany(index => index.LogicalIndexFields),
                out IEnumerable<BlueprintModels.LogicalIndexField> model_Entities_Indexes_LogicalIndexFields_ItemsToAdd,
                out IEnumerable<BlueprintModels.LogicalIndexField> model_Entities_Indexes_LogicalIndexFields_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.LogicalIndexField> model_Entities_Indexes_LogicalIndexFields_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.LogicalIndexField> model_Entities_Indexes_LogicalIndexFields_ItemsToRemove);

            // perform sterile additions and updates for Entities.Indexes.LogicalIndexFields (Level 5) - extra keys will be added in a later pass where appropriate
            LogicalIndexFieldRepository.AddSterilisedRange(model_Entities_Indexes_LogicalIndexFields_ItemsToAdd);
            await LogicalIndexFieldRepository.UpdateSterilisedRangeAsync(model_Entities_Indexes_LogicalIndexFields_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await LogicalIndexFieldRepository.UpdateSterilisedRangeAsync(model_Entities_Indexes_LogicalIndexFields_ItemsToRemove);

            // populate keys for Entities.Indexes.LogicalBusinessFields (Level 5)
            await PopulateEntities_Indexes_LogicalBusinessFieldsKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Entities.Indexes.LogicalBusinessFields (Level 5)
            LogicalBusinessIndexFieldRepository.IdentifyItemsPerAction(
                model_Entities_Indexes_LogicalBusinessFields_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.LogicalBusinessFields != null)
                    .SelectMany(index => index.LogicalBusinessFields),
                out IEnumerable<BlueprintModels.LogicalBusinessIndexField> model_Entities_Indexes_LogicalBusinessFields_ItemsToAdd,
                out IEnumerable<BlueprintModels.LogicalBusinessIndexField> model_Entities_Indexes_LogicalBusinessFields_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.LogicalBusinessIndexField> model_Entities_Indexes_LogicalBusinessFields_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.LogicalBusinessIndexField> model_Entities_Indexes_LogicalBusinessFields_ItemsToRemove);

            // perform sterile additions and updates for Entities.Indexes.LogicalBusinessFields (Level 5) - extra keys will be added in a later pass where appropriate
            LogicalBusinessIndexFieldRepository.AddSterilisedRange(model_Entities_Indexes_LogicalBusinessFields_ItemsToAdd);
            await LogicalBusinessIndexFieldRepository.UpdateSterilisedRangeAsync(model_Entities_Indexes_LogicalBusinessFields_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await LogicalBusinessIndexFieldRepository.UpdateSterilisedRangeAsync(model_Entities_Indexes_LogicalBusinessFields_ItemsToRemove);

            // populate keys for Entities.Indexes.BusinessFields (Level 5)
            await PopulateEntities_Indexes_BusinessFieldsKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Entities.Indexes.BusinessFields (Level 5)
            BusinessIndexFieldRepository.IdentifyItemsPerAction(
                model_Entities_Indexes_BusinessFields_ItemsOld,
                newModelAggregates
                    .Where(model => model.Entities != null)
                    .SelectMany(model => model.Entities)
                    .Where(entity => entity.Indexes != null)
                    .SelectMany(entity => entity.Indexes)
                    .Where(index => index.BusinessFields != null)
                    .SelectMany(index => index.BusinessFields),
                out IEnumerable<BlueprintModels.BusinessIndexField> model_Entities_Indexes_BusinessFields_ItemsToAdd,
                out IEnumerable<BlueprintModels.BusinessIndexField> model_Entities_Indexes_BusinessFields_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.BusinessIndexField> model_Entities_Indexes_BusinessFields_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.BusinessIndexField> model_Entities_Indexes_BusinessFields_ItemsToRemove);

            // perform sterile additions and updates for Entities.Indexes.BusinessFields (Level 5) - extra keys will be added in a later pass where appropriate
            BusinessIndexFieldRepository.AddSterilisedRange(model_Entities_Indexes_BusinessFields_ItemsToAdd);
            await BusinessIndexFieldRepository.UpdateSterilisedRangeAsync(model_Entities_Indexes_BusinessFields_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await BusinessIndexFieldRepository.UpdateSterilisedRangeAsync(model_Entities_Indexes_BusinessFields_ItemsToRemove);

            //-------
            // Save Level 5
            //-------

            // save the changes to Level 5 objects
            await DbUnitOfWork.SaveChangesAsync();

            //-------
            // Handle Level 5 POST SAVE
            //-------

            // the act of saving means all newly added Level 5 items will now have unique keys.
            // propagate newly allocated keys of Level 5 items to child objects
            PropagateEntities_Indexes_IndexFieldsKeys(newModelAggregates);
            PropagateEntities_Indexes_LogicalIndexFieldsKeys(newModelAggregates);
            PropagateEntities_Indexes_LogicalBusinessFieldsKeys(newModelAggregates);
            PropagateEntities_Indexes_BusinessFieldsKeys(newModelAggregates);

            //-------
            // Handle Level 6 PRE SAVE
            //-------

            // populate keys for Relationships.RelationshipFields (Level 6)
            await PopulateRelationships_RelationshipFieldsKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Relationships.RelationshipFields (Level 6)
            RelationshipFieldRepository.IdentifyItemsPerAction(
                model_Relationships_RelationshipFields_ItemsOld,
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.RelationshipFields != null)
                    .SelectMany(relationship => relationship.RelationshipFields),
                out IEnumerable<BlueprintModels.RelationshipField> model_Relationships_RelationshipFields_ItemsToAdd,
                out IEnumerable<BlueprintModels.RelationshipField> model_Relationships_RelationshipFields_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.RelationshipField> model_Relationships_RelationshipFields_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.RelationshipField> model_Relationships_RelationshipFields_ItemsToRemove);

            // perform sterile additions and updates for Relationships.RelationshipFields (Level 6) - extra keys will be added in a later pass where appropriate
            RelationshipFieldRepository.AddSterilisedRange(model_Relationships_RelationshipFields_ItemsToAdd);
            await RelationshipFieldRepository.UpdateSterilisedRangeAsync(model_Relationships_RelationshipFields_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await RelationshipFieldRepository.UpdateSterilisedRangeAsync(model_Relationships_RelationshipFields_ItemsToRemove);

            // populate keys for Relationships.LogicalRelationshipFields (Level 6)
            await PopulateRelationships_LogicalRelationshipFieldsKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Relationships.LogicalRelationshipFields (Level 6)
            LogicalRelationshipFieldRepository.IdentifyItemsPerAction(
                model_Relationships_LogicalRelationshipFields_ItemsOld,
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.LogicalRelationshipFields != null)
                    .SelectMany(relationship => relationship.LogicalRelationshipFields),
                out IEnumerable<BlueprintModels.LogicalRelationshipField> model_Relationships_LogicalRelationshipFields_ItemsToAdd,
                out IEnumerable<BlueprintModels.LogicalRelationshipField> model_Relationships_LogicalRelationshipFields_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.LogicalRelationshipField> model_Relationships_LogicalRelationshipFields_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.LogicalRelationshipField> model_Relationships_LogicalRelationshipFields_ItemsToRemove);

            // perform sterile additions and updates for Relationships.LogicalRelationshipFields (Level 6) - extra keys will be added in a later pass where appropriate
            LogicalRelationshipFieldRepository.AddSterilisedRange(model_Relationships_LogicalRelationshipFields_ItemsToAdd);
            await LogicalRelationshipFieldRepository.UpdateSterilisedRangeAsync(model_Relationships_LogicalRelationshipFields_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await LogicalRelationshipFieldRepository.UpdateSterilisedRangeAsync(model_Relationships_LogicalRelationshipFields_ItemsToRemove);

            // populate keys for Relationships.LogicalBusinessRelationshipFields (Level 6)
            await PopulateRelationships_LogicalBusinessRelationshipFieldsKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Relationships.LogicalBusinessRelationshipFields (Level 6)
            LogicalBusinessRelationshipFieldRepository.IdentifyItemsPerAction(
                model_Relationships_LogicalBusinessRelationshipFields_ItemsOld,
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.LogicalBusinessRelationshipFields != null)
                    .SelectMany(relationship => relationship.LogicalBusinessRelationshipFields),
                out IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> model_Relationships_LogicalBusinessRelationshipFields_ItemsToAdd,
                out IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> model_Relationships_LogicalBusinessRelationshipFields_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> model_Relationships_LogicalBusinessRelationshipFields_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> model_Relationships_LogicalBusinessRelationshipFields_ItemsToRemove);

            // perform sterile additions and updates for Relationships.LogicalBusinessRelationshipFields (Level 6) - extra keys will be added in a later pass where appropriate
            LogicalBusinessRelationshipFieldRepository.AddSterilisedRange(model_Relationships_LogicalBusinessRelationshipFields_ItemsToAdd);
            await LogicalBusinessRelationshipFieldRepository.UpdateSterilisedRangeAsync(model_Relationships_LogicalBusinessRelationshipFields_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await LogicalBusinessRelationshipFieldRepository.UpdateSterilisedRangeAsync(model_Relationships_LogicalBusinessRelationshipFields_ItemsToRemove);

            // populate keys for Relationships.BusinessRelationshipFields (Level 6)
            await PopulateRelationships_BusinessRelationshipFieldsKeysAsync(newModelAggregates);

            // identify items to add, update and remove for Relationships.BusinessRelationshipFields (Level 6)
            BusinessRelationshipFieldRepository.IdentifyItemsPerAction(
                model_Relationships_BusinessRelationshipFields_ItemsOld,
                newModelAggregates
                    .Where(model => model.Relationships != null)
                    .SelectMany(model => model.Relationships)
                    .Where(relationship => relationship.BusinessRelationshipFields != null)
                    .SelectMany(relationship => relationship.BusinessRelationshipFields),
                out IEnumerable<BlueprintModels.BusinessRelationshipField> model_Relationships_BusinessRelationshipFields_ItemsToAdd,
                out IEnumerable<BlueprintModels.BusinessRelationshipField> model_Relationships_BusinessRelationshipFields_ItemsToUpdate1,
                out IEnumerable<BlueprintModels.BusinessRelationshipField> model_Relationships_BusinessRelationshipFields_ItemsToUpdate2,
                out IEnumerable<BlueprintModels.BusinessRelationshipField> model_Relationships_BusinessRelationshipFields_ItemsToRemove);

            // perform sterile additions and updates for Relationships.BusinessRelationshipFields (Level 6) - extra keys will be added in a later pass where appropriate
            BusinessRelationshipFieldRepository.AddSterilisedRange(model_Relationships_BusinessRelationshipFields_ItemsToAdd);
            await BusinessRelationshipFieldRepository.UpdateSterilisedRangeAsync(model_Relationships_BusinessRelationshipFields_ItemsToUpdate1);
            // and sterilise the items we are due to remove, removing keys that would otherwise prevent deletion of the items they reference
            await BusinessRelationshipFieldRepository.UpdateSterilisedRangeAsync(model_Relationships_BusinessRelationshipFields_ItemsToRemove);

            //-------
            // Save Level 6
            //-------

            // save changes...
            await DbUnitOfWork.SaveChangesAsync();

            // ...and clear the cache so that entities are no longer tracked
            DbUnitOfWork.ClearCache();

            //-------
            // Perform removals and a second round of updates
            //-------

            // now perform removals and a second round of updates working from the bottom up
            // Level 6

            if (model_Relationships_RelationshipFields_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Relationships_RelationshipFields that require further updates (Level 6)
                await RelationshipFieldRepository.PopulateForeignKeyValuesFromParentsAsync(model_Relationships_RelationshipFields_ItemsToUpdate2);
                await RelationshipFieldRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Relationships_RelationshipFields_ItemsToUpdate2);
                // and perform the updates
                await RelationshipFieldRepository.UpdateRangeAsync(model_Relationships_RelationshipFields_ItemsToUpdate2);
            }
            RelationshipFieldRepository.RemoveRange(model_Relationships_RelationshipFields_ItemsToRemove);

            if (model_Relationships_LogicalRelationshipFields_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Relationships_LogicalRelationshipFields that require further updates (Level 6)
                await LogicalRelationshipFieldRepository.PopulateForeignKeyValuesFromParentsAsync(model_Relationships_LogicalRelationshipFields_ItemsToUpdate2);
                await LogicalRelationshipFieldRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Relationships_LogicalRelationshipFields_ItemsToUpdate2);
                // and perform the updates
                await LogicalRelationshipFieldRepository.UpdateRangeAsync(model_Relationships_LogicalRelationshipFields_ItemsToUpdate2);
            }
            LogicalRelationshipFieldRepository.RemoveRange(model_Relationships_LogicalRelationshipFields_ItemsToRemove);

            if (model_Relationships_LogicalBusinessRelationshipFields_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Relationships_LogicalBusinessRelationshipFields that require further updates (Level 6)
                await LogicalBusinessRelationshipFieldRepository.PopulateForeignKeyValuesFromParentsAsync(model_Relationships_LogicalBusinessRelationshipFields_ItemsToUpdate2);
                await LogicalBusinessRelationshipFieldRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Relationships_LogicalBusinessRelationshipFields_ItemsToUpdate2);
                // and perform the updates
                await LogicalBusinessRelationshipFieldRepository.UpdateRangeAsync(model_Relationships_LogicalBusinessRelationshipFields_ItemsToUpdate2);
            }
            LogicalBusinessRelationshipFieldRepository.RemoveRange(model_Relationships_LogicalBusinessRelationshipFields_ItemsToRemove);

            if (model_Relationships_BusinessRelationshipFields_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Relationships_BusinessRelationshipFields that require further updates (Level 6)
                await BusinessRelationshipFieldRepository.PopulateForeignKeyValuesFromParentsAsync(model_Relationships_BusinessRelationshipFields_ItemsToUpdate2);
                await BusinessRelationshipFieldRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Relationships_BusinessRelationshipFields_ItemsToUpdate2);
                // and perform the updates
                await BusinessRelationshipFieldRepository.UpdateRangeAsync(model_Relationships_BusinessRelationshipFields_ItemsToUpdate2);
            }
            BusinessRelationshipFieldRepository.RemoveRange(model_Relationships_BusinessRelationshipFields_ItemsToRemove);

            // save changes...
            await DbUnitOfWork.SaveChangesAsync();

            // ...and clear the cache so that entities are no longer tracked
            DbUnitOfWork.ClearCache();

            // Level 5

            if (model_Entities_Indexes_IndexFields_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_Indexes_IndexFields that require further updates (Level 5)
                await IndexFieldRepository.PopulateForeignKeyValuesFromParentsAsync(model_Entities_Indexes_IndexFields_ItemsToUpdate2);
                await IndexFieldRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Entities_Indexes_IndexFields_ItemsToUpdate2);
                // and perform the updates
                await IndexFieldRepository.UpdateRangeAsync(model_Entities_Indexes_IndexFields_ItemsToUpdate2);
            }
            IndexFieldRepository.RemoveRange(model_Entities_Indexes_IndexFields_ItemsToRemove);

            if (model_Entities_Indexes_LogicalIndexFields_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_Indexes_LogicalIndexFields that require further updates (Level 5)
                await LogicalIndexFieldRepository.PopulateForeignKeyValuesFromParentsAsync(model_Entities_Indexes_LogicalIndexFields_ItemsToUpdate2);
                await LogicalIndexFieldRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Entities_Indexes_LogicalIndexFields_ItemsToUpdate2);
                // and perform the updates
                await LogicalIndexFieldRepository.UpdateRangeAsync(model_Entities_Indexes_LogicalIndexFields_ItemsToUpdate2);
            }
            LogicalIndexFieldRepository.RemoveRange(model_Entities_Indexes_LogicalIndexFields_ItemsToRemove);

            if (model_Entities_Indexes_LogicalBusinessFields_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_Indexes_LogicalBusinessFields that require further updates (Level 5)
                await LogicalBusinessIndexFieldRepository.PopulateForeignKeyValuesFromParentsAsync(model_Entities_Indexes_LogicalBusinessFields_ItemsToUpdate2);
                await LogicalBusinessIndexFieldRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Entities_Indexes_LogicalBusinessFields_ItemsToUpdate2);
                // and perform the updates
                await LogicalBusinessIndexFieldRepository.UpdateRangeAsync(model_Entities_Indexes_LogicalBusinessFields_ItemsToUpdate2);
            }
            LogicalBusinessIndexFieldRepository.RemoveRange(model_Entities_Indexes_LogicalBusinessFields_ItemsToRemove);

            if (model_Entities_Indexes_BusinessFields_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_Indexes_BusinessFields that require further updates (Level 5)
                await BusinessIndexFieldRepository.PopulateForeignKeyValuesFromParentsAsync(model_Entities_Indexes_BusinessFields_ItemsToUpdate2);
                await BusinessIndexFieldRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Entities_Indexes_BusinessFields_ItemsToUpdate2);
                // and perform the updates
                await BusinessIndexFieldRepository.UpdateRangeAsync(model_Entities_Indexes_BusinessFields_ItemsToUpdate2);
            }
            BusinessIndexFieldRepository.RemoveRange(model_Entities_Indexes_BusinessFields_ItemsToRemove);

            // save changes...
            await DbUnitOfWork.SaveChangesAsync();

            // ...and clear the cache so that entities are no longer tracked
            DbUnitOfWork.ClearCache();

            // Level 4

            if (model_Entities_Fields_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_Fields that require further updates (Level 4)
                await FieldRepository.PopulateForeignKeyValuesFromParentsAsync(model_Entities_Fields_ItemsToUpdate2);
                await FieldRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Entities_Fields_ItemsToUpdate2);
                // and perform the updates
                await FieldRepository.UpdateRangeAsync(model_Entities_Fields_ItemsToUpdate2);
            }
            FieldRepository.RemoveRange(model_Entities_Fields_ItemsToRemove);

            // save changes...
            await DbUnitOfWork.SaveChangesAsync();

            // ...and clear the cache so that entities are no longer tracked
            DbUnitOfWork.ClearCache();

            // Level 3

            if (model_Enumerations_EnumeratedValues_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Enumerations_EnumeratedValues that require further updates (Level 3)
                await EnumerationMemberRepository.PopulateForeignKeyValuesFromParentsAsync(model_Enumerations_EnumeratedValues_ItemsToUpdate2);
                await EnumerationMemberRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Enumerations_EnumeratedValues_ItemsToUpdate2);
                // and perform the updates
                await EnumerationMemberRepository.UpdateRangeAsync(model_Enumerations_EnumeratedValues_ItemsToUpdate2);
            }
            EnumerationMemberRepository.RemoveRange(model_Enumerations_EnumeratedValues_ItemsToRemove);

            if (model_Domains_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Domains that require further updates (Level 3)
                await DomainRepository.PopulateForeignKeyValuesFromParentsAsync(model_Domains_ItemsToUpdate2);
                await DomainRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Domains_ItemsToUpdate2);
                // and perform the updates
                await DomainRepository.UpdateRangeAsync(model_Domains_ItemsToUpdate2);
            }
            DomainRepository.RemoveRange(model_Domains_ItemsToRemove);

            if (model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_SubTypes_SubTypeFieldFamilies that require further updates (Level 3)
                await SubTypeFieldFamilyRepository.PopulateForeignKeyValuesFromParentsAsync(model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToUpdate2);
                await SubTypeFieldFamilyRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToUpdate2);
                // and perform the updates
                await SubTypeFieldFamilyRepository.UpdateRangeAsync(model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToUpdate2);
            }
            SubTypeFieldFamilyRepository.RemoveRange(model_Entities_SubTypes_SubTypeFieldFamilies_ItemsToRemove);

            if (model_Relationships_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Relationships that require further updates (Level 3)
                await RelationshipRepository.PopulateForeignKeyValuesFromParentsAsync(model_Relationships_ItemsToUpdate2);
                await RelationshipRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Relationships_ItemsToUpdate2);
                // and perform the updates
                await RelationshipRepository.UpdateRangeAsync(model_Relationships_ItemsToUpdate2);
            }
            RelationshipRepository.RemoveRange(model_Relationships_ItemsToRemove);

            // save changes...
            await DbUnitOfWork.SaveChangesAsync();

            // ...and clear the cache so that entities are no longer tracked
            DbUnitOfWork.ClearCache();

            // Level 2

            if (model_Enumerations_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Enumerations that require further updates (Level 2)
                await EnumerationRepository.PopulateForeignKeyValuesFromParentsAsync(model_Enumerations_ItemsToUpdate2);
                await EnumerationRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Enumerations_ItemsToUpdate2);
                // and perform the updates
                await EnumerationRepository.UpdateRangeAsync(model_Enumerations_ItemsToUpdate2);
            }
            EnumerationRepository.RemoveRange(model_Enumerations_ItemsToRemove);

            if (model_Entities_Includes_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_Includes that require further updates (Level 2)
                await EntityIncludePathRepository.PopulateForeignKeyValuesFromParentsAsync(model_Entities_Includes_ItemsToUpdate2);
                await EntityIncludePathRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Entities_Includes_ItemsToUpdate2);
                // and perform the updates
                await EntityIncludePathRepository.UpdateRangeAsync(model_Entities_Includes_ItemsToUpdate2);
            }
            EntityIncludePathRepository.RemoveRange(model_Entities_Includes_ItemsToRemove);

            if (model_Entities_FieldFamilies_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_FieldFamilies that require further updates (Level 2)
                await FieldFamilyRepository.PopulateForeignKeyValuesFromParentsAsync(model_Entities_FieldFamilies_ItemsToUpdate2);
                await FieldFamilyRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Entities_FieldFamilies_ItemsToUpdate2);
                // and perform the updates
                await FieldFamilyRepository.UpdateRangeAsync(model_Entities_FieldFamilies_ItemsToUpdate2);
            }
            FieldFamilyRepository.RemoveRange(model_Entities_FieldFamilies_ItemsToRemove);

            if (model_Entities_SubTypes_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_SubTypes that require further updates (Level 2)
                await SubTypeRepository.PopulateForeignKeyValuesFromParentsAsync(model_Entities_SubTypes_ItemsToUpdate2);
                await SubTypeRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Entities_SubTypes_ItemsToUpdate2);
                // and perform the updates
                await SubTypeRepository.UpdateRangeAsync(model_Entities_SubTypes_ItemsToUpdate2);
            }
            SubTypeRepository.RemoveRange(model_Entities_SubTypes_ItemsToRemove);

            if (model_Entities_Indexes_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities_Indexes that require further updates (Level 2)
                await IndexRepository.PopulateForeignKeyValuesFromParentsAsync(model_Entities_Indexes_ItemsToUpdate2);
                await IndexRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Entities_Indexes_ItemsToUpdate2);
                // and perform the updates
                await IndexRepository.UpdateRangeAsync(model_Entities_Indexes_ItemsToUpdate2);
            }
            IndexRepository.RemoveRange(model_Entities_Indexes_ItemsToRemove);

            // save changes...
            await DbUnitOfWork.SaveChangesAsync();

            // ...and clear the cache so that entities are no longer tracked
            DbUnitOfWork.ClearCache();

            // Level 1

            if (model_DataTypes_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for DataTypes that require further updates (Level 1)
                await DataTypeRepository.PopulateForeignKeyValuesFromParentsAsync(model_DataTypes_ItemsToUpdate2);
                await DataTypeRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_DataTypes_ItemsToUpdate2);
                // and perform the updates
                await DataTypeRepository.UpdateRangeAsync(model_DataTypes_ItemsToUpdate2);
            }
            DataTypeRepository.RemoveRange(model_DataTypes_ItemsToRemove);

            if (model_Entities_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Entities that require further updates (Level 1)
                await EntityRepository.PopulateForeignKeyValuesFromParentsAsync(model_Entities_ItemsToUpdate2);
                await EntityRepository.PopulateMissingPrimaryKeysIfKnownAsync(model_Entities_ItemsToUpdate2);
                // and perform the updates
                await EntityRepository.UpdateRangeAsync(model_Entities_ItemsToUpdate2);
            }
            EntityRepository.RemoveRange(model_Entities_ItemsToRemove);

            // save changes...
            await DbUnitOfWork.SaveChangesAsync();

            // ...and clear the cache so that entities are no longer tracked
            DbUnitOfWork.ClearCache();

            // Level 0

            if (model_ItemsToUpdate2.Count() > 0)
            {
                // populate keys for Model (Aggregate Root)
                await PopulateForeignKeyValuesFromParentsAsync(model_ItemsToUpdate2);
                await PopulateMissingPrimaryKeysIfKnownAsync(model_ItemsToUpdate2);
                // and perform the updates
                await UpdateRangeAsync(model_ItemsToUpdate2);
            }
            RemoveRange(model_ItemsToRemove);

            //-------
            // Save removals and second round of updates
            //-------

            // save changes
            await DbUnitOfWork.SaveChangesAsync();
        }

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified model
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(BlueprintModels.Model model)
        {
            return new object[] { model.ModelId };
        }

        /// <summary>
        /// Converts a blueprint object to a database entity
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DbEntities.Model ToDbEntity(BlueprintModels.Model blueprintObj)
        {
            return (DbEntities.Model)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.Model),
                typeof(DbEntities.Model));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of database entities
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DbEntities.Model> ToDbEntities(IEnumerable<BlueprintModels.Model> blueprintObjects)
        {
            return (IEnumerable<DbEntities.Model>)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.Model>),
                typeof(IEnumerable<DbEntities.Model>));
        }

        /// <summary>
        /// Applies mappings and sorting to convert a database entity to a blueprint object
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected override BlueprintModels.Model ToBlueprintObject(DbEntities.Model model)
        {
            // map the supplied item to a blueprint object
            BlueprintModels.Model result = (BlueprintModels.Model)BlueprintUnitOfWork.FromEntityMapper.Map(
                model,
                typeof(DbEntities.Model),
                typeof(BlueprintModels.Model));

            // sort nested objects
            BlueprintUnitOfWork.Models.SortNestedObjects(new List<BlueprintModels.Model> { result });

            // return the blueprint object
            return result;
        }

        /// <summary>
        /// Applies mappings and sorting to convert a set of database entities to a set of blueprint objects
        /// </summary>
        /// <param name="dbEntities"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.Model> ToBlueprintObjects(IEnumerable<DbEntities.Model> dbEntities)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.Model> result = (IEnumerable<BlueprintModels.Model>)BlueprintUnitOfWork.FromEntityMapper.Map(
                dbEntities,
                typeof(IEnumerable<DbEntities.Model>),
                typeof(IEnumerable<BlueprintModels.Model>));

            // sort nested objects
            BlueprintUnitOfWork.Models.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of entity/blueprint pairs
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<KeyValuePair<DbEntities.Model, BlueprintModels.Model>> ToEntityBlueprintPairs(IEnumerable<BlueprintModels.Model> blueprintObjects)
        {
            // map the supplied items to entity/blueprint pairs
            return(IEnumerable<KeyValuePair<DbEntities.Model, BlueprintModels.Model>>)BlueprintUnitOfWork.ToEntityBlueprintPairMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.Model>),
                typeof(IEnumerable<KeyValuePair<DbEntities.Model, BlueprintModels.Model>>));
        }

        /// <summary>
        /// Converts a set of entity/blueprint pairs to a set of blueprint objects
        /// </summary>
        /// <param name="entityBlueprintPairs"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.Model> ToBlueprintObjects(IEnumerable<KeyValuePair<DbEntities.Model, BlueprintModels.Model>> entityBlueprintPairs)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.Model> result = (IEnumerable<BlueprintModels.Model>)BlueprintUnitOfWork.FromEntityBlueprintPairMapper.Map(
                entityBlueprintPairs,
                typeof(IEnumerable<KeyValuePair<DbEntities.Model, BlueprintModels.Model>>),
                typeof(IEnumerable<BlueprintModels.Model>));

            // sort nested objects
            BlueprintUnitOfWork.Models.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        #endregion

        #region Methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the aggregate that has the supplied business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override BlueprintModels.Model GetAggregateByBusinessKey(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];

            // get the aggregate
            DbEntities.Model model =
                DbUnitOfWork.ModelAggregates.GetByModelName(
                modelName);

            // transform the aggregate and return the result
            return ToBlueprintObject(model);
        }

        /// <summary>
        /// Gets the aggregate that has the supplied business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override async Task<BlueprintModels.Model> GetAggregateByBusinessKeyAsync(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];

            // get the aggregate
            DbEntities.Model model =
                await DbUnitOfWork.ModelAggregates.GetByModelNameAsync(
                modelName);

            // transform the aggregate and return the result
            return ToBlueprintObject(model);
        }

        /// <summary>
        /// Gets the unique entity that has the specified business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override BlueprintModels.Model GetByBusinessKey(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            return GetByModelName(
                modelName
            );
        }

        /// <summary>
        /// Gets the unique entity that has the specified business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override async Task<BlueprintModels.Model> GetByBusinessKeyAsync(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            return await GetByModelNameAsync(
                modelName
            );
        }

        /// <summary>
        /// Copies logical business key values to nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void CopyLogicalBusinessKeysToNestedObjects(
            IEnumerable<BlueprintModels.Model> items,
            bool recurse = true)
        {
            foreach (BlueprintModels.Model model in items)
            {
                foreach (BlueprintModels.DataType dataType in model.DataTypes)
                {
                    dataType.ModelName = model.ModelName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.DataTypes.CopyLogicalBusinessKeysToNestedObjects(model.DataTypes, true);
                }
                foreach (BlueprintModels.Enumeration enumeration in model.Enumerations)
                {
                    enumeration.ModelName = model.ModelName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.Enumerations.CopyLogicalBusinessKeysToNestedObjects(model.Enumerations, true);
                }
                foreach (BlueprintModels.Domain domain in model.Domains)
                {
                    domain.ModelName = model.ModelName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.Domains.CopyLogicalBusinessKeysToNestedObjects(model.Domains, true);
                }
                foreach (BlueprintModels.Entity entity in model.Entities)
                {
                    entity.ModelName = model.ModelName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.Entities.CopyLogicalBusinessKeysToNestedObjects(model.Entities, true);
                }
                foreach (BlueprintModels.Relationship relationship in model.Relationships)
                {
                    relationship.ModelName = model.ModelName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.Relationships.CopyLogicalBusinessKeysToNestedObjects(model.Relationships, true);
                }
            }
        }

        /// <summary>
        /// Gets a function that maps a model to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.Model, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + (e.ModelName != null ? e.ModelName.ToString() + "|" : "<null>|")
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.Model, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.ModelId == default || e.ModelId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from a blueprint object to each object within a collection
        /// </summary>
        /// <param name="fromBlueprintObj">the blueprint object from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            BlueprintModels.Model fromBlueprintObj,
            IEnumerable<BlueprintModels.Model> toObjects)
        {
            foreach (BlueprintModels.Model obj in toObjects)
            {
                // populate the primary key within the object
                obj.ModelId = fromBlueprintObj.ModelId;
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<BlueprintModels.Model> items)
        {
            // nothing to do
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateForeignKeyValuesFromParentsAsync(IEnumerable<BlueprintModels.Model> items)
        {
            // nothing to do
            await Task.CompletedTask;
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateMissingPrimaryKeysIfKnown(IEnumerable<BlueprintModels.Model> items)
        {
            foreach (BlueprintModels.Model item in items)
            {
                if (item.ModelId == default || item.ModelId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != "")
                    {
                        item.ModelId = DbUnitOfWork.Models.GetModelIdByModelName(
                            item.ModelName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateMissingPrimaryKeysIfKnownAsync(IEnumerable<BlueprintModels.Model> items)
        {
            foreach (BlueprintModels.Model item in items)
            {
                if (item.ModelId == default || item.ModelId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != "")
                    {
                        item.ModelId = await DbUnitOfWork.Models.GetModelIdByModelNameAsync(
                            item.ModelName);
                    }
                }
            }
        }

        /// <summary>
        /// Renumbers nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void RenumberNestedObjects(
            IEnumerable<BlueprintModels.Model> items,
            bool recurse = true)
        {
            foreach (BlueprintModels.Model model in items)
            {
                if (recurse)
                {
                    BlueprintUnitOfWork.DataTypes.RenumberNestedObjects(model.DataTypes, true);
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.Enumerations.RenumberNestedObjects(model.Enumerations, true);
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.Domains.RenumberNestedObjects(model.Domains, true);
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.Entities.RenumberNestedObjects(model.Entities, true);
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.Relationships.RenumberNestedObjects(model.Relationships, true);
                }
            }
        }

        /// <summary>
        /// Sorts nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void SortNestedObjects(
            IEnumerable<BlueprintModels.Model> items,
            bool recurse = true)
        {
            foreach (BlueprintModels.Model model in items
                .Where(item => item != null))
            {
                if (recurse)
                {
                    BlueprintUnitOfWork.DataTypes.SortNestedObjects(model.DataTypes, true);
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.Enumerations.SortNestedObjects(model.Enumerations, true);
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.Domains.SortNestedObjects(model.Domains, true);
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.Entities.SortNestedObjects(model.Entities, true);
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.Relationships.SortNestedObjects(model.Relationships, true);
                }
            }
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public BlueprintModels.Model GetByModelId(int modelId)
        {
            // get the rich entity
            DbEntities.Model model =
                DbUnitOfWork.Models.GetRichEntityByModelId(
                    modelId);

            // transform the rich entity and return the result
            return ToBlueprintObject(model);
        }

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Model> GetByModelIdAsync(int modelId)
        {
            // get the rich entity
            DbEntities.Model model =
                await DbUnitOfWork.Models.GetRichEntityByModelIdAsync(
                    modelId);

            // transform the rich entity and return the result
            return ToBlueprintObject(model);
        }

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public BlueprintModels.Model GetAggregateByModelId(int modelId)
        {
            // get the aggregate
            DbEntities.Model model =
                DbUnitOfWork.Models.GetAggregateByModelId(
                    modelId);

            // transform the aggregate and return the result
            return ToBlueprintObject(model);
        }

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Model> GetAggregateByModelIdAsync(int modelId)
        {
            // get the aggregate
            DbEntities.Model model =
                await DbUnitOfWork.Models.GetAggregateByModelIdAsync(
                    modelId);

            // transform the aggregate and return the result
            return ToBlueprintObject(model);
        }

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        public BlueprintModels.Model GetByModelName(string modelName)
        {
            // get the rich entity
            DbEntities.Model model =
                DbUnitOfWork.Models.GetRichEntityByModelName(
                    modelName);

            // transform the rich entity and return the result
            return ToBlueprintObject(model);
        }

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Model> GetByModelNameAsync(string modelName)
        {
            // get the rich entity
            DbEntities.Model model =
                await DbUnitOfWork.Models.GetRichEntityByModelNameAsync(
                    modelName);

            // transform the rich entity and return the result
            return ToBlueprintObject(model);
        }

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        public BlueprintModels.Model GetAggregateByModelName(string modelName)
        {
            // get the aggregate
            DbEntities.Model model =
                DbUnitOfWork.Models.GetAggregateByModelName(
                    modelName);

            // transform the aggregate and return the result
            return ToBlueprintObject(model);
        }

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Model> GetAggregateByModelNameAsync(string modelName)
        {
            // get the aggregate
            DbEntities.Model model =
                await DbUnitOfWork.Models.GetAggregateByModelNameAsync(
                    modelName);

            // transform the aggregate and return the result
            return ToBlueprintObject(model);
        }

        #endregion
    }
}
