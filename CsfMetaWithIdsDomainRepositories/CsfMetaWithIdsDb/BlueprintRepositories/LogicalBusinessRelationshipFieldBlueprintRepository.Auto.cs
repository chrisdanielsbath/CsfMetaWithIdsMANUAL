/****************************
 * LogicalBusinessRelationshipFieldBlueprintRepository.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Blueprint.Comparers;
using CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositories
{
    /// <summary>
    /// Repository class for the <see cref="BlueprintModels.LogicalBusinessRelationshipField" /> entity
    /// </summary>
    public partial class LogicalBusinessRelationshipFieldBlueprintRepository
        : CsfMetaWithIdsDbBlueprintRepository<BlueprintModels.LogicalBusinessRelationshipField, DbEntities.LogicalBusinessRelationshipField, ICsfMetaWithIdsDbUnitOfWork>,
        ILogicalBusinessRelationshipFieldBlueprintRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbUnitOfWork CsfMetaWithIdsDbUnitOfWork => DbUnitOfWork;

        #endregion

        #region Constructors
        public LogicalBusinessRelationshipFieldBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbRepository<DbEntities.LogicalBusinessRelationshipField> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified logicalBusinessRelationshipField
        /// </summary>
        /// <param name="logicalBusinessRelationshipField"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(BlueprintModels.LogicalBusinessRelationshipField logicalBusinessRelationshipField)
        {
            return new object[] { logicalBusinessRelationshipField.LogicalBusinessRelationshipFieldId };
        }

        /// <summary>
        /// Converts a blueprint object to a database entity
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DbEntities.LogicalBusinessRelationshipField ToDbEntity(BlueprintModels.LogicalBusinessRelationshipField blueprintObj)
        {
            return (DbEntities.LogicalBusinessRelationshipField)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.LogicalBusinessRelationshipField),
                typeof(DbEntities.LogicalBusinessRelationshipField));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of database entities
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DbEntities.LogicalBusinessRelationshipField> ToDbEntities(IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> blueprintObjects)
        {
            return (IEnumerable<DbEntities.LogicalBusinessRelationshipField>)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.LogicalBusinessRelationshipField>),
                typeof(IEnumerable<DbEntities.LogicalBusinessRelationshipField>));
        }

        /// <summary>
        /// Applies mappings and sorting to convert a database entity to a blueprint object
        /// </summary>
        /// <param name="logicalBusinessRelationshipField"></param>
        /// <returns></returns>
        protected override BlueprintModels.LogicalBusinessRelationshipField ToBlueprintObject(DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField)
        {
            // map the supplied item to a blueprint object
            BlueprintModels.LogicalBusinessRelationshipField result = (BlueprintModels.LogicalBusinessRelationshipField)BlueprintUnitOfWork.FromEntityMapper.Map(
                logicalBusinessRelationshipField,
                typeof(DbEntities.LogicalBusinessRelationshipField),
                typeof(BlueprintModels.LogicalBusinessRelationshipField));

            // sort nested objects
            BlueprintUnitOfWork.LogicalBusinessRelationshipFields.SortNestedObjects(new List<BlueprintModels.LogicalBusinessRelationshipField> { result });

            // return the blueprint object
            return result;
        }

        /// <summary>
        /// Applies mappings and sorting to convert a set of database entities to a set of blueprint objects
        /// </summary>
        /// <param name="dbEntities"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> ToBlueprintObjects(IEnumerable<DbEntities.LogicalBusinessRelationshipField> dbEntities)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> result = (IEnumerable<BlueprintModels.LogicalBusinessRelationshipField>)BlueprintUnitOfWork.FromEntityMapper.Map(
                dbEntities,
                typeof(IEnumerable<DbEntities.LogicalBusinessRelationshipField>),
                typeof(IEnumerable<BlueprintModels.LogicalBusinessRelationshipField>));

            // sort nested objects
            BlueprintUnitOfWork.LogicalBusinessRelationshipFields.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of entity/blueprint pairs
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<KeyValuePair<DbEntities.LogicalBusinessRelationshipField, BlueprintModels.LogicalBusinessRelationshipField>> ToEntityBlueprintPairs(IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> blueprintObjects)
        {
            // map the supplied items to entity/blueprint pairs
            return(IEnumerable<KeyValuePair<DbEntities.LogicalBusinessRelationshipField, BlueprintModels.LogicalBusinessRelationshipField>>)BlueprintUnitOfWork.ToEntityBlueprintPairMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.LogicalBusinessRelationshipField>),
                typeof(IEnumerable<KeyValuePair<DbEntities.LogicalBusinessRelationshipField, BlueprintModels.LogicalBusinessRelationshipField>>));
        }

        /// <summary>
        /// Converts a set of entity/blueprint pairs to a set of blueprint objects
        /// </summary>
        /// <param name="entityBlueprintPairs"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> ToBlueprintObjects(IEnumerable<KeyValuePair<DbEntities.LogicalBusinessRelationshipField, BlueprintModels.LogicalBusinessRelationshipField>> entityBlueprintPairs)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> result = (IEnumerable<BlueprintModels.LogicalBusinessRelationshipField>)BlueprintUnitOfWork.FromEntityBlueprintPairMapper.Map(
                entityBlueprintPairs,
                typeof(IEnumerable<KeyValuePair<DbEntities.LogicalBusinessRelationshipField, BlueprintModels.LogicalBusinessRelationshipField>>),
                typeof(IEnumerable<BlueprintModels.LogicalBusinessRelationshipField>));

            // sort nested objects
            BlueprintUnitOfWork.LogicalBusinessRelationshipFields.SortNestedObjects(result);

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
        public override BlueprintModels.LogicalBusinessRelationshipField GetByBusinessKey(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string relationshipName = (string)keyValues[1];
            string childEntityName = (string)keyValues[2];
            string childFieldName = (string)keyValues[3];
            return GetByModelNameRelationshipNameChildEntityNameChildFieldName(
                modelName,
                relationshipName,
                childEntityName,
                childFieldName
            );
        }

        /// <summary>
        /// Gets the unique entity that has the specified business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override async Task<BlueprintModels.LogicalBusinessRelationshipField> GetByBusinessKeyAsync(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string relationshipName = (string)keyValues[1];
            string childEntityName = (string)keyValues[2];
            string childFieldName = (string)keyValues[3];
            return await GetByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
                modelName,
                relationshipName,
                childEntityName,
                childFieldName
            );
        }

        /// <summary>
        /// Copies logical business key values to nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void CopyLogicalBusinessKeysToNestedObjects(
            IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> items,
            bool recurse = true)
        {
            // nothing to copy
        }

        /// <summary>
        /// Gets a function that maps a logicalBusinessRelationshipField to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.LogicalBusinessRelationshipField, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.RelationshipId.ToString() + "|"
                + e.ChildFieldId.ToString() + "|"
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.LogicalBusinessRelationshipField, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.LogicalBusinessRelationshipFieldId == default || e.LogicalBusinessRelationshipFieldId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from a blueprint object to each object within a collection
        /// </summary>
        /// <param name="fromBlueprintObj">the blueprint object from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            BlueprintModels.LogicalBusinessRelationshipField fromBlueprintObj,
            IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> toObjects)
        {
            foreach (BlueprintModels.LogicalBusinessRelationshipField obj in toObjects)
            {
                // populate the primary key within the object
                obj.LogicalBusinessRelationshipFieldId = fromBlueprintObj.LogicalBusinessRelationshipFieldId;
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> items)
        {
            foreach (BlueprintModels.LogicalBusinessRelationshipField item in items)
            {
                // populate non-recursive foreign key fields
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
                if (item.ChildFieldId == default || item.ChildFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ChildEntityName != default && item.ChildEntityName != ""
                        && item.ChildFieldName != default && item.ChildFieldName != "")
                    {
                        item.ChildFieldId = DbUnitOfWork.Fields.GetFieldIdByModelNameEntityNameFieldName(
                            item.ModelName,
                            item.ChildEntityName,
                            item.ChildFieldName);
                    }
                }
                if (item.ParentLogicalBusinessIndexFieldId == default || item.ParentLogicalBusinessIndexFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ParentEntityName != default && item.ParentEntityName != ""
                        && item.ParentIndexName != default && item.ParentIndexName != ""
                        && item.ParentFieldName != default && item.ParentFieldName != "")
                    {
                        item.ParentLogicalBusinessIndexFieldId = DbUnitOfWork.LogicalBusinessIndexFields.GetLogicalBusinessIndexFieldIdByModelNameEntityNameIndexNameFieldName(
                            item.ModelName,
                            item.ParentEntityName,
                            item.ParentIndexName,
                            item.ParentFieldName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateForeignKeyValuesFromParentsAsync(IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> items)
        {
            foreach (BlueprintModels.LogicalBusinessRelationshipField item in items)
            {
                // populate non-recursive foreign key fields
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
                if (item.ChildFieldId == default || item.ChildFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ChildEntityName != default && item.ChildEntityName != ""
                        && item.ChildFieldName != default && item.ChildFieldName != "")
                    {
                        item.ChildFieldId = await DbUnitOfWork.Fields.GetFieldIdByModelNameEntityNameFieldNameAsync(
                            item.ModelName,
                            item.ChildEntityName,
                            item.ChildFieldName);
                    }
                }
                if (item.ParentLogicalBusinessIndexFieldId == default || item.ParentLogicalBusinessIndexFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ParentEntityName != default && item.ParentEntityName != ""
                        && item.ParentIndexName != default && item.ParentIndexName != ""
                        && item.ParentFieldName != default && item.ParentFieldName != "")
                    {
                        item.ParentLogicalBusinessIndexFieldId = await DbUnitOfWork.LogicalBusinessIndexFields.GetLogicalBusinessIndexFieldIdByModelNameEntityNameIndexNameFieldNameAsync(
                            item.ModelName,
                            item.ParentEntityName,
                            item.ParentIndexName,
                            item.ParentFieldName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateMissingPrimaryKeysIfKnown(IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> items)
        {
            foreach (BlueprintModels.LogicalBusinessRelationshipField item in items)
            {
                if (item.LogicalBusinessRelationshipFieldId == default || item.LogicalBusinessRelationshipFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.RelationshipName != default && item.RelationshipName != ""
                        && item.ChildEntityName != default && item.ChildEntityName != ""
                        && item.ChildFieldName != default && item.ChildFieldName != "")
                    {
                        item.LogicalBusinessRelationshipFieldId = DbUnitOfWork.LogicalBusinessRelationshipFields.GetLogicalBusinessRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldName(
                            item.ModelName,
                            item.RelationshipName,
                            item.ChildEntityName,
                            item.ChildFieldName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateMissingPrimaryKeysIfKnownAsync(IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> items)
        {
            foreach (BlueprintModels.LogicalBusinessRelationshipField item in items)
            {
                if (item.LogicalBusinessRelationshipFieldId == default || item.LogicalBusinessRelationshipFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.RelationshipName != default && item.RelationshipName != ""
                        && item.ChildEntityName != default && item.ChildEntityName != ""
                        && item.ChildFieldName != default && item.ChildFieldName != "")
                    {
                        item.LogicalBusinessRelationshipFieldId = await DbUnitOfWork.LogicalBusinessRelationshipFields.GetLogicalBusinessRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
                            item.ModelName,
                            item.RelationshipName,
                            item.ChildEntityName,
                            item.ChildFieldName);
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
            IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> items,
            bool recurse = true)
        {
            // nothing to renumber
        }

        /// <summary>
        /// Sorts nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void SortNestedObjects(
            IEnumerable<BlueprintModels.LogicalBusinessRelationshipField> items,
            bool recurse = true)
        {
            // nothing to sort
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified LogicalBusinessRelationshipFieldId
        /// </summary>
        /// <param name="logicalBusinessRelationshipFieldId"></param>
        /// <returns></returns>
        public BlueprintModels.LogicalBusinessRelationshipField GetByLogicalBusinessRelationshipFieldId(int logicalBusinessRelationshipFieldId)
        {
            // get the rich entity
            DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField =
                DbUnitOfWork.LogicalBusinessRelationshipFields.GetRichEntityByLogicalBusinessRelationshipFieldId(
                    logicalBusinessRelationshipFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalBusinessRelationshipField);
        }

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified LogicalBusinessRelationshipFieldId
        /// </summary>
        /// <param name="logicalBusinessRelationshipFieldId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.LogicalBusinessRelationshipField> GetByLogicalBusinessRelationshipFieldIdAsync(int logicalBusinessRelationshipFieldId)
        {
            // get the rich entity
            DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField =
                await DbUnitOfWork.LogicalBusinessRelationshipFields.GetRichEntityByLogicalBusinessRelationshipFieldIdAsync(
                    logicalBusinessRelationshipFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalBusinessRelationshipField);
        }

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public BlueprintModels.LogicalBusinessRelationshipField GetByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            // get the rich entity
            DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField =
                DbUnitOfWork.LogicalBusinessRelationshipFields.GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldName(
                    modelName,
                    relationshipName,
                    childEntityName,
                    childFieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalBusinessRelationshipField);
        }

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.LogicalBusinessRelationshipField> GetByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            // get the rich entity
            DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField =
                await DbUnitOfWork.LogicalBusinessRelationshipFields.GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
                    modelName,
                    relationshipName,
                    childEntityName,
                    childFieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalBusinessRelationshipField);
        }

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public BlueprintModels.LogicalBusinessRelationshipField GetByRelationshipIdChildFieldId(
            int relationshipId,
            int childFieldId)
        {
            // get the rich entity
            DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField =
                DbUnitOfWork.LogicalBusinessRelationshipFields.GetRichEntityByRelationshipIdChildFieldId(
                    relationshipId,
                    childFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalBusinessRelationshipField);
        }

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.LogicalBusinessRelationshipField> GetByRelationshipIdChildFieldIdAsync(
            int relationshipId,
            int childFieldId)
        {
            // get the rich entity
            DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField =
                await DbUnitOfWork.LogicalBusinessRelationshipFields.GetRichEntityByRelationshipIdChildFieldIdAsync(
                    relationshipId,
                    childFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalBusinessRelationshipField);
        }

        #endregion
    }
}
