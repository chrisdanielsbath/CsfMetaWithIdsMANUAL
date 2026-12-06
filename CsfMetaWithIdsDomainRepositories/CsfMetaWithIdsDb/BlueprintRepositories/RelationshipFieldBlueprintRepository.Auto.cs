/****************************
 * RelationshipFieldBlueprintRepository.Auto.cs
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
    /// Repository class for the <see cref="BlueprintModels.RelationshipField" /> entity
    /// </summary>
    public partial class RelationshipFieldBlueprintRepository
        : CsfMetaWithIdsDbBlueprintRepository<BlueprintModels.RelationshipField, DbEntities.RelationshipField, ICsfMetaWithIdsDbUnitOfWork>,
        IRelationshipFieldBlueprintRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbUnitOfWork CsfMetaWithIdsDbUnitOfWork => DbUnitOfWork;

        #endregion

        #region Constructors
        public RelationshipFieldBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbRepository<DbEntities.RelationshipField> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified relationshipField
        /// </summary>
        /// <param name="relationshipField"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(BlueprintModels.RelationshipField relationshipField)
        {
            return new object[] { relationshipField.RelationshipFieldId };
        }

        /// <summary>
        /// Converts a blueprint object to a database entity
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DbEntities.RelationshipField ToDbEntity(BlueprintModels.RelationshipField blueprintObj)
        {
            return (DbEntities.RelationshipField)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.RelationshipField),
                typeof(DbEntities.RelationshipField));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of database entities
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DbEntities.RelationshipField> ToDbEntities(IEnumerable<BlueprintModels.RelationshipField> blueprintObjects)
        {
            return (IEnumerable<DbEntities.RelationshipField>)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.RelationshipField>),
                typeof(IEnumerable<DbEntities.RelationshipField>));
        }

        /// <summary>
        /// Applies mappings and sorting to convert a database entity to a blueprint object
        /// </summary>
        /// <param name="relationshipField"></param>
        /// <returns></returns>
        protected override BlueprintModels.RelationshipField ToBlueprintObject(DbEntities.RelationshipField relationshipField)
        {
            // map the supplied item to a blueprint object
            BlueprintModels.RelationshipField result = (BlueprintModels.RelationshipField)BlueprintUnitOfWork.FromEntityMapper.Map(
                relationshipField,
                typeof(DbEntities.RelationshipField),
                typeof(BlueprintModels.RelationshipField));

            // sort nested objects
            BlueprintUnitOfWork.RelationshipFields.SortNestedObjects(new List<BlueprintModels.RelationshipField> { result });

            // return the blueprint object
            return result;
        }

        /// <summary>
        /// Applies mappings and sorting to convert a set of database entities to a set of blueprint objects
        /// </summary>
        /// <param name="dbEntities"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.RelationshipField> ToBlueprintObjects(IEnumerable<DbEntities.RelationshipField> dbEntities)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.RelationshipField> result = (IEnumerable<BlueprintModels.RelationshipField>)BlueprintUnitOfWork.FromEntityMapper.Map(
                dbEntities,
                typeof(IEnumerable<DbEntities.RelationshipField>),
                typeof(IEnumerable<BlueprintModels.RelationshipField>));

            // sort nested objects
            BlueprintUnitOfWork.RelationshipFields.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of entity/blueprint pairs
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<KeyValuePair<DbEntities.RelationshipField, BlueprintModels.RelationshipField>> ToEntityBlueprintPairs(IEnumerable<BlueprintModels.RelationshipField> blueprintObjects)
        {
            // map the supplied items to entity/blueprint pairs
            return(IEnumerable<KeyValuePair<DbEntities.RelationshipField, BlueprintModels.RelationshipField>>)BlueprintUnitOfWork.ToEntityBlueprintPairMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.RelationshipField>),
                typeof(IEnumerable<KeyValuePair<DbEntities.RelationshipField, BlueprintModels.RelationshipField>>));
        }

        /// <summary>
        /// Converts a set of entity/blueprint pairs to a set of blueprint objects
        /// </summary>
        /// <param name="entityBlueprintPairs"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.RelationshipField> ToBlueprintObjects(IEnumerable<KeyValuePair<DbEntities.RelationshipField, BlueprintModels.RelationshipField>> entityBlueprintPairs)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.RelationshipField> result = (IEnumerable<BlueprintModels.RelationshipField>)BlueprintUnitOfWork.FromEntityBlueprintPairMapper.Map(
                entityBlueprintPairs,
                typeof(IEnumerable<KeyValuePair<DbEntities.RelationshipField, BlueprintModels.RelationshipField>>),
                typeof(IEnumerable<BlueprintModels.RelationshipField>));

            // sort nested objects
            BlueprintUnitOfWork.RelationshipFields.SortNestedObjects(result);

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
        public override BlueprintModels.RelationshipField GetByBusinessKey(params object[] keyValues)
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
        public override async Task<BlueprintModels.RelationshipField> GetByBusinessKeyAsync(params object[] keyValues)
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
            IEnumerable<BlueprintModels.RelationshipField> items,
            bool recurse = true)
        {
            // nothing to copy
        }

        /// <summary>
        /// Gets a function that maps a relationshipField to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.RelationshipField, string> GetLogicalKeyFunction()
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
        public override Func<BlueprintModels.RelationshipField, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.RelationshipFieldId == default || e.RelationshipFieldId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from a blueprint object to each object within a collection
        /// </summary>
        /// <param name="fromBlueprintObj">the blueprint object from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            BlueprintModels.RelationshipField fromBlueprintObj,
            IEnumerable<BlueprintModels.RelationshipField> toObjects)
        {
            foreach (BlueprintModels.RelationshipField obj in toObjects)
            {
                // populate the primary key within the object
                obj.RelationshipFieldId = fromBlueprintObj.RelationshipFieldId;
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<BlueprintModels.RelationshipField> items)
        {
            foreach (BlueprintModels.RelationshipField item in items)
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
                if (item.ParentIndexFieldId == default || item.ParentIndexFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ParentEntityName != default && item.ParentEntityName != ""
                        && item.ParentIndexName != default && item.ParentIndexName != ""
                        && item.ParentFieldName != default && item.ParentFieldName != "")
                    {
                        item.ParentIndexFieldId = DbUnitOfWork.IndexFields.GetIndexFieldIdByModelNameEntityNameIndexNameFieldName(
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
        public override async Task PopulateForeignKeyValuesFromParentsAsync(IEnumerable<BlueprintModels.RelationshipField> items)
        {
            foreach (BlueprintModels.RelationshipField item in items)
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
                if (item.ParentIndexFieldId == default || item.ParentIndexFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ParentEntityName != default && item.ParentEntityName != ""
                        && item.ParentIndexName != default && item.ParentIndexName != ""
                        && item.ParentFieldName != default && item.ParentFieldName != "")
                    {
                        item.ParentIndexFieldId = await DbUnitOfWork.IndexFields.GetIndexFieldIdByModelNameEntityNameIndexNameFieldNameAsync(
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
        public override void PopulateMissingPrimaryKeysIfKnown(IEnumerable<BlueprintModels.RelationshipField> items)
        {
            foreach (BlueprintModels.RelationshipField item in items)
            {
                if (item.RelationshipFieldId == default || item.RelationshipFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.RelationshipName != default && item.RelationshipName != ""
                        && item.ChildEntityName != default && item.ChildEntityName != ""
                        && item.ChildFieldName != default && item.ChildFieldName != "")
                    {
                        item.RelationshipFieldId = DbUnitOfWork.RelationshipFields.GetRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldName(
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
        public override async Task PopulateMissingPrimaryKeysIfKnownAsync(IEnumerable<BlueprintModels.RelationshipField> items)
        {
            foreach (BlueprintModels.RelationshipField item in items)
            {
                if (item.RelationshipFieldId == default || item.RelationshipFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.RelationshipName != default && item.RelationshipName != ""
                        && item.ChildEntityName != default && item.ChildEntityName != ""
                        && item.ChildFieldName != default && item.ChildFieldName != "")
                    {
                        item.RelationshipFieldId = await DbUnitOfWork.RelationshipFields.GetRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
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
            IEnumerable<BlueprintModels.RelationshipField> items,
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
            IEnumerable<BlueprintModels.RelationshipField> items,
            bool recurse = true)
        {
            // nothing to sort
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified RelationshipFieldId
        /// </summary>
        /// <param name="relationshipFieldId"></param>
        /// <returns></returns>
        public BlueprintModels.RelationshipField GetByRelationshipFieldId(int relationshipFieldId)
        {
            // get the rich entity
            DbEntities.RelationshipField relationshipField =
                DbUnitOfWork.RelationshipFields.GetRichEntityByRelationshipFieldId(
                    relationshipFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(relationshipField);
        }

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified RelationshipFieldId
        /// </summary>
        /// <param name="relationshipFieldId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.RelationshipField> GetByRelationshipFieldIdAsync(int relationshipFieldId)
        {
            // get the rich entity
            DbEntities.RelationshipField relationshipField =
                await DbUnitOfWork.RelationshipFields.GetRichEntityByRelationshipFieldIdAsync(
                    relationshipFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(relationshipField);
        }

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public BlueprintModels.RelationshipField GetByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            // get the rich entity
            DbEntities.RelationshipField relationshipField =
                DbUnitOfWork.RelationshipFields.GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldName(
                    modelName,
                    relationshipName,
                    childEntityName,
                    childFieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(relationshipField);
        }

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.RelationshipField> GetByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            // get the rich entity
            DbEntities.RelationshipField relationshipField =
                await DbUnitOfWork.RelationshipFields.GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
                    modelName,
                    relationshipName,
                    childEntityName,
                    childFieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(relationshipField);
        }

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public BlueprintModels.RelationshipField GetByRelationshipIdChildFieldId(
            int relationshipId,
            int childFieldId)
        {
            // get the rich entity
            DbEntities.RelationshipField relationshipField =
                DbUnitOfWork.RelationshipFields.GetRichEntityByRelationshipIdChildFieldId(
                    relationshipId,
                    childFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(relationshipField);
        }

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.RelationshipField> GetByRelationshipIdChildFieldIdAsync(
            int relationshipId,
            int childFieldId)
        {
            // get the rich entity
            DbEntities.RelationshipField relationshipField =
                await DbUnitOfWork.RelationshipFields.GetRichEntityByRelationshipIdChildFieldIdAsync(
                    relationshipId,
                    childFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(relationshipField);
        }

        #endregion
    }
}
