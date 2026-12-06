/****************************
 * EntityIncludePathComparer.Auto.cs
 ****************************/
using System.Collections.Generic;

namespace CsfMetaWithIds.Blueprint.Comparers
{
    /// <summary>
    /// Comparer used when sorting EntityIncludePath blueprint objects
    /// </summary>
    public partial class EntityIncludePathComparer
        : IComparer<EntityIncludePath>
    {

        #region Instance Methods
        public int Compare(
            EntityIncludePath x,
            EntityIncludePath y)
        {
            int result = x.SeqNo.CompareTo(y.SeqNo);
            return result;
        }

        #endregion
    }
}
