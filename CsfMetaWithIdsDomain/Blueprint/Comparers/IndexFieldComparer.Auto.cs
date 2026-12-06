/****************************
 * IndexFieldComparer.Auto.cs
 ****************************/
using System.Collections.Generic;

namespace CsfMetaWithIds.Blueprint.Comparers
{
    /// <summary>
    /// Comparer used when sorting IndexField blueprint objects
    /// </summary>
    public partial class IndexFieldComparer
        : IComparer<IndexField>
    {

        #region Instance Methods
        public int Compare(
            IndexField x,
            IndexField y)
        {
            int result = x.SeqNo.CompareTo(y.SeqNo);
            return result;
        }

        #endregion
    }
}
