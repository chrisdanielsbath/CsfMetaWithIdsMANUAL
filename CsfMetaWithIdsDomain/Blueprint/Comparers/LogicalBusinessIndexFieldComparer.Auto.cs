/****************************
 * LogicalBusinessIndexFieldComparer.Auto.cs
 ****************************/
using System.Collections.Generic;

namespace CsfMetaWithIds.Blueprint.Comparers
{
    /// <summary>
    /// Comparer used when sorting LogicalBusinessIndexField blueprint objects
    /// </summary>
    public partial class LogicalBusinessIndexFieldComparer
        : IComparer<LogicalBusinessIndexField>
    {

        #region Instance Methods
        public int Compare(
            LogicalBusinessIndexField x,
            LogicalBusinessIndexField y)
        {
            int result = x.SeqNo.CompareTo(y.SeqNo);
            return result;
        }

        #endregion
    }
}
