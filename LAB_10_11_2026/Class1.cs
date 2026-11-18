using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HELLO_WORLD
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            // Chon Diem
            //UIDocument uidoc = commandData.Application.ActiveUIDocument;
            //ICollection<ElementId> SelectElement = uidoc.Selection.GetElementIds();
            //int totaCount = SelectElement.Count;
            //MessageBox.Show("Ban da chon" + totaCount.ToString() + "element");
            //return Result.Succeeded;

            // Code chon doi tuong
            //string IdList = "Danh sach ID da chon:\n";
            //foreach (ElementId e1 in SelectElement)
            //{
            //    IdList += e1.ToString() + "\n";
            //}
            //MessageBox.Show("Cac ID da chon:\n" + IdList);

            // chon doi tuong va dem so doi tuong da chon
            //UIDocument uidoc = commandData.Application.ActiveUIDocument;
            //IList<ElementId> selectedIds = uidoc.Selection.GetElementIds().ToList();
            //MessageBox.Show("Ban da chon " + selectedIds.Count.ToString() + " doi tuong");

            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            IList<ElementId> selectedIds = uidoc.Selection.GetElementIds().ToList();
            MessageBox.Show("Ban da chon " + selectedIds.Count.ToString() + " doi tuong");

            return Result.Succeeded;


        }
    }
}