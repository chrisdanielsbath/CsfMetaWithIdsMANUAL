/****************************
 * DomainRepository.Auto.cs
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
    /// Repository class for the <see cref="DbEntities.Domain" /> entity
    /// </summary>
    public partial class DomainRepository
        : CsfMetaWithIdsDbRepository<DbEntities.Domain>,
        IDomainRepository
    {

        #region Constructors
        public DomainRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately within each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified domain
        /// </summary>
        /// <param name="domain"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(DbEntities.Domain domain)
        {
            return new object[] { domain.DomainId };
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the domain with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Domain, bool>> GetPrimaryKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.DomainId == (int)keyValues[0]) && (e.DomainId != default && e.DomainId != default(int)));
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the specified domain
        /// </summary>
        /// <param name="domain"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Domain, bool>> GetPrimaryKeyPredicate(DbEntities.Domain domain)
        {
            return (e => 
                (e.DomainId == domain.DomainId) && (e.DomainId != default && e.DomainId != default(int)));
        }

        /// <summary>
        /// Gets the logical key predicate that can be used to identify the specified domain
        /// </summary>
        /// <param name="domain"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Domain, bool>> GetLogicalKeyPredicate(DbEntities.Domain domain)
        {
            return (e => 
                (e.ModelId == domain.ModelId) && 
                (e.DomainName == domain.DomainName));
        }

        /// <summary>
        /// Gets the object array of business key values that can be used to identify the specified domain
        /// </summary>
        /// <param name="domain"></param>
        /// <returns></returns>
        protected override object[] GetBusinessKeyObjectArray(DbEntities.Domain domain)
        {
            return new object[] { domain.ModelName, domain.DomainName };
        }

        /// <summary>
        /// Gets the business key predicate that can be used to identify the domain with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Domain, bool>> GetBusinessKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.ModelName == (string)keyValues[0]) && (e.ModelName != default && e.ModelName != "") && 
                (e.DomainName == (string)keyValues[1]) && (e.DomainName != default && e.DomainName != ""));
        }

        /// <summary>
        /// Copies non-primary key field values from one instance to another
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        protected override void CopyNonPkFields(
            DbEntities.Domain from,
            DbEntities.Domain to)
        {
            to.ModelId = from.ModelId;
            to.DomainName = from.DomainName;
            to.DomainType = from.DomainType;
            to.DomainDescription = from.DomainDescription;
            to.DataTypeId = from.DataTypeId;
            to.EnumerationId = from.EnumerationId;
            to.BasedOnDomainId = from.BasedOnDomainId;
            to.ExampleValueAsString = from.ExampleValueAsString;
            to.MinLength = from.MinLength;
            to.MaxLength = from.MaxLength;
            to.MinValue = from.MinValue;
            to.MaxValue = from.MaxValue;
            to.TotalDigits = from.TotalDigits;
            to.DecimalPlaces = from.DecimalPlaces;
            to.DatePrecision = from.DatePrecision;
        }

        /// <summary>
        /// Adds parent entities to the set of items to be returned by "Rich Entity" queries
        /// </summary>
        protected override void PopulateRichEntityIncludes()
        {
            // add the paths to included entities
            RichEntityIncludes.Add("Model");
            RichEntityIncludes.Add("DataType");
            RichEntityIncludes.Add("DataType.Model");
            RichEntityIncludes.Add("Enumeration");
            RichEntityIncludes.Add("Enumeration.DataType");
            RichEntityIncludes.Add("Enumeration.Model");
            RichEntityIncludes.Add("Enumeration.DataType.Model");
            RichEntityIncludes.Add("BasedOnDomain");
            RichEntityIncludes.Add("BasedOnDomain.DataType");
            RichEntityIncludes.Add("BasedOnDomain.Enumeration");
            RichEntityIncludes.Add("BasedOnDomain.Model");
            RichEntityIncludes.Add("BasedOnDomain.DataType.Model");
        }

        /// <summary>
        /// Returns a boolean reflecting whether the entity has references to child objects.  If it does, it will need special treatment
        /// </summary>
        /// <param name="domain"></param>
        /// <returns></returns>
        protected override bool EntityHasReferencesToChildObjects(DbEntities.Domain domain)
        {
            return
                (domain.BasedOnDomain != null)
                || (domain.BasedOnDomainId != default && domain.BasedOnDomainId != null);
        }

        /// <summary>
        /// Populates a sterilised copy of the entity - sterilised in the sense that references to child objects will have been removed
        /// </summary>
        /// <param name="domain"></param>
        /// <param name="sterilisedEntity"></param>
        protected override void PopulateSterilisedEntity(
            DbEntities.Domain domain,
            out DbEntities.Domain sterilisedEntity)
        {
             if (!EntityHasReferencesToChildObjects(domain))
            {
                sterilisedEntity = null;
            }
            else
            {
                sterilisedEntity = new DbEntities.Domain();;
                CopyPrimaryKeyValuesFromEntityToObjects(domain, new List<DbEntities.Domain> { sterilisedEntity });
                CopyNonPkFields(domain, sterilisedEntity);

                // now sterilise it
                sterilisedEntity.BasedOnDomain = null;
                sterilisedEntity.BasedOnDomainId = default;
            }
        }

        #endregion

        #region Methods that must be implemented separately within each concrete class

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        public override bool PopulateMissingPrimaryKeyIfKnown(DbEntities.Domain e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.DomainId == default || e.DomainId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int domainId = GetDomainIdByModelIdDomainName(
                    e.ModelId,
                    e.DomainName);

                // test whether the item has been found within the database
                if (domainId != default && domainId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.DomainId = domainId;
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
        public override async Task<bool> PopulateMissingPrimaryKeyIfKnownAsync(DbEntities.Domain e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.DomainId == default || e.DomainId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int domainId = await GetDomainIdByModelIdDomainNameAsync(
                    e.ModelId,
                    e.DomainName);

                // test whether the item has been found within the database
                if (domainId != default && domainId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.DomainId = domainId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates foreign key fields using unique key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<DbEntities.Domain> items)
        {
            foreach (DbEntities.Domain item in items)
            {
                // populate foreign key fields
                if (item.Model != null)
                {
                    if (item.Model.ModelId != default && item.Model.ModelId != default(int))
                    {
                        item.ModelId = item.Model.ModelId;
                    }
                }
                if (item.DataType != null)
                {
                    if (item.DataType.DataTypeId != default && item.DataType.DataTypeId != default(int))
                    {
                        item.DataTypeId = item.DataType.DataTypeId;
                    }
                }
                if (item.Enumeration != null)
                {
                    if (item.Enumeration.EnumerationId != default && item.Enumeration.EnumerationId != default(int))
                    {
                        item.EnumerationId = item.Enumeration.EnumerationId;
                    }
                }
                if (item.BasedOnDomain != null)
                {
                    if (item.BasedOnDomain.DomainId != default && item.BasedOnDomain.DomainId != default(int))
                    {
                        item.BasedOnDomainId = item.BasedOnDomain.DomainId;
                    }
                }
            }
        }

        /// <summary>
        /// Copies unique key values to child objects
        /// </summary>
        /// <param name="items"></param>
        public override void CopyUniqueKeyValuesToChildren(IEnumerable<DbEntities.Domain> items)
        {
            foreach (DbEntities.Domain item in items)
            {
                // populate foreign key fields within child objects (if any)
                if (item.DerivedDomains != null)
                {
                    foreach (DbEntities.Domain childItem in item.DerivedDomains)
                    {
                        if (item.DomainId != default && item.DomainId != default(int))
                        {
                            childItem.BasedOnDomainId = item.DomainId;
                        }
                    }
                }
                if (item.DerivedFields != null)
                {
                    foreach (DbEntities.Field childItem in item.DerivedFields)
                    {
                        if (item.DomainId != default && item.DomainId != default(int))
                        {
                            childItem.DomainId = item.DomainId;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets a function that maps a domain to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.Domain, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.ModelId.ToString() + "|"
                + (e.DomainName != null ? e.DomainName.ToString() + "|" : "<null>|")
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.Domain, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.DomainId == default || e.DomainId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from an entity to each object within a collection
        /// </summary>
        /// <param name="fromEntity">the entity from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            DbEntities.Domain fromEntity,
            IEnumerable<DbEntities.Domain> toObjects)
        {
            foreach (DbEntities.Domain obj in toObjects)
            {
                // populate the primary key within the object
                obj.DomainId = fromEntity.DomainId;
            }
        }

        #endregion

        #region Methods that return Ids

        /// <summary>
        /// Gets the DomainId of the unique Domain that is identified by the specified ModelName, DomainName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public int GetDomainIdByModelNameDomainName(
            string modelName,
            string domainName)
        {
            return (Find(
                    domain =>
                        (domain.Model.ModelName == modelName)
                        && (domain.DomainName == domainName)))
                .Select(domain => domain.DomainId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the DomainId of the unique Domain that is identified by the specified ModelName, DomainName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public async Task<int> GetDomainIdByModelNameDomainNameAsync(
            string modelName,
            string domainName)
        {
            return (await FindAsync(
                    domain =>
                        (domain.Model.ModelName == modelName)
                        && (domain.DomainName == domainName)))
                .Select(domain => domain.DomainId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the DomainId of the unique Domain that is identified by the specified ModelId, DomainName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public int GetDomainIdByModelIdDomainName(
            int modelId,
            string domainName)
        {
            return (Find(
                    domain =>
                        (domain.ModelId == modelId)
                        && (domain.DomainName == domainName)))
                .Select(domain => domain.DomainId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the DomainId of the unique Domain that is identified by the specified ModelId, DomainName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public async Task<int> GetDomainIdByModelIdDomainNameAsync(
            int modelId,
            string domainName)
        {
            return (await FindAsync(
                    domain =>
                        (domain.ModelId == modelId)
                        && (domain.DomainName == domainName)))
                .Select(domain => domain.DomainId)
                .FirstOrDefault();
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Domain that is identified by the specified DomainId
        /// </summary>
        /// <param name="domainId"></param>
        /// <returns></returns>
        public DbEntities.Domain GetByDomainId(int? domainId)
        {
            return (Find (
                    domain =>
                        (domain.DomainId == domainId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Domain that is identified by the specified DomainId
        /// </summary>
        /// <param name="domainId"></param>
        /// <returns></returns>
        public async Task<DbEntities.Domain> GetByDomainIdAsync(int? domainId)
        {
            return (await FindAsync (
                    domain =>
                        (domain.DomainId == domainId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Domain that is identified by the specified DomainId
        /// </summary>
        /// <param name="domainId"></param>
        /// <returns></returns>
        public DbEntities.Domain GetRichEntityByDomainId(int? domainId)
        {
            return (Find(
                    domain =>
                        (domain.DomainId == domainId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Domain that is identified by the specified DomainId
        /// </summary>
        /// <param name="domainId"></param>
        /// <returns></returns>
        public async Task<DbEntities.Domain> GetRichEntityByDomainIdAsync(int? domainId)
        {
            return (await FindAsync(
                    domain =>
                        (domain.DomainId == domainId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Domain that is identified by the specified ModelName, DomainName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public DbEntities.Domain GetByModelNameDomainName(
            string modelName,
            string domainName)
        {
            return (Find (
                    domain =>
                        (domain.Model.ModelName == modelName)
                        && (domain.DomainName == domainName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Domain that is identified by the specified ModelName, DomainName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Domain> GetByModelNameDomainNameAsync(
            string modelName,
            string domainName)
        {
            return (await FindAsync (
                    domain =>
                        (domain.Model.ModelName == modelName)
                        && (domain.DomainName == domainName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Domain that is identified by the specified ModelName, DomainName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public DbEntities.Domain GetRichEntityByModelNameDomainName(
            string modelName,
            string domainName)
        {
            return (Find(
                    domain =>
                        (domain.Model.ModelName == modelName)
                        && (domain.DomainName == domainName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Domain that is identified by the specified ModelName, DomainName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Domain> GetRichEntityByModelNameDomainNameAsync(
            string modelName,
            string domainName)
        {
            return (await FindAsync(
                    domain =>
                        (domain.Model.ModelName == modelName)
                        && (domain.DomainName == domainName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Domain that is identified by the specified ModelId, DomainName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public DbEntities.Domain GetByModelIdDomainName(
            int? modelId,
            string domainName)
        {
            return (Find (
                    domain =>
                        (domain.ModelId == modelId)
                        && (domain.DomainName == domainName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Domain that is identified by the specified ModelId, DomainName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Domain> GetByModelIdDomainNameAsync(
            int? modelId,
            string domainName)
        {
            return (await FindAsync (
                    domain =>
                        (domain.ModelId == modelId)
                        && (domain.DomainName == domainName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Domain that is identified by the specified ModelId, DomainName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public DbEntities.Domain GetRichEntityByModelIdDomainName(
            int? modelId,
            string domainName)
        {
            return (Find(
                    domain =>
                        (domain.ModelId == modelId)
                        && (domain.DomainName == domainName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Domain that is identified by the specified ModelId, DomainName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Domain> GetRichEntityByModelIdDomainNameAsync(
            int? modelId,
            string domainName)
        {
            return (await FindAsync(
                    domain =>
                        (domain.ModelId == modelId)
                        && (domain.DomainName == domainName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        #endregion
    }
}
