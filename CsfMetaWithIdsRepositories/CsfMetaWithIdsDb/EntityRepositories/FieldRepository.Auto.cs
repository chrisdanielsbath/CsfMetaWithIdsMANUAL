/****************************
 * FieldRepository.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EntityRepositories
{
    /// <summary>
    /// Repository class for the <see cref="DbEntities.Field" /> entity
    /// </summary>
    public partial class FieldRepository
        : CsfMetaWithIdsDbRepository<DbEntities.Field>,
        IFieldRepository
    {

        #region Constructors
        public FieldRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately within each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified field
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(DbEntities.Field field)
        {
            return new object[] { field.FieldId };
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the field with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Field, bool>> GetPrimaryKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.FieldId == (int)keyValues[0]) && (e.FieldId != default && e.FieldId != default(int)));
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the specified field
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Field, bool>> GetPrimaryKeyPredicate(DbEntities.Field field)
        {
            return (e => 
                (e.FieldId == field.FieldId) && (e.FieldId != default && e.FieldId != default(int)));
        }

        /// <summary>
        /// Gets the logical key predicate that can be used to identify the specified field
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Field, bool>> GetLogicalKeyPredicate(DbEntities.Field field)
        {
            return (e => 
                (e.EntityId == field.EntityId) && 
                (e.FieldName == field.FieldName));
        }

        /// <summary>
        /// Gets the object array of business key values that can be used to identify the specified field
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        protected override object[] GetBusinessKeyObjectArray(DbEntities.Field field)
        {
            return new object[] { field.ModelName, field.EntityName, field.FieldName };
        }

        /// <summary>
        /// Gets the business key predicate that can be used to identify the field with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Field, bool>> GetBusinessKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.ModelName == (string)keyValues[0]) && (e.ModelName != default && e.ModelName != "") && 
                (e.EntityName == (string)keyValues[1]) && (e.EntityName != default && e.EntityName != "") && 
                (e.FieldName == (string)keyValues[2]) && (e.FieldName != default && e.FieldName != ""));
        }

        /// <summary>
        /// Copies non-primary key field values from one instance to another
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        protected override void CopyNonPkFields(
            DbEntities.Field from,
            DbEntities.Field to)
        {
            to.EntityId = from.EntityId;
            to.FieldName = from.FieldName;
            to.DbColumnName = from.DbColumnName;
            to.DomainId = from.DomainId;
            to.IsNullable = from.IsNullable;
            to.IsIdentity = from.IsIdentity;
            to.IsUpdatable = from.IsUpdatable;
            to.FieldDescription = from.FieldDescription;
            to.FieldLabel = from.FieldLabel;
            to.ExampleValueAsString = from.ExampleValueAsString;
            to.FieldUsage = from.FieldUsage;
            to.IsScalarFieldToSerialiseInPersistenceModel = from.IsScalarFieldToSerialiseInPersistenceModel;
            to.IsScalarFieldToSerialiseInDomainModel = from.IsScalarFieldToSerialiseInDomainModel;
            to.IsSeqNoField = from.IsSeqNoField;
            to.IsDiscriminatorField = from.IsDiscriminatorField;
            to.FieldFamilyId = from.FieldFamilyId;
            to.PropertySeq = from.PropertySeq;
            to.IsXmlAttribute = from.IsXmlAttribute;
        }

        /// <summary>
        /// Adds parent entities to the set of items to be returned by "Rich Entity" queries
        /// </summary>
        protected override void PopulateRichEntityIncludes()
        {
            // add the paths to included entities
            RichEntityIncludes.Add("Entity");
            RichEntityIncludes.Add("Entity.Model");
            RichEntityIncludes.Add("Domain");
            RichEntityIncludes.Add("Domain.DataType");
            RichEntityIncludes.Add("Domain.Enumeration");
            RichEntityIncludes.Add("Domain.Model");
            RichEntityIncludes.Add("Domain.DataType.Model");
            RichEntityIncludes.Add("FieldFamily");
            RichEntityIncludes.Add("FieldFamily.Entity");
            RichEntityIncludes.Add("FieldFamily.Entity.Model");
        }

        /// <summary>
        /// Returns a boolean reflecting whether the entity has references to child objects.  If it does, it will need special treatment
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        protected override bool EntityHasReferencesToChildObjects(DbEntities.Field field)
        {
            return false;
        }

        /// <summary>
        /// Populates a sterilised copy of the entity - sterilised in the sense that references to child objects will have been removed
        /// </summary>
        /// <param name="field"></param>
        /// <param name="sterilisedEntity"></param>
        protected override void PopulateSterilisedEntity(
            DbEntities.Field field,
            out DbEntities.Field sterilisedEntity)
        {
            sterilisedEntity = null;
        }

        #endregion

        #region Methods that must be implemented separately within each concrete class

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        public override bool PopulateMissingPrimaryKeyIfKnown(DbEntities.Field e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.FieldId == default || e.FieldId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int fieldId = GetFieldIdByEntityIdFieldName(
                    e.EntityId,
                    e.FieldName);

                // test whether the item has been found within the database
                if (fieldId != default && fieldId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.FieldId = fieldId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        public override async Task<bool> PopulateMissingPrimaryKeyIfKnownAsync(DbEntities.Field e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.FieldId == default || e.FieldId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int fieldId = await GetFieldIdByEntityIdFieldNameAsync(
                    e.EntityId,
                    e.FieldName);

                // test whether the item has been found within the database
                if (fieldId != default && fieldId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.FieldId = fieldId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates foreign key fields using unique key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<DbEntities.Field> items)
        {
            foreach (DbEntities.Field item in items)
            {
                // populate foreign key fields
                if (item.Entity != null)
                {
                    if (item.Entity.EntityId != default && item.Entity.EntityId != default(int))
                    {
                        item.EntityId = item.Entity.EntityId;
                    }
                }
                if (item.Domain != null)
                {
                    if (item.Domain.DomainId != default && item.Domain.DomainId != default(int))
                    {
                        item.DomainId = item.Domain.DomainId;
                    }
                }
                if (item.FieldFamily != null)
                {
                    if (item.FieldFamily.FieldFamilyId != default && item.FieldFamily.FieldFamilyId != default(int))
                    {
                        item.FieldFamilyId = item.FieldFamily.FieldFamilyId;
                    }
                }
            }
        }

        /// <summary>
        /// Copies unique key values to child objects
        /// </summary>
        /// <param name="items"></param>
        public override void CopyUniqueKeyValuesToChildren(IEnumerable<DbEntities.Field> items)
        {
            foreach (DbEntities.Field item in items)
            {
                // populate foreign key fields within child objects (if any)
                if (item.IndexFields != null)
                {
                    foreach (DbEntities.IndexField childItem in item.IndexFields)
                    {
                        if (item.FieldId != default && item.FieldId != default(int))
                        {
                            childItem.FieldId = item.FieldId;
                        }
                    }
                }
                if (item.LogicalIndexFields != null)
                {
                    foreach (DbEntities.LogicalIndexField childItem in item.LogicalIndexFields)
                    {
                        if (item.FieldId != default && item.FieldId != default(int))
                        {
                            childItem.FieldId = item.FieldId;
                        }
                    }
                }
                if (item.LogicalBusinessIndexFields != null)
                {
                    foreach (DbEntities.LogicalBusinessIndexField childItem in item.LogicalBusinessIndexFields)
                    {
                        if (item.FieldId != default && item.FieldId != default(int))
                        {
                            childItem.FieldId = item.FieldId;
                        }
                    }
                }
                if (item.BusinessIndexFields != null)
                {
                    foreach (DbEntities.BusinessIndexField childItem in item.BusinessIndexFields)
                    {
                        if (item.FieldId != default && item.FieldId != default(int))
                        {
                            childItem.FieldId = item.FieldId;
                        }
                    }
                }
                if (item.RelationshipFields != null)
                {
                    foreach (DbEntities.RelationshipField childItem in item.RelationshipFields)
                    {
                        if (item.FieldId != default && item.FieldId != default(int))
                        {
                            childItem.ChildFieldId = item.FieldId;
                        }
                    }
                }
                if (item.LogicalRelationshipFields != null)
                {
                    foreach (DbEntities.LogicalRelationshipField childItem in item.LogicalRelationshipFields)
                    {
                        if (item.FieldId != default && item.FieldId != default(int))
                        {
                            childItem.ChildFieldId = item.FieldId;
                        }
                    }
                }
                if (item.LogicalBusinessRelationshipFields != null)
                {
                    foreach (DbEntities.LogicalBusinessRelationshipField childItem in item.LogicalBusinessRelationshipFields)
                    {
                        if (item.FieldId != default && item.FieldId != default(int))
                        {
                            childItem.ChildFieldId = item.FieldId;
                        }
                    }
                }
                if (item.BusinessRelationshipFields != null)
                {
                    foreach (DbEntities.BusinessRelationshipField childItem in item.BusinessRelationshipFields)
                    {
                        if (item.FieldId != default && item.FieldId != default(int))
                        {
                            childItem.ChildFieldId = item.FieldId;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets a function that maps a field to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.Field, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.EntityId.ToString() + "|"
                + (e.FieldName != null ? e.FieldName.ToString() + "|" : "<null>|")
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.Field, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.FieldId == default || e.FieldId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from an entity to each object within a collection
        /// </summary>
        /// <param name="fromEntity">the entity from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            DbEntities.Field fromEntity,
            IEnumerable<DbEntities.Field> toObjects)
        {
            foreach (DbEntities.Field obj in toObjects)
            {
                // populate the primary key within the object
                obj.FieldId = fromEntity.FieldId;
            }
        }

        #endregion

        #region Methods that return Ids

        /// <summary>
        /// Gets the FieldId of the unique Field that is identified by the specified ModelName, EntityName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public int GetFieldIdByModelNameEntityNameFieldName(
            string modelName,
            string entityName,
            string fieldName)
        {
            return (Find(
                    field =>
                        (field.Entity.Model.ModelName == modelName)
                        && (field.Entity.EntityName == entityName)
                        && (field.FieldName == fieldName)))
                .Select(field => field.FieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the FieldId of the unique Field that is identified by the specified ModelName, EntityName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<int> GetFieldIdByModelNameEntityNameFieldNameAsync(
            string modelName,
            string entityName,
            string fieldName)
        {
            return (await FindAsync(
                    field =>
                        (field.Entity.Model.ModelName == modelName)
                        && (field.Entity.EntityName == entityName)
                        && (field.FieldName == fieldName)))
                .Select(field => field.FieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the FieldId of the unique Field that is identified by the specified EntityId, FieldName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public int GetFieldIdByEntityIdFieldName(
            int entityId,
            string fieldName)
        {
            return (Find(
                    field =>
                        (field.EntityId == entityId)
                        && (field.FieldName == fieldName)))
                .Select(field => field.FieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the FieldId of the unique Field that is identified by the specified EntityId, FieldName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<int> GetFieldIdByEntityIdFieldNameAsync(
            int entityId,
            string fieldName)
        {
            return (await FindAsync(
                    field =>
                        (field.EntityId == entityId)
                        && (field.FieldName == fieldName)))
                .Select(field => field.FieldId)
                .FirstOrDefault();
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Field that is identified by the specified FieldId
        /// </summary>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public DbEntities.Field GetByFieldId(int? fieldId)
        {
            return (Find (
                    field =>
                        (field.FieldId == fieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Field that is identified by the specified FieldId
        /// </summary>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.Field> GetByFieldIdAsync(int? fieldId)
        {
            return (await FindAsync (
                    field =>
                        (field.FieldId == fieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Field that is identified by the specified FieldId
        /// </summary>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public DbEntities.Field GetRichEntityByFieldId(int? fieldId)
        {
            return (Find(
                    field =>
                        (field.FieldId == fieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Field that is identified by the specified FieldId
        /// </summary>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.Field> GetRichEntityByFieldIdAsync(int? fieldId)
        {
            return (await FindAsync(
                    field =>
                        (field.FieldId == fieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Field that is identified by the specified ModelName, EntityName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public DbEntities.Field GetByModelNameEntityNameFieldName(
            string modelName,
            string entityName,
            string fieldName)
        {
            return (Find (
                    field =>
                        (field.Entity.Model.ModelName == modelName)
                        && (field.Entity.EntityName == entityName)
                        && (field.FieldName == fieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Field that is identified by the specified ModelName, EntityName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Field> GetByModelNameEntityNameFieldNameAsync(
            string modelName,
            string entityName,
            string fieldName)
        {
            return (await FindAsync (
                    field =>
                        (field.Entity.Model.ModelName == modelName)
                        && (field.Entity.EntityName == entityName)
                        && (field.FieldName == fieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Field that is identified by the specified ModelName, EntityName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public DbEntities.Field GetRichEntityByModelNameEntityNameFieldName(
            string modelName,
            string entityName,
            string fieldName)
        {
            return (Find(
                    field =>
                        (field.Entity.Model.ModelName == modelName)
                        && (field.Entity.EntityName == entityName)
                        && (field.FieldName == fieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Field that is identified by the specified ModelName, EntityName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Field> GetRichEntityByModelNameEntityNameFieldNameAsync(
            string modelName,
            string entityName,
            string fieldName)
        {
            return (await FindAsync(
                    field =>
                        (field.Entity.Model.ModelName == modelName)
                        && (field.Entity.EntityName == entityName)
                        && (field.FieldName == fieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Field that is identified by the specified EntityId, FieldName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public DbEntities.Field GetByEntityIdFieldName(
            int? entityId,
            string fieldName)
        {
            return (Find (
                    field =>
                        (field.EntityId == entityId)
                        && (field.FieldName == fieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Field that is identified by the specified EntityId, FieldName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Field> GetByEntityIdFieldNameAsync(
            int? entityId,
            string fieldName)
        {
            return (await FindAsync (
                    field =>
                        (field.EntityId == entityId)
                        && (field.FieldName == fieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Field that is identified by the specified EntityId, FieldName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public DbEntities.Field GetRichEntityByEntityIdFieldName(
            int? entityId,
            string fieldName)
        {
            return (Find(
                    field =>
                        (field.EntityId == entityId)
                        && (field.FieldName == fieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Field that is identified by the specified EntityId, FieldName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Field> GetRichEntityByEntityIdFieldNameAsync(
            int? entityId,
            string fieldName)
        {
            return (await FindAsync(
                    field =>
                        (field.EntityId == entityId)
                        && (field.FieldName == fieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        #endregion
    }
}
