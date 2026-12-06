/****************************
 * QueryableEntityAggregateRepository.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// A repository that is used to retrieve aggregates from a relational store
    /// </summary>
    public partial class QueryableEntityAggregateRepository<TAggregateRoot>
        : ReadableEntityAggregateRepository<TAggregateRoot>,
        IQueryableRepository<TAggregateRoot>
        where TAggregateRoot : class
    {

        #region Constructors

        /// <summary>
        /// Initialises a new instance of the <see cref="QueryableEntityAggregateRepository{TAggregateRoot}" /> class
        /// </summary>
        /// <param name="entityRepository"></param>
        public QueryableEntityAggregateRepository(IQueryableAggregateRootRepository<TAggregateRoot> entityRepository) : base(entityRepository)
        {
            AggregateRootRepository = entityRepository;
        }

        #endregion

        #region Instance Properties

        /// <summary>
        /// The entity repository for the aggregate root
        /// </summary>
        protected IQueryableAggregateRootRepository<TAggregateRoot> AggregateRootRepository { get; }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Finds aggregates that satisfy the given condition
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public IEnumerable<TAggregateRoot> Find(Expression<Func<TAggregateRoot, bool>> predicate)
        {
            return AggregateRootRepository.FindAggregates(predicate);
        }

        /// <summary>
        /// Finds aggregates that satisfy the given condition
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public async Task<IEnumerable<TAggregateRoot>> FindAsync(Expression<Func<TAggregateRoot, bool>> predicate)
        {
            return await AggregateRootRepository.FindAggregatesAsync(predicate);
        }

        /// <summary>
        /// Finds the number of aggregates that satisfy the given condition
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public int FindCount(Expression<Func<TAggregateRoot, bool>> predicate)
        {
            return AggregateRootRepository.FindAggregatesCount(predicate);
        }

        /// <summary>
        /// Finds the number of aggregates that satisfy the given condition
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public async Task<int> FindCountAsync(Expression<Func<TAggregateRoot, bool>> predicate)
        {
            return await AggregateRootRepository.FindAggregatesCountAsync(predicate);
        }

        /// <summary>
        /// Finds aggregates that satisfy the given condition
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="orderBy"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public IEnumerable<TAggregateRoot> Find<TOrderBy>(
            Expression<Func<TAggregateRoot, bool>> predicate, 
            Expression<Func<TAggregateRoot, TOrderBy>> orderBy, 
            int pageIndex, 
            int pageSize)
        {
            return AggregateRootRepository.FindAggregates(predicate, orderBy, pageIndex, pageSize);
        }

        /// <summary>
        /// Finds aggregates that satisfy the given condition
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="orderBy"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<IEnumerable<TAggregateRoot>> FindAsync<TOrderBy>(
            Expression<Func<TAggregateRoot, bool>> predicate, 
            Expression<Func<TAggregateRoot, TOrderBy>> orderBy, 
            int pageIndex, 
            int pageSize)
        {
            return await AggregateRootRepository.FindAggregatesAsync(predicate, orderBy, pageIndex, pageSize);
        }

        #endregion
    }
}
