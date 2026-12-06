/****************************
 * RelationshipBlueprintRepository.Auto.cs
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
    /// Repository class for the <see cref="BlueprintModels.Relationship" /> entity
    /// </summary>
    public partial class RelationshipBlueprintRepository
        : CsfMetaWithIdsDbBlueprintRepository<BlueprintModels.Relationship, DbEntities.Relationship, ICsfMetaWithIdsDbUnitOfWork>,
        IRelationshipBlueprintRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbUnitOfWork CsfMetaWithIdsDbUnitOfWork => DbUnitOfWork;

        #endregion

        #region Constructors
        public RelationshipBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbRepository<DbEntities.Relationship> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified relationship
        /// </summary>
        /// <param name="relationship"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(BlueprintModels.Relationship relationship)
        {
            return new object[] { relationship.RelationshipId };
        }

        /// <summary>
        /// Converts a blueprint object to a database entity
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DbEntities.Relationship ToDbEntity(BlueprintModels.Relationship blueprintObj)
        {
            return (DbEntities.Relationship)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.Relationship),
                typeof(DbEntities.Relationship));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of database entities
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DbEntities.Relationship> ToDbEntities(IEnumerable<BlueprintModels.Relationship> blueprintObjects)
        {
            return (IEnumerable<DbEntities.Relationship>)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.Relationship>),
                typeof(IEnumerable<DbEntities.Relationship>));
        }

        /// <summary>
        /// Applies mappings and sorting to convert a database entity to a blueprint object
        /// </summary>
        /// <param name="relationship"></param>
        /// <returns></returns>
        protected override BlueprintModels.Relationship ToBlueprintObject(DbEntities.Relationship relationship)
        {
            // map the supplied item to a blueprint object
            BlueprintModels.Relationship result = (BlueprintModels.Relationship)BlueprintUnitOfWork.FromEntityMapper.Map(
                relationship,
                typeof(DbEntities.Relationship),
                typeof(BlueprintModels.Relationship));

            // sort nested objects
            BlueprintUnitOfWork.Relationships.SortNestedObjects(new List<BlueprintModels.Relationship> { result });

            // return the blueprint object
            return result;
        }

        /// <summary>
        /// Applies mappings and sorting to convert a set of database entities to a set of blueprint objects
        /// </summary>
        /// <param name="dbEntities"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.Relationship> ToBlueprintObjects(IEnumerable<DbEntities.Relationship> dbEntities)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.Relationship> result = (IEnumerable<BlueprintModels.Relationship>)BlueprintUnitOfWork.FromEntityMapper.Map(
                dbEntities,
                typeof(IEnumerable<DbEntities.Relationship>),
                typeof(IEnumerable<BlueprintModels.Relationship>));

            // sort nested objects
            BlueprintUnitOfWork.Relationships.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of entity/blueprint pairs
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<KeyValuePair<DbEntities.Relationship, BlueprintModels.Relationship>> ToEntityBlueprintPairs(IEnumerable<BlueprintModels.Relationship> blueprintObjects)
        {
            // map the supplied items to entity/blueprint pairs
            return(IEnumerable<KeyValuePair<DbEntities.Relationship, BlueprintModels.Relationship>>)BlueprintUnitOfWork.ToEntityBlueprintPairMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.Relationship>),
                typeof(IEnumerable<KeyValuePair<DbEntities.Relationship, BlueprintModels.Relationship>>));
        }

        /// <summary>
        /// Converts a set of entity/blueprint pairs to a set of blueprint objects
        /// </summary>
        /// <param name="entityBlueprintPairs"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.Relationship> ToBlueprintObjects(IEnumerable<KeyValuePair<DbEntities.Relationship, BlueprintModels.Relationship>> entityBlueprintPairs)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.Relationship> result = (IEnumerable<BlueprintModels.Relationship>)BlueprintUnitOfWork.FromEntityBlueprintPairMapper.Map(
                entityBlueprintPairs,
                typeof(IEnumerable<KeyValuePair<DbEntities.Relationship, BlueprintModels.Relationship>>),
                typeof(IEnumerable<BlueprintModels.Relationship>));

            // sort nested objects
            BlueprintUnitOfWork.Relationships.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        #endregion

        #region Methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the unique entity that has the specified business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override BlueprintModels.Relationship GetByBusinessKey(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string relationshipName = (string)keyValues[1];
            return GetByModelNameRelationshipName(
                modelName,
                relationshipName
            );
        }

        /// <summary>
        /// Gets the unique entity that has the specified business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override async Task<BlueprintModels.Relationship> GetByBusinessKeyAsync(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string relationshipName = (string)keyValues[1];
            return await GetByModelNameRelationshipNameAsync(
                modelName,
                relationshipName
            );
        }

        /// <summary>
        /// Copies logical business key values to nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void CopyLogicalBusinessKeysToNestedObjects(
            IEnumerable<BlueprintModels.Relationship> items,
            bool recurse = true)
        {
            foreach (BlueprintModels.Relationship relationship in items)
            {
                foreach (BlueprintModels.RelationshipField relationshipField in relationship.RelationshipFields)
                {
                    relationshipField.ModelName = relationship.ModelName;
                    relationshipField.ChildEntityName = relationship.ChildEntityName;
                    relationshipField.ParentEntityName = relationship.ParentEntityName;
                    relationshipField.ParentIndexName = relationship.ParentIndexName;
                    relationshipField.RelationshipName = relationship.RelationshipName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.RelationshipFields.CopyLogicalBusinessKeysToNestedObjects(relationship.RelationshipFields, true);
                }
                foreach (BlueprintModels.LogicalRelationshipField logicalRelationshipField in relationship.LogicalRelationshipFields)
                {
                    logicalRelationshipField.ModelName = relationship.ModelName;
                    logicalRelationshipField.ChildEntityName = relationship.ChildEntityName;
                    logicalRelationshipField.ParentEntityName = relationship.ParentEntityName;
                    logicalRelationshipField.ParentIndexName = relationship.ParentIndexName;
                    logicalRelationshipField.RelationshipName = relationship.RelationshipName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.LogicalRelationshipFields.CopyLogicalBusinessKeysToNestedObjects(relationship.LogicalRelationshipFields, true);
                }
                foreach (BlueprintModels.LogicalBusinessRelationshipField logicalBusinessRelationshipField in relationship.LogicalBusinessRelationshipFields)
                {
                    logicalBusinessRelationshipField.ModelName = relationship.ModelName;
                    logicalBusinessRelationshipField.ChildEntityName = relationship.ChildEntityName;
                    logicalBusinessRelationshipField.ParentEntityName = relationship.ParentEntityName;
                    logicalBusinessRelationshipField.ParentIndexName = relationship.ParentIndexName;
                    logicalBusinessRelationshipField.RelationshipName = relationship.RelationshipName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.LogicalBusinessRelationshipFields.CopyLogicalBusinessKeysToNestedObjects(relationship.LogicalBusinessRelationshipFields, true);
                }
                foreach (BlueprintModels.BusinessRelationshipField businessRelationshipField in relationship.BusinessRelationshipFields)
                {
                    businessRelationshipField.ModelName = relationship.ModelName;
                    businessRelationshipField.ChildEntityName = relationship.ChildEntityName;
                    businessRelationshipField.ParentEntityName = relationship.ParentEntityName;
                    businessRelationshipField.ParentIndexName = relationship.ParentIndexName;
                    businessRelationshipField.RelationshipName = relationship.RelationshipName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.BusinessRelationshipFields.CopyLogicalBusinessKeysToNestedObjects(relationship.BusinessRelationshipFields, true);
                }
            }
        }

        /// <summary>
        /// Gets a function that maps a relationship to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.Relationship, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.ModelId.ToString() + "|"
                + (e.RelationshipName != null ? e.RelationshipName.ToString() + "|" : "<null>|")
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.Relationship, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.RelationshipId == default || e.RelationshipId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from a blueprint object to each object within a collection
        /// </summary>
        /// <param name="fromBlueprintObj">the blueprint object from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            BlueprintModels.Relationship fromBlueprintObj,
            IEnumerable<BlueprintModels.Relationship> toObjects)
        {
            foreach (BlueprintModels.Relationship obj in toObjects)
            {
                // populate the primary key within the object
                obj.RelationshipId = fromBlueprintObj.RelationshipId;
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<BlueprintModels.Relationship> items)
        {
            foreach (BlueprintModels.Relationship item in items)
            {
                // populate non-recursive foreign key fields
                if (item.ModelId == default || item.ModelId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != "")
                    {
                        item.ModelId = DbUnitOfWork.Models.GetModelIdByModelName(
                            item.ModelName);
                    }
                }
                if (item.ChildEntityId == default || item.ChildEntityId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ChildEntityName != default && item.ChildEntityName != "")
                    {
                        item.ChildEntityId = DbUnitOfWork.Entities.GetEntityIdByModelNameEntityName(
                            item.ModelName,
                            item.ChildEntityName);
                    }
                }
                if (item.ParentEntityId == default || item.ParentEntityId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ParentEntityName != default && item.ParentEntityName != "")
                    {
                        item.ParentEntityId = DbUnitOfWork.Entities.GetEntityIdByModelNameEntityName(
                            item.ModelName,
                            item.ParentEntityName);
                    }
                }
                if (item.ParentIndexId == default || item.ParentIndexId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ParentEntityName != default && item.ParentEntityName != ""
                        && item.ParentIndexName != default && item.ParentIndexName != "")
                    {
                        item.ParentIndexId = DbUnitOfWork.Indexes.GetIndexIdByModelNameEntityNameIndexName(
                            item.ModelName,
                            item.ParentEntityName,
                            item.ParentIndexName);
                    }
                }
                if (item.ChildFieldFamilyId == default || item.ChildFieldFamilyId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ParentEntityName != default && item.ParentEntityName != ""
                        && item.ChildFieldFamilyName != default && item.ChildFieldFamilyName != "")
                    {
                        item.ChildFieldFamilyId = DbUnitOfWork.FieldFamilies.GetFieldFamilyIdByModelNameEntityNameFieldFamilyName(
                            item.ModelName,
                            item.ParentEntityName,
                            item.ChildFieldFamilyName);
                    }
                }
                if (item.ParentFieldFamilyId == default || item.ParentFieldFamilyId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ChildEntityName != default && item.ChildEntityName != ""
                        && item.ParentFieldFamilyName != default && item.ParentFieldFamilyName != "")
                    {
                        item.ParentFieldFamilyId = DbUnitOfWork.FieldFamilies.GetFieldFamilyIdByModelNameEntityNameFieldFamilyName(
                            item.ModelName,
                            item.ChildEntityName,
                            item.ParentFieldFamilyName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateForeignKeyValuesFromParentsAsync(IEnumerable<BlueprintModels.Relationship> items)
        {
            foreach (BlueprintModels.Relationship item in items)
            {
                // populate non-recursive foreign key fields
                if (item.ModelId == default || item.ModelId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != "")
                    {
                        item.ModelId = await DbUnitOfWork.Models.GetModelIdByModelNameAsync(
                            item.ModelName);
                    }
                }
                if (item.ChildEntityId == default || item.ChildEntityId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ChildEntityName != default && item.ChildEntityName != "")
                    {
                        item.ChildEntityId = await DbUnitOfWork.Entities.GetEntityIdByModelNameEntityNameAsync(
                            item.ModelName,
                            item.ChildEntityName);
                    }
                }
                if (item.ParentEntityId == default || item.ParentEntityId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ParentEntityName != default && item.ParentEntityName != "")
                    {
                        item.ParentEntityId = await DbUnitOfWork.Entities.GetEntityIdByModelNameEntityNameAsync(
                            item.ModelName,
                            item.ParentEntityName);
                    }
                }
                if (item.ParentIndexId == default || item.ParentIndexId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ParentEntityName != default && item.ParentEntityName != ""
                        && item.ParentIndexName != default && item.ParentIndexName != "")
                    {
                        item.ParentIndexId = await DbUnitOfWork.Indexes.GetIndexIdByModelNameEntityNameIndexNameAsync(
                            item.ModelName,
                            item.ParentEntityName,
                            item.ParentIndexName);
                    }
                }
                if (item.ChildFieldFamilyId == default || item.ChildFieldFamilyId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ParentEntityName != default && item.ParentEntityName != ""
                        && item.ChildFieldFamilyName != default && item.ChildFieldFamilyName != "")
                    {
                        item.ChildFieldFamilyId = await DbUnitOfWork.FieldFamilies.GetFieldFamilyIdByModelNameEntityNameFieldFamilyNameAsync(
                            item.ModelName,
                            item.ParentEntityName,
                            item.ChildFieldFamilyName);
                    }
                }
                if (item.ParentFieldFamilyId == default || item.ParentFieldFamilyId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ChildEntityName != default && item.ChildEntityName != ""
                        && item.ParentFieldFamilyName != default && item.ParentFieldFamilyName != "")
                    {
                        item.ParentFieldFamilyId = await DbUnitOfWork.FieldFamilies.GetFieldFamilyIdByModelNameEntityNameFieldFamilyNameAsync(
                            item.ModelName,
                            item.ChildEntityName,
                            item.ParentFieldFamilyName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateMissingPrimaryKeysIfKnown(IEnumerable<BlueprintModels.Relationship> items)
        {
            foreach (BlueprintModels.Relationship item in items)
            {
                if (item.RelationshipId == default || item.RelationshipId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.RelationshipName != default && item.RelationshipName != "")
                    {
                        item.RelationshipId = DbUnitOfWork.Relationships.GetRelationshipIdByModelNameRelationshipName(
                            item.ModelName,
                            item.RelationshipName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateMissingPrimaryKeysIfKnownAsync(IEnumerable<BlueprintModels.Relationship> items)
        {
            foreach (BlueprintModels.Relationship item in items)
            {
                if (item.RelationshipId == default || item.RelationshipId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.RelationshipName != default && item.RelationshipName != "")
                    {
                        item.RelationshipId = await DbUnitOfWork.Relationships.GetRelationshipIdByModelNameRelationshipNameAsync(
                            item.ModelName,
                            item.RelationshipName);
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
            IEnumerable<BlueprintModels.Relationship> items,
            bool recurse = true)
        {
            foreach (BlueprintModels.Relationship relationship in items)
            {
                if (recurse)
                {
                    BlueprintUnitOfWork.RelationshipFields.RenumberNestedObjects(relationship.RelationshipFields, true);
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.LogicalRelationshipFields.RenumberNestedObjects(relationship.LogicalRelationshipFields, true);
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.LogicalBusinessRelationshipFields.RenumberNestedObjects(relationship.LogicalBusinessRelationshipFields, true);
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.BusinessRelationshipFields.RenumberNestedObjects(relationship.BusinessRelationshipFields, true);
                }
            }
        }

        /// <summary>
        /// Sorts nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void SortNestedObjects(
            IEnumerable<BlueprintModels.Relationship> items,
            bool recurse = true)
        {
            foreach (BlueprintModels.Relationship relationship in items
                .Where(item => item != null))
            {
                if (recurse)
                {
                    BlueprintUnitOfWork.RelationshipFields.SortNestedObjects(relationship.RelationshipFields, true);
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.LogicalRelationshipFields.SortNestedObjects(relationship.LogicalRelationshipFields, true);
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.LogicalBusinessRelationshipFields.SortNestedObjects(relationship.LogicalBusinessRelationshipFields, true);
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.BusinessRelationshipFields.SortNestedObjects(relationship.BusinessRelationshipFields, true);
                }
            }
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified RelationshipId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <returns></returns>
        public BlueprintModels.Relationship GetByRelationshipId(int relationshipId)
        {
            // get the rich entity
            DbEntities.Relationship relationship =
                DbUnitOfWork.Relationships.GetRichEntityByRelationshipId(
                    relationshipId);

            // transform the rich entity and return the result
            return ToBlueprintObject(relationship);
        }

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified RelationshipId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Relationship> GetByRelationshipIdAsync(int relationshipId)
        {
            // get the rich entity
            DbEntities.Relationship relationship =
                await DbUnitOfWork.Relationships.GetRichEntityByRelationshipIdAsync(
                    relationshipId);

            // transform the rich entity and return the result
            return ToBlueprintObject(relationship);
        }

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified ModelName, RelationshipName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        public BlueprintModels.Relationship GetByModelNameRelationshipName(
            string modelName,
            string relationshipName)
        {
            // get the rich entity
            DbEntities.Relationship relationship =
                DbUnitOfWork.Relationships.GetRichEntityByModelNameRelationshipName(
                    modelName,
                    relationshipName);

            // transform the rich entity and return the result
            return ToBlueprintObject(relationship);
        }

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified ModelName, RelationshipName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Relationship> GetByModelNameRelationshipNameAsync(
            string modelName,
            string relationshipName)
        {
            // get the rich entity
            DbEntities.Relationship relationship =
                await DbUnitOfWork.Relationships.GetRichEntityByModelNameRelationshipNameAsync(
                    modelName,
                    relationshipName);

            // transform the rich entity and return the result
            return ToBlueprintObject(relationship);
        }

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified ModelId, RelationshipName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        public BlueprintModels.Relationship GetByModelIdRelationshipName(
            int modelId,
            string relationshipName)
        {
            // get the rich entity
            DbEntities.Relationship relationship =
                DbUnitOfWork.Relationships.GetRichEntityByModelIdRelationshipName(
                    modelId,
                    relationshipName);

            // transform the rich entity and return the result
            return ToBlueprintObject(relationship);
        }

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified ModelId, RelationshipName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Relationship> GetByModelIdRelationshipNameAsync(
            int modelId,
            string relationshipName)
        {
            // get the rich entity
            DbEntities.Relationship relationship =
                await DbUnitOfWork.Relationships.GetRichEntityByModelIdRelationshipNameAsync(
                    modelId,
                    relationshipName);

            // transform the rich entity and return the result
            return ToBlueprintObject(relationship);
        }

        #endregion
    }
}
