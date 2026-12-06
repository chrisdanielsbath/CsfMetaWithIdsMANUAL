/****************************
 * BusinessRelationshipFieldBlueprintRepository.Auto.cs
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
    /// Repository class for the <see cref="BlueprintModels.BusinessRelationshipField" /> entity
    /// </summary>
    public partial class BusinessRelationshipFieldBlueprintRepository
        : CsfMetaWithIdsDbBlueprintRepository<BlueprintModels.BusinessRelationshipField, DbEntities.BusinessRelationshipField, ICsfMetaWithIdsDbUnitOfWork>,
        IBusinessRelationshipFieldBlueprintRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbUnitOfWork CsfMetaWithIdsDbUnitOfWork => DbUnitOfWork;

        #endregion

        #region Constructors
        public BusinessRelationshipFieldBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbRepository<DbEntities.BusinessRelationshipField> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified businessRelationshipField
        /// </summary>
        /// <param name="businessRelationshipField"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(BlueprintModels.BusinessRelationshipField businessRelationshipField)
        {
            return new object[] { businessRelationshipField.BusinessRelationshipFieldId };
        }

        /// <summary>
        /// Converts a blueprint object to a database entity
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DbEntities.BusinessRelationshipField ToDbEntity(BlueprintModels.BusinessRelationshipField blueprintObj)
        {
            return (DbEntities.BusinessRelationshipField)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.BusinessRelationshipField),
                typeof(DbEntities.BusinessRelationshipField));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of database entities
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DbEntities.BusinessRelationshipField> ToDbEntities(IEnumerable<BlueprintModels.BusinessRelationshipField> blueprintObjects)
        {
            return (IEnumerable<DbEntities.BusinessRelationshipField>)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.BusinessRelationshipField>),
                typeof(IEnumerable<DbEntities.BusinessRelationshipField>));
        }

        /// <summary>
        /// Applies mappings and sorting to convert a database entity to a blueprint object
        /// </summary>
        /// <param name="businessRelationshipField"></param>
        /// <returns></returns>
        protected override BlueprintModels.BusinessRelationshipField ToBlueprintObject(DbEntities.BusinessRelationshipField businessRelationshipField)
        {
            // map the supplied item to a blueprint object
            BlueprintModels.BusinessRelationshipField result = (BlueprintModels.BusinessRelationshipField)BlueprintUnitOfWork.FromEntityMapper.Map(
                businessRelationshipField,
                typeof(DbEntities.BusinessRelationshipField),
                typeof(BlueprintModels.BusinessRelationshipField));

            // sort nested objects
            BlueprintUnitOfWork.BusinessRelationshipFields.SortNestedObjects(new List<BlueprintModels.BusinessRelationshipField> { result });

            // return the blueprint object
            return result;
        }

        /// <summary>
        /// Applies mappings and sorting to convert a set of database entities to a set of blueprint objects
        /// </summary>
        /// <param name="dbEntities"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.BusinessRelationshipField> ToBlueprintObjects(IEnumerable<DbEntities.BusinessRelationshipField> dbEntities)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.BusinessRelationshipField> result = (IEnumerable<BlueprintModels.BusinessRelationshipField>)BlueprintUnitOfWork.FromEntityMapper.Map(
                dbEntities,
                typeof(IEnumerable<DbEntities.BusinessRelationshipField>),
                typeof(IEnumerable<BlueprintModels.BusinessRelationshipField>));

            // sort nested objects
            BlueprintUnitOfWork.BusinessRelationshipFields.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of entity/blueprint pairs
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<KeyValuePair<DbEntities.BusinessRelationshipField, BlueprintModels.BusinessRelationshipField>> ToEntityBlueprintPairs(IEnumerable<BlueprintModels.BusinessRelationshipField> blueprintObjects)
        {
            // map the supplied items to entity/blueprint pairs
            return(IEnumerable<KeyValuePair<DbEntities.BusinessRelationshipField, BlueprintModels.BusinessRelationshipField>>)BlueprintUnitOfWork.ToEntityBlueprintPairMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.BusinessRelationshipField>),
                typeof(IEnumerable<KeyValuePair<DbEntities.BusinessRelationshipField, BlueprintModels.BusinessRelationshipField>>));
        }

        /// <summary>
        /// Converts a set of entity/blueprint pairs to a set of blueprint objects
        /// </summary>
        /// <param name="entityBlueprintPairs"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.BusinessRelationshipField> ToBlueprintObjects(IEnumerable<KeyValuePair<DbEntities.BusinessRelationshipField, BlueprintModels.BusinessRelationshipField>> entityBlueprintPairs)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.BusinessRelationshipField> result = (IEnumerable<BlueprintModels.BusinessRelationshipField>)BlueprintUnitOfWork.FromEntityBlueprintPairMapper.Map(
                entityBlueprintPairs,
                typeof(IEnumerable<KeyValuePair<DbEntities.BusinessRelationshipField, BlueprintModels.BusinessRelationshipField>>),
                typeof(IEnumerable<BlueprintModels.BusinessRelationshipField>));

            // sort nested objects
            BlueprintUnitOfWork.BusinessRelationshipFields.SortNestedObjects(result);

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
        public override BlueprintModels.BusinessRelationshipField GetByBusinessKey(params object[] keyValues)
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
        public override async Task<BlueprintModels.BusinessRelationshipField> GetByBusinessKeyAsync(params object[] keyValues)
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
            IEnumerable<BlueprintModels.BusinessRelationshipField> items,
            bool recurse = true)
        {
            // nothing to copy
        }

        /// <summary>
        /// Gets a function that maps a businessRelationshipField to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.BusinessRelationshipField, string> GetLogicalKeyFunction()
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
        public override Func<BlueprintModels.BusinessRelationshipField, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.BusinessRelationshipFieldId == default || e.BusinessRelationshipFieldId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from a blueprint object to each object within a collection
        /// </summary>
        /// <param name="fromBlueprintObj">the blueprint object from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            BlueprintModels.BusinessRelationshipField fromBlueprintObj,
            IEnumerable<BlueprintModels.BusinessRelationshipField> toObjects)
        {
            foreach (BlueprintModels.BusinessRelationshipField obj in toObjects)
            {
                // populate the primary key within the object
                obj.BusinessRelationshipFieldId = fromBlueprintObj.BusinessRelationshipFieldId;
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<BlueprintModels.BusinessRelationshipField> items)
        {
            foreach (BlueprintModels.BusinessRelationshipField item in items)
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
                if (item.ParentBusinessIndexFieldId == default || item.ParentBusinessIndexFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ParentEntityName != default && item.ParentEntityName != ""
                        && item.ParentIndexName != default && item.ParentIndexName != ""
                        && item.ParentFieldName != default && item.ParentFieldName != "")
                    {
                        item.ParentBusinessIndexFieldId = DbUnitOfWork.BusinessIndexFields.GetBusinessIndexFieldIdByModelNameEntityNameIndexNameFieldName(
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
        public override async Task PopulateForeignKeyValuesFromParentsAsync(IEnumerable<BlueprintModels.BusinessRelationshipField> items)
        {
            foreach (BlueprintModels.BusinessRelationshipField item in items)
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
                if (item.ParentBusinessIndexFieldId == default || item.ParentBusinessIndexFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.ParentEntityName != default && item.ParentEntityName != ""
                        && item.ParentIndexName != default && item.ParentIndexName != ""
                        && item.ParentFieldName != default && item.ParentFieldName != "")
                    {
                        item.ParentBusinessIndexFieldId = await DbUnitOfWork.BusinessIndexFields.GetBusinessIndexFieldIdByModelNameEntityNameIndexNameFieldNameAsync(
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
        public override void PopulateMissingPrimaryKeysIfKnown(IEnumerable<BlueprintModels.BusinessRelationshipField> items)
        {
            foreach (BlueprintModels.BusinessRelationshipField item in items)
            {
                if (item.BusinessRelationshipFieldId == default || item.BusinessRelationshipFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.RelationshipName != default && item.RelationshipName != ""
                        && item.ChildEntityName != default && item.ChildEntityName != ""
                        && item.ChildFieldName != default && item.ChildFieldName != "")
                    {
                        item.BusinessRelationshipFieldId = DbUnitOfWork.BusinessRelationshipFields.GetBusinessRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldName(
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
        public override async Task PopulateMissingPrimaryKeysIfKnownAsync(IEnumerable<BlueprintModels.BusinessRelationshipField> items)
        {
            foreach (BlueprintModels.BusinessRelationshipField item in items)
            {
                if (item.BusinessRelationshipFieldId == default || item.BusinessRelationshipFieldId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.RelationshipName != default && item.RelationshipName != ""
                        && item.ChildEntityName != default && item.ChildEntityName != ""
                        && item.ChildFieldName != default && item.ChildFieldName != "")
                    {
                        item.BusinessRelationshipFieldId = await DbUnitOfWork.BusinessRelationshipFields.GetBusinessRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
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
            IEnumerable<BlueprintModels.BusinessRelationshipField> items,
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
            IEnumerable<BlueprintModels.BusinessRelationshipField> items,
            bool recurse = true)
        {
            // nothing to sort
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified BusinessRelationshipFieldId
        /// </summary>
        /// <param name="businessRelationshipFieldId"></param>
        /// <returns></returns>
        public BlueprintModels.BusinessRelationshipField GetByBusinessRelationshipFieldId(int businessRelationshipFieldId)
        {
            // get the rich entity
            DbEntities.BusinessRelationshipField businessRelationshipField =
                DbUnitOfWork.BusinessRelationshipFields.GetRichEntityByBusinessRelationshipFieldId(
                    businessRelationshipFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(businessRelationshipField);
        }

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified BusinessRelationshipFieldId
        /// </summary>
        /// <param name="businessRelationshipFieldId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.BusinessRelationshipField> GetByBusinessRelationshipFieldIdAsync(int businessRelationshipFieldId)
        {
            // get the rich entity
            DbEntities.BusinessRelationshipField businessRelationshipField =
                await DbUnitOfWork.BusinessRelationshipFields.GetRichEntityByBusinessRelationshipFieldIdAsync(
                    businessRelationshipFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(businessRelationshipField);
        }

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public BlueprintModels.BusinessRelationshipField GetByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            // get the rich entity
            DbEntities.BusinessRelationshipField businessRelationshipField =
                DbUnitOfWork.BusinessRelationshipFields.GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldName(
                    modelName,
                    relationshipName,
                    childEntityName,
                    childFieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(businessRelationshipField);
        }

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.BusinessRelationshipField> GetByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            // get the rich entity
            DbEntities.BusinessRelationshipField businessRelationshipField =
                await DbUnitOfWork.BusinessRelationshipFields.GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
                    modelName,
                    relationshipName,
                    childEntityName,
                    childFieldName);

            // transform the rich entity and return the result
            return ToBlueprintObject(businessRelationshipField);
        }

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public BlueprintModels.BusinessRelationshipField GetByRelationshipIdChildFieldId(
            int relationshipId,
            int childFieldId)
        {
            // get the rich entity
            DbEntities.BusinessRelationshipField businessRelationshipField =
                DbUnitOfWork.BusinessRelationshipFields.GetRichEntityByRelationshipIdChildFieldId(
                    relationshipId,
                    childFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(businessRelationshipField);
        }

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.BusinessRelationshipField> GetByRelationshipIdChildFieldIdAsync(
            int relationshipId,
            int childFieldId)
        {
            // get the rich entity
            DbEntities.BusinessRelationshipField businessRelationshipField =
                await DbUnitOfWork.BusinessRelationshipFields.GetRichEntityByRelationshipIdChildFieldIdAsync(
                    relationshipId,
                    childFieldId);

            // transform the rich entity and return the result
            return ToBlueprintObject(businessRelationshipField);
        }

        #endregion
    }
}
