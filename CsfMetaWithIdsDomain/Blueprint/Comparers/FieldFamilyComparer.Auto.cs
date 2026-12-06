/****************************
 * FieldFamilyComparer.Auto.cs
 ****************************/
using System.Collections.Generic;

namespace CsfMetaWithIds.Blueprint.Comparers
{
    /// <summary>
    /// Comparer used when sorting FieldFamily blueprint objects
    /// </summary>
    public partial class FieldFamilyComparer
        : IComparer<FieldFamily>
    {

        #region Instance Methods
        public int Compare(
            FieldFamily x,
            FieldFamily y)
        {
            int result = x.FieldFamilySeqNo.CompareTo(y.FieldFamilySeqNo);
            return result;
        }

        #endregion
    }
}
