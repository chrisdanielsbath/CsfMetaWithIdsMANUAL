/****************************
 * LogicalBusinessIndexFieldBlueprintRepository.Auto.cs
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
    /// Repository class for the <see cref="BlueprintModels.LogicalBusinessIndexField" /> entity
    /// </summary>
    public partial class LogicalBusinessIndexFieldBlueprintRepository
        : CsfMetaWithIdsDbBlueprintRepository<BlueprintModels.LogicalBusinessIndexField, DbEntities.LogicalBusinessIndexField, ICsfMetaWithIdsDbUnitOfWork>,
        ILogicalBusinessIndexFieldBlueprintRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbUnitOfWork CsfMetaWithIdsDbUnitOfWork => DbUnitOfWork;

        #endregion

        #region Constructors
        public LogicalBusinessIndexFieldBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbRepository<DbEntities.LogicalBusinessIndexField> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified logicalBusinessIndexField
        /// </summary>
        /// <param name="logicalBusinessIndexField"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(BlueprintModels.LogicalBusinessIndexField logicalBusinessIndexField)
        {
            return new object[] { logicalBusinessIndexField.LogicalBusinessIndexFieldId };
        }

        /// <summary>
        /// Converts a blueprint object to a database entity
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DbEntities.LogicalBusinessIndexField ToDbEntity(BlueprintModels.LogicalBusinessIndexField blueprintObj)
        {
            return (DbEntities.LogicalBusinessIndexField)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.LogicalBusinessIndexField),
                typeof(DbEntities.LogicalBusinessIndexField));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of database entities
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DbEntities.LogicalBusinessIndexField> ToDbEntities(IEnumerable<BlueprintModels.LogicalBusinessIndexField> blueprintObjects)
        {
            return (IEnumerable<DbEntities.LogicalBusinessIndexField>)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.LogicalBusinessIndexField>),
                typeof(IEnumerable<DbEntities.LogicalBusinessIndexField>));
        }

        /// <summary>
        /// Applies mappings and sorting to convert a database entity to a blueprint object
        /// </summary>
        /// <param name="logicalBusinessIndexField"></param>
        /// <returns></returns>
        protected override BlueprintModels.LogicalBusinessIndexField ToBlueprintObject(DbEntities.LogicalBusinessIndexField logicalBusinessIndexField)
        {
            // map the supplied item to a blueprint object
            BlueprintModels.LogicalBusinessIndexField result = (BlueprintModels.LogicalBusinessIndexField)BlueprintUnitOfWork.FromEntityMapper.Map(
                logicalBusinessIndexField,
                typeof(DbEntities.LogicalBusinessIndexField),
                typeof(BlueprintModels.LogicalBusinessIndexField));

            // sort nested objects
            BlueprintUnitOfWork.LogicalBusinessIndexFields.SortNestedObjects(new List<BlueprintModels.LogicalBusinessIndexField> { result });

            // return the blueprint object
            return result;
        }

        /// <summary>
        /// Applies mappings and sorting to convert a set of database entities to a set of blueprint objects
        /// </summary>
        /// <param name="dbEntities"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.LogicalBusinessIndexField> ToBlueprintObjects(IEnumerable<DbEntities.LogicalBusinessIndexField> dbEntities)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.LogicalBusinessIndexField> result = (IEnumerable<BlueprintModels.LogicalBusinessIndexField>)BlueprintUnitOfWork.FromEntityMapper.Map(
                dbEntities,
                typeof(IEnumerable<DbEntities.LogicalBusinessIndexField>),
                typeof(IEnumerable<BlueprintModels.LogicalBusinessIndexField>));

            // sort nested objects
            BlueprintUnitOfWork.LogicalBusinessIndexFields.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of entity/blueprint pairs
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<KeyValuePair<DbEntities.LogicalBusinessIndexField, BlueprintModels.LogicalBusinessIndexField>> ToEntityBlueprintPairs(IEnumerable<BlueprintModels.LogicalBusinessIndexField> blueprintObjects)
        {
            // map the supplied items to entity/blueprint pairs
            return(IEnumerable<KeyValuePair<DbEntities.LogicalBusinessIndexField, BlueprintModels.LogicalBusinessIndexField>>)BlueprintUnitOfWork.ToEntityBlueprintPairMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.LogicalBusinessIndexField>),
                typeof(IEnumerable<KeyValuePair<DbEntities.LogicalBusinessIndexField, BlueprintModels.LogicalBusinessIndexField>>));
        }

        /// <summary>
        /// Converts a set of entity/blueprint pairs to a set of blueprint objects
        /// </summary>
        /// <param name="entityBlueprintPairs"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.LogicalBusinessIndexField> ToBlueprintObjects(IEnumerable<KeyValuePair<DbEntities.LogicalBusinessIndexField, BlueprintModels.LogicalBusinessIndexField>> entityBlueprintPairs)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.LogicalBusinessIndexField> result = (IEnumerable<BlueprintModels.LogicalBusinessIndexField>)BlueprintUnitOfWork.FromEntityBlueprintPairMapper.Map(
                entityBlueprintPairs,
                typeof(IEnumerable<KeyValuePair<DbEntities.LogicalBusinessIndexField, BlueprintModels.LogicalBusinessIndexField>>),
                typeof(IEnumerable<BlueprintModels.LogicalBusinessIndexField>));

            // sort nested objects
            BlueprintUnitOfWork.LogicalBusinessIndexFields.SortNestedObjects(result);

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
        public override BlueprintModels.LogicalBusinessIndexField GetByBusinessKey(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string entityName = (string)keyValues[1];
            string indexName = (string)keyValues[2];
            string fieldName = (string)keyValues[3];
            return GetByModelNameEntityNameIndexNameFieldName(
                modelName,
                entityName,
                indexName,
                fieldName
            );
        }

        /// <summary>
        /// Gets the unique entity that has the specified business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override async Task<BlueprintModels.LogicalBusinessIndexField> GetByBusinessKeyAsync(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string entityName = (string)keyValues[1];
            string indexName = (string)keyValues[2];
            string fieldName = (string)keyValues[3];
            return await GetByModelNameEntityNameIndexNameFieldNameAsync(
                modelName,
                entityName,
                indexName,
                fieldName
            );
        }

        /// <summary>
        /// Copies logical business key values to nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void CopyLogicalBusinessKeysToNestedObjects(
            IEnumerable<BlueprintModels.LogicalBusinessIndexField> items,
            bool recurse = true)
        {
            // nothing to copy
        }

        /// <summary>
        /// Gets a function that maps a logicalBusinessIndexField to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.LogicalBusinessIndexField, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.IndexId.ToString() + "|"
                + e.FieldId.ToString() + "|"
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.LogicalBusinessIndexField, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.LogicalBusinessIndexFieldId == default || e.LogicalBusinessIndexFieldId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from a blueprint object to each object within a collection
        /// </summary>
        /// <param name="fromBlueprintObj">the blueprint object from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            BlueprintModels.LogicalBusinessIndexField fromBlueprintObj,
            IEnumerable<BlueprintModels.LogicalBusinessIndexField> toObjects)
        {
            foreach (BlueprintModels.LogicalBusinessIndexField obj in toObjects)
            {
                // populate the primary key within the object
                obj.LogicalBusinessIndexFieldId = fromBlueprintObj.LogicalBusinessIndexFieldId;
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<BlueprintModels.LogicalBusinessIndexField> items)
        {
            foreach (BlueprintModels.LogicalBusinessIndexField item in items)
            {
                // populate non-recursive foreign key fields
                if (item.IndexId == default || item.IndexId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.IndexName != default && item.IndexName != "")
                    {
                        item.IndexId = DbUnitOfWork.Indexes.GetIndexIdByModelNameEntityNameIndexName(
                            item.ModelName,
                            item.EntityName,
                            item.IndexName);
                    }
                }
                if (item.FieldId == default || item.FieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.FieldName != default && item.FieldName != "")
                    {
                        item.FieldId = DbUnitOfWork.Fields.GetFieldIdByModelNameEntityNameFieldName(
                            item.ModelName,
                            item.EntityName,
                            item.FieldName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateForeignKeyValuesFromParentsAsync(IEnumerable<BlueprintModels.LogicalBusinessIndexField> items)
        {
            foreach (BlueprintModels.LogicalBusinessIndexField item in items)
            {
                // populate non-recursive foreign key fields
                if (item.IndexId == default || item.IndexId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.IndexName != default && item.IndexName != "")
                    {
                        item.IndexId = await DbUnitOfWork.Indexes.GetIndexIdByModelNameEntityNameIndexNameAsync(
                            item.ModelName,
                            item.EntityName,
                            item.IndexName);
                    }
                }
                if (item.FieldId == default || item.FieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.FieldName != default && item.FieldName != "")
                    {
                        item.FieldId = await DbUnitOfWork.Fields.GetFieldIdByModelNameEntityNameFieldNameAsync(
                            item.ModelName,
                            item.EntityName,
                            item.FieldName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateMissingPrimaryKeysIfKnown(IEnumerable<BlueprintModels.LogicalBusinessIndexField> items)
        {
            foreach (BlueprintModels.LogicalBusinessIndexField item in items)
            {
                if (item.LogicalBusinessIndexFieldId == default || item.LogicalBusinessIndexFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.IndexName != default && item.IndexName != ""
                        && item.FieldName != default && item.FieldName != "")
                    {
                        item.LogicalBusinessIndexFieldId = DbUnitOfWork.LogicalBusinessIndexFields.GetLogicalBusinessIndexFieldIdByModelNameEntityNameIndexNameFieldName(
                            item.ModelName,
                            item.EntityName,
                            item.IndexName,
                            item.FieldName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateMissingPrimaryKeysIfKnownAsync(IEnumerable<BlueprintModels.LogicalBusinessIndexField> items)
        {
            foreach (BlueprintModels.LogicalBusinessIndexField item in items)
            {
                if (item.LogicalBusinessIndexFieldId == default || item.LogicalBusinessIndexFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.IndexName != default && item.IndexName != ""
                        && item.FieldName != default && item.FieldName != "")
                    {
                        item.LogicalBusinessIndexFieldId = await DbUnitOfWork.LogicalBusinessIndexFields.GetLogicalBusinessIndexFieldIdByModelNameEntityNameIndexNameFieldNameAsync(
                            item.ModelName,
                            item.EntityName,
                            item.IndexName,
                            item.FieldName);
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
            IEnumerable<BlueprintModels.LogicalBusinessIndexField> items,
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
            IEnumerable<BlueprintModels.LogicalBusinessIndexField> items,
            bool recurse = true)
        {
            // nothing to sort
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified LogicalBusinessIndexFieldId
        /// </summary>
        /// <param name="logicalBusinessIndexFieldId"></param>
        /// <returns></returns>
        public BlueprintModels.LogicalBusinessIndexField GetByLogicalBusinessIndexFieldId(int logicalBusinessIndexFieldId)
        {
            // get the rich entity
            DbEntities.LogicalBusinessIndexField logicalBusinessIndexField =
                DbUnitOfWork.LogicalBusinessIndexFields.GetRichEntityByLogicalBusinessIndexFieldId(
                    logicalBusinessIndexFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalBusinessIndexField);
        }

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified LogicalBusinessIndexFieldId
        /// </summary>
        /// <param name="logicalBusinessIndexFieldId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.LogicalBusinessIndexField> GetByLogicalBusinessIndexFieldIdAsync(int logicalBusinessIndexFieldId)
        {
            // get the rich entity
            DbEntities.LogicalBusinessIndexField logicalBusinessIndexField =
                await DbUnitOfWork.LogicalBusinessIndexFields.GetRichEntityByLogicalBusinessIndexFieldIdAsync(
                    logicalBusinessIndexFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalBusinessIndexField);
        }

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public BlueprintModels.LogicalBusinessIndexField GetByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            // get the rich entity
            DbEntities.LogicalBusinessIndexField logicalBusinessIndexField =
                DbUnitOfWork.LogicalBusinessIndexFields.GetRichEntityByModelNameEntityNameIndexNameFieldName(
                    modelName,
                    entityName,
                    indexName,
                    fieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalBusinessIndexField);
        }

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.LogicalBusinessIndexField> GetByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            // get the rich entity
            DbEntities.LogicalBusinessIndexField logicalBusinessIndexField =
                await DbUnitOfWork.LogicalBusinessIndexFields.GetRichEntityByModelNameEntityNameIndexNameFieldNameAsync(
                    modelName,
                    entityName,
                    indexName,
                    fieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalBusinessIndexField);
        }

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public BlueprintModels.LogicalBusinessIndexField GetByIndexIdFieldId(
            int indexId,
            int fieldId)
        {
            // get the rich entity
            DbEntities.LogicalBusinessIndexField logicalBusinessIndexField =
                DbUnitOfWork.LogicalBusinessIndexFields.GetRichEntityByIndexIdFieldId(
                    indexId,
                    fieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalBusinessIndexField);
        }

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.LogicalBusinessIndexField> GetByIndexIdFieldIdAsync(
            int indexId,
            int fieldId)
        {
            // get the rich entity
            DbEntities.LogicalBusinessIndexField logicalBusinessIndexField =
                await DbUnitOfWork.LogicalBusinessIndexFields.GetRichEntityByIndexIdFieldIdAsync(
                    indexId,
                    fieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalBusinessIndexField);
        }

        #endregion
    }
}
