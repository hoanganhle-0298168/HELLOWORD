using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB_6_11_2026
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit
    .Attributes.TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData
        commandData, ref string message, ElementSet elements)
        {
            MessageBox.Show("NGUYEN VAN MUOI");
            return Result.Succeeded;
        }
    }
}
