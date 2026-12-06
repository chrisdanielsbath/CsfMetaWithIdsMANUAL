/****************************
 * LogicalIndexFieldBlueprintRepository.Auto.cs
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
    /// Repository class for the <see cref="BlueprintModels.LogicalIndexField" /> entity
    /// </summary>
    public partial class LogicalIndexFieldBlueprintRepository
        : CsfMetaWithIdsDbBlueprintRepository<BlueprintModels.LogicalIndexField, DbEntities.LogicalIndexField, ICsfMetaWithIdsDbUnitOfWork>,
        ILogicalIndexFieldBlueprintRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbUnitOfWork CsfMetaWithIdsDbUnitOfWork => DbUnitOfWork;

        #endregion

        #region Constructors
        public LogicalIndexFieldBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbRepository<DbEntities.LogicalIndexField> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified logicalIndexField
        /// </summary>
        /// <param name="logicalIndexField"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(BlueprintModels.LogicalIndexField logicalIndexField)
        {
            return new object[] { logicalIndexField.LogicalIndexFieldId };
        }

        /// <summary>
        /// Converts a blueprint object to a database entity
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DbEntities.LogicalIndexField ToDbEntity(BlueprintModels.LogicalIndexField blueprintObj)
        {
            return (DbEntities.LogicalIndexField)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.LogicalIndexField),
                typeof(DbEntities.LogicalIndexField));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of database entities
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DbEntities.LogicalIndexField> ToDbEntities(IEnumerable<BlueprintModels.LogicalIndexField> blueprintObjects)
        {
            return (IEnumerable<DbEntities.LogicalIndexField>)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.LogicalIndexField>),
                typeof(IEnumerable<DbEntities.LogicalIndexField>));
        }

        /// <summary>
        /// Applies mappings and sorting to convert a database entity to a blueprint object
        /// </summary>
        /// <param name="logicalIndexField"></param>
        /// <returns></returns>
        protected override BlueprintModels.LogicalIndexField ToBlueprintObject(DbEntities.LogicalIndexField logicalIndexField)
        {
            // map the supplied item to a blueprint object
            BlueprintModels.LogicalIndexField result = (BlueprintModels.LogicalIndexField)BlueprintUnitOfWork.FromEntityMapper.Map(
                logicalIndexField,
                typeof(DbEntities.LogicalIndexField),
                typeof(BlueprintModels.LogicalIndexField));

            // sort nested objects
            BlueprintUnitOfWork.LogicalIndexFields.SortNestedObjects(new List<BlueprintModels.LogicalIndexField> { result });

            // return the blueprint object
            return result;
        }

        /// <summary>
        /// Applies mappings and sorting to convert a set of database entities to a set of blueprint objects
        /// </summary>
        /// <param name="dbEntities"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.LogicalIndexField> ToBlueprintObjects(IEnumerable<DbEntities.LogicalIndexField> dbEntities)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.LogicalIndexField> result = (IEnumerable<BlueprintModels.LogicalIndexField>)BlueprintUnitOfWork.FromEntityMapper.Map(
                dbEntities,
                typeof(IEnumerable<DbEntities.LogicalIndexField>),
                typeof(IEnumerable<BlueprintModels.LogicalIndexField>));

            // sort nested objects
            BlueprintUnitOfWork.LogicalIndexFields.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of entity/blueprint pairs
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<KeyValuePair<DbEntities.LogicalIndexField, BlueprintModels.LogicalIndexField>> ToEntityBlueprintPairs(IEnumerable<BlueprintModels.LogicalIndexField> blueprintObjects)
        {
            // map the supplied items to entity/blueprint pairs
            return(IEnumerable<KeyValuePair<DbEntities.LogicalIndexField, BlueprintModels.LogicalIndexField>>)BlueprintUnitOfWork.ToEntityBlueprintPairMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.LogicalIndexField>),
                typeof(IEnumerable<KeyValuePair<DbEntities.LogicalIndexField, BlueprintModels.LogicalIndexField>>));
        }

        /// <summary>
        /// Converts a set of entity/blueprint pairs to a set of blueprint objects
        /// </summary>
        /// <param name="entityBlueprintPairs"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.LogicalIndexField> ToBlueprintObjects(IEnumerable<KeyValuePair<DbEntities.LogicalIndexField, BlueprintModels.LogicalIndexField>> entityBlueprintPairs)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.LogicalIndexField> result = (IEnumerable<BlueprintModels.LogicalIndexField>)BlueprintUnitOfWork.FromEntityBlueprintPairMapper.Map(
                entityBlueprintPairs,
                typeof(IEnumerable<KeyValuePair<DbEntities.LogicalIndexField, BlueprintModels.LogicalIndexField>>),
                typeof(IEnumerable<BlueprintModels.LogicalIndexField>));

            // sort nested objects
            BlueprintUnitOfWork.LogicalIndexFields.SortNestedObjects(result);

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
        public override BlueprintModels.LogicalIndexField GetByBusinessKey(params object[] keyValues)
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
        public override async Task<BlueprintModels.LogicalIndexField> GetByBusinessKeyAsync(params object[] keyValues)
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
            IEnumerable<BlueprintModels.LogicalIndexField> items,
            bool recurse = true)
        {
            // nothing to copy
        }

        /// <summary>
        /// Gets a function that maps a logicalIndexField to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.LogicalIndexField, string> GetLogicalKeyFunction()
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
        public override Func<BlueprintModels.LogicalIndexField, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.LogicalIndexFieldId == default || e.LogicalIndexFieldId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from a blueprint object to each object within a collection
        /// </summary>
        /// <param name="fromBlueprintObj">the blueprint object from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            BlueprintModels.LogicalIndexField fromBlueprintObj,
            IEnumerable<BlueprintModels.LogicalIndexField> toObjects)
        {
            foreach (BlueprintModels.LogicalIndexField obj in toObjects)
            {
                // populate the primary key within the object
                obj.LogicalIndexFieldId = fromBlueprintObj.LogicalIndexFieldId;
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<BlueprintModels.LogicalIndexField> items)
        {
            foreach (BlueprintModels.LogicalIndexField item in items)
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
        public override async Task PopulateForeignKeyValuesFromParentsAsync(IEnumerable<BlueprintModels.LogicalIndexField> items)
        {
            foreach (BlueprintModels.LogicalIndexField item in items)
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
        public override void PopulateMissingPrimaryKeysIfKnown(IEnumerable<BlueprintModels.LogicalIndexField> items)
        {
            foreach (BlueprintModels.LogicalIndexField item in items)
            {
                if (item.LogicalIndexFieldId == default || item.LogicalIndexFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.IndexName != default && item.IndexName != ""
                        && item.FieldName != default && item.FieldName != "")
                    {
                        item.LogicalIndexFieldId = DbUnitOfWork.LogicalIndexFields.GetLogicalIndexFieldIdByModelNameEntityNameIndexNameFieldName(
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
        public override async Task PopulateMissingPrimaryKeysIfKnownAsync(IEnumerable<BlueprintModels.LogicalIndexField> items)
        {
            foreach (BlueprintModels.LogicalIndexField item in items)
            {
                if (item.LogicalIndexFieldId == default || item.LogicalIndexFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.IndexName != default && item.IndexName != ""
                        && item.FieldName != default && item.FieldName != "")
                    {
                        item.LogicalIndexFieldId = await DbUnitOfWork.LogicalIndexFields.GetLogicalIndexFieldIdByModelNameEntityNameIndexNameFieldNameAsync(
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
            IEnumerable<BlueprintModels.LogicalIndexField> items,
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
            IEnumerable<BlueprintModels.LogicalIndexField> items,
            bool recurse = true)
        {
            // nothing to sort
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified LogicalIndexFieldId
        /// </summary>
        /// <param name="logicalIndexFieldId"></param>
        /// <returns></returns>
        public BlueprintModels.LogicalIndexField GetByLogicalIndexFieldId(int logicalIndexFieldId)
        {
            // get the rich entity
            DbEntities.LogicalIndexField logicalIndexField =
                DbUnitOfWork.LogicalIndexFields.GetRichEntityByLogicalIndexFieldId(
                    logicalIndexFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalIndexField);
        }

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified LogicalIndexFieldId
        /// </summary>
        /// <param name="logicalIndexFieldId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.LogicalIndexField> GetByLogicalIndexFieldIdAsync(int logicalIndexFieldId)
        {
            // get the rich entity
            DbEntities.LogicalIndexField logicalIndexField =
                await DbUnitOfWork.LogicalIndexFields.GetRichEntityByLogicalIndexFieldIdAsync(
                    logicalIndexFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalIndexField);
        }

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public BlueprintModels.LogicalIndexField GetByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            // get the rich entity
            DbEntities.LogicalIndexField logicalIndexField =
                DbUnitOfWork.LogicalIndexFields.GetRichEntityByModelNameEntityNameIndexNameFieldName(
                    modelName,
                    entityName,
                    indexName,
                    fieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalIndexField);
        }

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.LogicalIndexField> GetByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            // get the rich entity
            DbEntities.LogicalIndexField logicalIndexField =
                await DbUnitOfWork.LogicalIndexFields.GetRichEntityByModelNameEntityNameIndexNameFieldNameAsync(
                    modelName,
                    entityName,
                    indexName,
                    fieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalIndexField);
        }

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public BlueprintModels.LogicalIndexField GetByIndexIdFieldId(
            int indexId,
            int fieldId)
        {
            // get the rich entity
            DbEntities.LogicalIndexField logicalIndexField =
                DbUnitOfWork.LogicalIndexFields.GetRichEntityByIndexIdFieldId(
                    indexId,
                    fieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalIndexField);
        }

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.LogicalIndexField> GetByIndexIdFieldIdAsync(
            int indexId,
            int fieldId)
        {
            // get the rich entity
            DbEntities.LogicalIndexField logicalIndexField =
                await DbUnitOfWork.LogicalIndexFields.GetRichEntityByIndexIdFieldIdAsync(
                    indexId,
                    fieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(logicalIndexField);
        }

        #endregion
    }
}
