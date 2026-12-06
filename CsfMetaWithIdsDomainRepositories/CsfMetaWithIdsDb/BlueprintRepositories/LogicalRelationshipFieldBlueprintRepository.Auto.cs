/****************************
 * LogicalRelationshipFieldBlueprintRepository.Auto.cs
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
    /// Repository class for the <see cref="BlueprintModels.LogicalRelationshipField" /> entity
    /// </summary>
    public partial class LogicalRelationshipFieldBlueprintRepository
        : CsfMetaWithIdsDbBlueprintRepository<BlueprintModels.LogicalRelationshipField, DbEntities.LogicalRelationshipField, ICsfMetaWithIdsDbUnitOfWork>,
        ILogicalRelationshipFieldBlueprintRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbUnitOfWork CsfMetaWithIdsDbUnitOfWork => DbUnitOfWork;

        #endregion

        #region Constructors
        public LogicalRelationshipFieldBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbRepository<DbEntities.LogicalRelationshipField> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified logicalRelationshipField
        /// </summary>
        /// <param name="logicalRelationshipField"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(BlueprintModels.LogicalRelationshipField logicalRelationshipField)
        {
            return new object[] { logicalRelationshipField.LogicalRelationshipFieldId };
        }

        /// <summary>
        /// Converts a blueprint object to a database entity
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DbEntities.LogicalRelationshipField ToDbEntity(BlueprintModels.LogicalRelationshipField blueprintObj)
        {
            return (DbEntities.LogicalRelationshipField)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.LogicalRelationshipField),
                typeof(DbEntities.LogicalRelationshipField));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of database entities
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DbEntities.LogicalRelationshipField> ToDbEntities(IEnumerable<BlueprintModels.LogicalRelationshipField> blueprintObjects)
        {
            return (IEnumerable<DbEntities.LogicalRelationshipField>)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.LogicalRelationshipField>),
                typeof(IEnumerable<DbEntities.LogicalRelationshipField>));
        }

        /// <summary>
        /// Applies mappings and sorting to convert a database entity to a blueprint object
        /// </summary>
        /// <param name="logicalRelationshipField"></param>
        /// <returns></returns>
        protected override BlueprintModels.LogicalRelationshipField ToBlueprintObject(DbEntities.LogicalRelationshipField logicalRelationshipField)
        {
            // map the supplied item to a blueprint object
            BlueprintModels.LogicalRelationshipField result = (BlueprintModels.LogicalRelationshipField)BlueprintUnitOfWork.FromEntityMapper.Map(
                logicalRelationshipField,
                typeof(DbEntities.LogicalRelationshipField),
                typeof(BlueprintModels.LogicalRelationshipField));

            // sort nested objects
            BlueprintUnitOfWork.LogicalRelationshipFields.SortNestedObjects(new List<BlueprintModels.LogicalRelationshipField> { result });

            // return the blueprint object
            return result;
        }

        /// <summary>
        /// Applies mappings and sorting to convert a set of database entities to a set of blueprint objects
        /// </summary>
        /// <param name="dbEntities"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.LogicalRelationshipField> ToBlueprintObjects(IEnumerable<DbEntities.LogicalRelationshipField> dbEntities)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.LogicalRelationshipField> result = (IEnumerable<BlueprintModels.LogicalRelationshipField>)BlueprintUnitOfWork.FromEntityMapper.Map(
                dbEntities,
                typeof(IEnumerable<DbEntities.LogicalRelationshipField>),
                typeof(IEnumerable<BlueprintModels.LogicalRelationshipField>));

            // sort nested objects
            BlueprintUnitOfWork.LogicalRelationshipFields.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of entity/blueprint pairs
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<KeyValuePair<DbEntities.LogicalRelationshipField, BlueprintModels.LogicalRelationshipField>> ToEntityBlueprintPairs(IEnumerable<BlueprintModels.LogicalRelationshipField> blueprintObjects)
        {
            // map the supplied items to entity/blueprint pairs
            return(IEnumerable<KeyValuePair<DbEntities.LogicalRelationshipField, BlueprintModels.LogicalRelationshipField>>)BlueprintUnitOfWork.ToEntityBlueprintPairMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.LogicalRelationshipField>),
                typeof(IEnumerable<KeyValuePair<DbEntities.LogicalRelationshipField, BlueprintModels.LogicalRelationshipField>>));
        }

        /// <summary>
        /// Converts a set of entity/blueprint pairs to a set of blueprint objects
        /// </summary>
        /// <param name="entityBlueprintPairs"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.LogicalRelationshipField> ToBlueprintObjects(IEnumerable<KeyValuePair<DbEntities.LogicalRelationshipField, BlueprintModels.LogicalRelationshipField>> entityBlueprintPairs)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.LogicalRelationshipField> result = (IEnumerable<BlueprintModels.LogicalRelationshipField>)BlueprintUnitOfWork.FromEntityBlueprintPairMapper.Map(
                entityBlueprintPairs,
                typeof(IEnumerable<KeyValuePair<DbEntities.LogicalRelationshipField, BlueprintModels.LogicalRelationshipField>>),
                typeof(IEnumerable<BlueprintModels.LogicalRelationshipField>));

            // sort nested objects
            BlueprintUnitOfWork.LogicalRelationshipFields.SortNestedObjects(result);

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
        public override BlueprintModels.LogicalRelationshipField GetByBusinessKey(params object[] keyValues)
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
        public override async Task<BlueprintModels.LogicalRelationshipField> GetByBusinessKeyAsync(params object[] keyValues)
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
            IEnumerable<BlueprintModels.LogicalRelationshipField> items,
            bool recurse = true)
        {
            // nothing to copy
        }

        /// <summary>
        /// Gets a function that maps a logicalRelationshipField to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.LogicalRelationshipField, string> GetLogicalKeyFunction()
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
        public override Func<BlueprintModels.LogicalRelationshipField, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.LogicalRelationshipFieldId == default || e.LogicalRelationshipFieldId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from a blueprint object to each object within a collection
        /// </summary>
        /// <param name="fromBlueprintObj">the blueprint object from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            BlueprintModels.LogicalRelationshipField fromBlueprintObj,
            IEnumerable<BlueprintModels.LogicalRelationshipField> toObjects)
        {
            foreach (BlueprintModels.LogicalRelationshipField obj in toObjects)
            {
                // populate the primary key within the object
                obj.LogicalRelationshipFieldId = fromBlueprintObj.LogicalRelationshipFieldId;
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<BlueprintModels.LogicalRelationshipField> items)
        {
            foreach (BlueprintModels.LogicalRelationshipField item in items)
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
                if (item.ParentLogicalIndexFieldId == default || item.ParentLogicalIndexFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ParentEntityName != default && item.ParentEntityName != ""
                        && item.ParentIndexName != default && item.ParentIndexName != ""
                        && item.ParentFieldName != default && item.ParentFieldName != "")
                    {
                        item.ParentLogicalIndexFieldId = DbUnitOfWork.LogicalIndexFields.GetLogicalIndexFieldIdByModelNameEntityNameIndexNameFieldName(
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
        public override async Task PopulateForeignKeyValuesFromParentsAsync(IEnumerable<BlueprintModels.LogicalRelationshipField> items)
        {
            foreach (BlueprintModels.LogicalRelationshipField item in items)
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
                if (item.ParentLogicalIndexFieldId == default || item.ParentLogicalIndexFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ParentEntityName != default && item.ParentEntityName != ""
                        && item.ParentIndexName != default && item.ParentIndexName != ""
                        && item.ParentFieldName != default && item.ParentFieldName != "")
                    {
                        item.ParentLogicalIndexFieldId = await DbUnitOfWork.LogicalIndexFields.GetLogicalIndexFieldIdByModelNameEntityNameIndexNameFieldNameAsync(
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
        public override void PopulateMissingPrimaryKeysIfKnown(IEnumerable<BlueprintModels.LogicalRelationshipField> items)
        {
            foreach (BlueprintModels.LogicalRelationshipField item in items)
            {
                if (item.LogicalRelationshipFieldId == default || item.LogicalRelationshipFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.RelationshipName != default && item.RelationshipName != ""
                        && item.ChildEntityName != default && item.ChildEntityName != ""
                        && item.ChildFieldName != default && item.ChildFieldName != "")
                    {
                        item.LogicalRelationshipFieldId = DbUnitOfWork.LogicalRelationshipFields.GetLogicalRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldName(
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
        public override async Task PopulateMissingPrimaryKeysIfKnownAsync(IEnumerable<BlueprintModels.LogicalRelationshipField> items)
        {
            foreach (BlueprintModels.LogicalRelationshipField item in items)
            {
                if (item.LogicalRelationshipFieldId == default || item.LogicalRelationshipFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.RelationshipName != default && item.RelationshipName != ""
                        && item.ChildEntityName != default && item.ChildEntityName != ""
                        && item.ChildFieldName != default && item.ChildFieldName != "")
                    {
                        item.LogicalRelationshipFieldId = await DbUnitOfWork.LogicalRelationshipFields.GetLogicalRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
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
            IEnumerable<BlueprintModels.LogicalRelationshipField> items,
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
            IEnumerable<BlueprintModels.LogicalRelationshipField> items,
            bool recurse = true)
        {
            // nothing to sort
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified LogicalRelationshipFieldId
        /// </summary>
        /// <param name="logicalRelationshipFieldId"></param>
        /// <returns></returns>
        public BlueprintModels.LogicalRelationshipField GetByLogicalRelationshipFieldId(int logicalRelationshipFieldId)
        {
            // get the rich entity
            DbEntities.LogicalRelationshipField logicalRelationshipField =
                DbUnitOfWork.LogicalRelationshipFields.GetRichEntityByLogicalRelationshipFieldId(
                    logicalRelationshipFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalRelationshipField);
        }

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified LogicalRelationshipFieldId
        /// </summary>
        /// <param name="logicalRelationshipFieldId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.LogicalRelationshipField> GetByLogicalRelationshipFieldIdAsync(int logicalRelationshipFieldId)
        {
            // get the rich entity
            DbEntities.LogicalRelationshipField logicalRelationshipField =
                await DbUnitOfWork.LogicalRelationshipFields.GetRichEntityByLogicalRelationshipFieldIdAsync(
                    logicalRelationshipFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalRelationshipField);
        }

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public BlueprintModels.LogicalRelationshipField GetByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            // get the rich entity
            DbEntities.LogicalRelationshipField logicalRelationshipField =
                DbUnitOfWork.LogicalRelationshipFields.GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldName(
                    modelName,
                    relationshipName,
                    childEntityName,
                    childFieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalRelationshipField);
        }

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.LogicalRelationshipField> GetByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            // get the rich entity
            DbEntities.LogicalRelationshipField logicalRelationshipField =
                await DbUnitOfWork.LogicalRelationshipFields.GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
                    modelName,
                    relationshipName,
                    childEntityName,
                    childFieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalRelationshipField);
        }

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public BlueprintModels.LogicalRelationshipField GetByRelationshipIdChildFieldId(
            int relationshipId,
            int childFieldId)
        {
            // get the rich entity
            DbEntities.LogicalRelationshipField logicalRelationshipField =
                DbUnitOfWork.LogicalRelationshipFields.GetRichEntityByRelationshipIdChildFieldId(
                    relationshipId,
                    childFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalRelationshipField);
        }

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.LogicalRelationshipField> GetByRelationshipIdChildFieldIdAsync(
            int relationshipId,
            int childFieldId)
        {
            // get the rich entity
            DbEntities.LogicalRelationshipField logicalRelationshipField =
                await DbUnitOfWork.LogicalRelationshipFields.GetRichEntityByRelationshipIdChildFieldIdAsync(
                    relationshipId,
                    childFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalRelationshipField);
        }

        #endregion
    }
}
