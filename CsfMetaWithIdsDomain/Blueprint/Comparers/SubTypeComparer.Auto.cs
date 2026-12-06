/****************************
 * SubTypeComparer.Auto.cs
 ****************************/
using System.Collections.Generic;

namespace CsfMetaWithIds.Blueprint.Comparers
{
    /// <summary>
    /// Comparer used when sorting SubType blueprint objects
    /// </summary>
    public partial class SubTypeComparer
        : IComparer<SubType>
    {

        #region Instance Methods
        public int Compare(
            SubType x,
            SubType y)
        {
            int result = x.SubTypeSeqNo.CompareTo(y.SubTypeSeqNo);
            return result;
        }

        #endregion
    }
}
