using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TS_SE_Tool.Save.Items
{
    internal class SiiNBlockCore
    {
        internal List<string> UnidentifiedLines = new List<string>();

        internal void removeWritenBlock(string _input)
        {
            TSSET_Help.fmRemoveWritenBlock(_input);
        }

        /// <summary>
        /// Writes back, unchanged, the original lines of fields this tool does not know
        /// (e.g. fields added by newer game versions), so saving does not drop them.
        /// </summary>
        internal void WriteUnidentifiedLines(StringBuilder _sb)
        {
            foreach (string line in UnidentifiedLines)
                _sb.AppendLine(line);
        }

        internal string WriteErrorMsg(string _message, string _tagLine, string _dataLine)
        {
            return _message + Environment.NewLine + this.GetType().Name.ToLower() + " | " + _tagLine + " = " + _dataLine;
        }

        internal string WriteErrorMsg( string _tagLine, string _dataLine)
        {
            return this.GetType().Name.ToLower() + " | " + _tagLine + " = " + _dataLine;
        }
    }
}
