/****************************
 * SubTypeFieldFamilyComparer.Auto.cs
 ****************************/
using System.Collections.Generic;

namespace CsfMetaWithIds.Blueprint.Comparers
{
    /// <summary>
    /// Comparer used when sorting SubTypeFieldFamily blueprint objects
    /// </summary>
    public partial class SubTypeFieldFamilyComparer
        : IComparer<SubTypeFieldFamily>
    {

        #region Instance Methods
        public int Compare(
            SubTypeFieldFamily x,
            SubTypeFieldFamily y)
        {
            int result = x.SubTypeFieldFamilySeqNo.CompareTo(y.SubTypeFieldFamilySeqNo);
            return result;
        }

        #endregion
    }
}
