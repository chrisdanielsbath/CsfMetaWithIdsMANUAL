/****************************
 * LogicalIndexFieldComparer.Auto.cs
 ****************************/
using System.Collections.Generic;

namespace CsfMetaWithIds.Blueprint.Comparers
{
    /// <summary>
    /// Comparer used when sorting LogicalIndexField blueprint objects
    /// </summary>
    public partial class LogicalIndexFieldComparer
        : IComparer<LogicalIndexField>
    {

        #region Instance Methods
        public int Compare(
            LogicalIndexField x,
            LogicalIndexField y)
        {
            int result = x.SeqNo.CompareTo(y.SeqNo);
            return result;
        }

        #endregion
    }
}
