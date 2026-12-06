/****************************
 * BusinessIndexFieldComparer.Auto.cs
 ****************************/
using System.Collections.Generic;

namespace CsfMetaWithIds.Blueprint.Comparers
{
    /// <summary>
    /// Comparer used when sorting BusinessIndexField blueprint objects
    /// </summary>
    public partial class BusinessIndexFieldComparer
        : IComparer<BusinessIndexField>
    {

        #region Instance Methods
        public int Compare(
            BusinessIndexField x,
            BusinessIndexField y)
        {
            int result = x.SeqNo.CompareTo(y.SeqNo);
            return result;
        }

        #endregion
    }
}
