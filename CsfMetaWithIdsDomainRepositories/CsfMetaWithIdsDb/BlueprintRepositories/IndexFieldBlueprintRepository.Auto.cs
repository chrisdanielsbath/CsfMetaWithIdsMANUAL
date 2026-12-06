/****************************
 * IndexFieldBlueprintRepository.Auto.cs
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
    /// Repository class for the <see cref="BlueprintModels.IndexField" /> entity
    /// </summary>
    public partial class IndexFieldBlueprintRepository
        : CsfMetaWithIdsDbBlueprintRepository<BlueprintModels.IndexField, DbEntities.IndexField, ICsfMetaWithIdsDbUnitOfWork>,
        IIndexFieldBlueprintRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbUnitOfWork CsfMetaWithIdsDbUnitOfWork => DbUnitOfWork;

        #endregion

        #region Constructors
        public IndexFieldBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbRepository<DbEntities.IndexField> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified indexField
        /// </summary>
        /// <param name="indexField"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(BlueprintModels.IndexField indexField)
        {
            return new object[] { indexField.IndexFieldId };
        }

        /// <summary>
        /// Converts a blueprint object to a database entity
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DbEntities.IndexField ToDbEntity(BlueprintModels.IndexField blueprintObj)
        {
            return (DbEntities.IndexField)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.IndexField),
                typeof(DbEntities.IndexField));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of database entities
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DbEntities.IndexField> ToDbEntities(IEnumerable<BlueprintModels.IndexField> blueprintObjects)
        {
            return (IEnumerable<DbEntities.IndexField>)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.IndexField>),
                typeof(IEnumerable<DbEntities.IndexField>));
        }

        /// <summary>
        /// Applies mappings and sorting to convert a database entity to a blueprint object
        /// </summary>
        /// <param name="indexField"></param>
        /// <returns></returns>
        protected override BlueprintModels.IndexField ToBlueprintObject(DbEntities.IndexField indexField)
        {
            // map the supplied item to a blueprint object
            BlueprintModels.IndexField result = (BlueprintModels.IndexField)BlueprintUnitOfWork.FromEntityMapper.Map(
                indexField,
                typeof(DbEntities.IndexField),
                typeof(BlueprintModels.IndexField));

            // sort nested objects
            BlueprintUnitOfWork.IndexFields.SortNestedObjects(new List<BlueprintModels.IndexField> { result });

            // return the blueprint object
            return result;
        }

        /// <summary>
        /// Applies mappings and sorting to convert a set of database entities to a set of blueprint objects
        /// </summary>
        /// <param name="dbEntities"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.IndexField> ToBlueprintObjects(IEnumerable<DbEntities.IndexField> dbEntities)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.IndexField> result = (IEnumerable<BlueprintModels.IndexField>)BlueprintUnitOfWork.FromEntityMapper.Map(
                dbEntities,
                typeof(IEnumerable<DbEntities.IndexField>),
                typeof(IEnumerable<BlueprintModels.IndexField>));

            // sort nested objects
            BlueprintUnitOfWork.IndexFields.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of entity/blueprint pairs
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<KeyValuePair<DbEntities.IndexField, BlueprintModels.IndexField>> ToEntityBlueprintPairs(IEnumerable<BlueprintModels.IndexField> blueprintObjects)
        {
            // map the supplied items to entity/blueprint pairs
            return(IEnumerable<KeyValuePair<DbEntities.IndexField, BlueprintModels.IndexField>>)BlueprintUnitOfWork.ToEntityBlueprintPairMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.IndexField>),
                typeof(IEnumerable<KeyValuePair<DbEntities.IndexField, BlueprintModels.IndexField>>));
        }

        /// <summary>
        /// Converts a set of entity/blueprint pairs to a set of blueprint objects
        /// </summary>
        /// <param name="entityBlueprintPairs"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.IndexField> ToBlueprintObjects(IEnumerable<KeyValuePair<DbEntities.IndexField, BlueprintModels.IndexField>> entityBlueprintPairs)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.IndexField> result = (IEnumerable<BlueprintModels.IndexField>)BlueprintUnitOfWork.FromEntityBlueprintPairMapper.Map(
                entityBlueprintPairs,
                typeof(IEnumerable<KeyValuePair<DbEntities.IndexField, BlueprintModels.IndexField>>),
                typeof(IEnumerable<BlueprintModels.IndexField>));

            // sort nested objects
            BlueprintUnitOfWork.IndexFields.SortNestedObjects(result);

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
        public override BlueprintModels.IndexField GetByBusinessKey(params object[] keyValues)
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
        public override async Task<BlueprintModels.IndexField> GetByBusinessKeyAsync(params object[] keyValues)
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
            IEnumerable<BlueprintModels.IndexField> items,
            bool recurse = true)
        {
            // nothing to copy
        }

        /// <summary>
        /// Gets a function that maps a indexField to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.IndexField, string> GetLogicalKeyFunction()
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
        public override Func<BlueprintModels.IndexField, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.IndexFieldId == default || e.IndexFieldId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from a blueprint object to each object within a collection
        /// </summary>
        /// <param name="fromBlueprintObj">the blueprint object from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            BlueprintModels.IndexField fromBlueprintObj,
            IEnumerable<BlueprintModels.IndexField> toObjects)
        {
            foreach (BlueprintModels.IndexField obj in toObjects)
            {
                // populate the primary key within the object
                obj.IndexFieldId = fromBlueprintObj.IndexFieldId;
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<BlueprintModels.IndexField> items)
        {
            foreach (BlueprintModels.IndexField item in items)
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
        public override async Task PopulateForeignKeyValuesFromParentsAsync(IEnumerable<BlueprintModels.IndexField> items)
        {
            foreach (BlueprintModels.IndexField item in items)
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
        public override void PopulateMissingPrimaryKeysIfKnown(IEnumerable<BlueprintModels.IndexField> items)
        {
            foreach (BlueprintModels.IndexField item in items)
            {
                if (item.IndexFieldId == default || item.IndexFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.IndexName != default && item.IndexName != ""
                        && item.FieldName != default && item.FieldName != "")
                    {
                        item.IndexFieldId = DbUnitOfWork.IndexFields.GetIndexFieldIdByModelNameEntityNameIndexNameFieldName(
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
        public override async Task PopulateMissingPrimaryKeysIfKnownAsync(IEnumerable<BlueprintModels.IndexField> items)
        {
            foreach (BlueprintModels.IndexField item in items)
            {
                if (item.IndexFieldId == default || item.IndexFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.IndexName != default && item.IndexName != ""
                        && item.FieldName != default && item.FieldName != "")
                    {
                        item.IndexFieldId = await DbUnitOfWork.IndexFields.GetIndexFieldIdByModelNameEntityNameIndexNameFieldNameAsync(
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
            IEnumerable<BlueprintModels.IndexField> items,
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
            IEnumerable<BlueprintModels.IndexField> items,
            bool recurse = true)
        {
            // nothing to sort
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified IndexFieldId
        /// </summary>
        /// <param name="indexFieldId"></param>
        /// <returns></returns>
        public BlueprintModels.IndexField GetByIndexFieldId(int indexFieldId)
        {
            // get the rich entity
            DbEntities.IndexField indexField =
                DbUnitOfWork.IndexFields.GetRichEntityByIndexFieldId(
                    indexFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(indexField);
        }

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified IndexFieldId
        /// </summary>
        /// <param name="indexFieldId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.IndexField> GetByIndexFieldIdAsync(int indexFieldId)
        {
            // get the rich entity
            DbEntities.IndexField indexField =
                await DbUnitOfWork.IndexFields.GetRichEntityByIndexFieldIdAsync(
                    indexFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(indexField);
        }

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public BlueprintModels.IndexField GetByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            // get the rich entity
            DbEntities.IndexField indexField =
                DbUnitOfWork.IndexFields.GetRichEntityByModelNameEntityNameIndexNameFieldName(
                    modelName,
                    entityName,
                    indexName,
                    fieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(indexField);
        }

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.IndexField> GetByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            // get the rich entity
            DbEntities.IndexField indexField =
                await DbUnitOfWork.IndexFields.GetRichEntityByModelNameEntityNameIndexNameFieldNameAsync(
                    modelName,
                    entityName,
                    indexName,
                    fieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(indexField);
        }

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public BlueprintModels.IndexField GetByIndexIdFieldId(
            int indexId,
            int fieldId)
        {
            // get the rich entity
            DbEntities.IndexField indexField =
                DbUnitOfWork.IndexFields.GetRichEntityByIndexIdFieldId(
                    indexId,
                    fieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(indexField);
        }

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.IndexField> GetByIndexIdFieldIdAsync(
            int indexId,
            int fieldId)
        {
            // get the rich entity
            DbEntities.IndexField indexField =
                await DbUnitOfWork.IndexFields.GetRichEntityByIndexIdFieldIdAsync(
                    indexId,
                    fieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(indexField);
        }

        #endregion
    }
}
