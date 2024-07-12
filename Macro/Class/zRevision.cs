using System;
using System.Text;

namespace Macro
{
    public class Revision
    {
        public string GetTitle()
        {
            StringBuilder Title = new StringBuilder();
            Title.Append("== Program Revision History ==" + Environment.NewLine);

            return Title.ToString();
        }
        public string GetHistory()
        {
            StringBuilder Revision = new StringBuilder();
            Revision.Append("Ver.1.0.0 SH Oh" + Environment.NewLine);
            Revision.Append("Create program - 프로그램 작성" + Environment.NewLine);
            Revision.Append(Environment.NewLine);


            //Revision.Append("Ver.1.0.1 SH Oh" + Environment.NewLine);
            //Revision.Append("fix bug - 버그 수정" + Environment.NewLine);
            //Revision.Append(Environment.NewLine);
            return Revision.ToString();
        }
    }
}