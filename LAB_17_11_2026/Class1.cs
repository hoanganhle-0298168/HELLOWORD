
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.Attributes;

using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Globalization;
using System.Collections.Generic;

namespace LAB_17_11_2026
{
    [Transaction(TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        // ==========================================
        // MAIN FUNCTION
        // ==========================================

        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            try
            {
                // Get current Revit document
                UIDocument uidoc =
                    commandData.Application.ActiveUIDocument;

                Document doc = uidoc.Document;

                // ==================================
                // STEP 1: GET ALL WALLS
                // ==================================

                List<Wall> walls =
                    new FilteredElementCollector(doc)
                    .OfClass(typeof(Wall))
                    .WhereElementIsNotElementType()
                    .Cast<Wall>()
                    .OrderBy(w => w.Id.Value)
                    .ToList();

                if (walls.Count == 0)
                {
                    Autodesk.Revit.UI.TaskDialog.Show(
                        "Notice",
                        "No Wall elements found in this project!");

                    return Result.Cancelled;
                }

                // ==================================
                // STEP 2: GET RVT FILE PATH
                // ==================================

                string modelPath = doc.PathName;

                if (string.IsNullOrEmpty(modelPath))
                {
                    Autodesk.Revit.UI.TaskDialog.Show(
                        "Error",
                        "Please save the Revit project first!");

                    return Result.Cancelled;
                }

                string modelFolder =
                    Path.GetDirectoryName(modelPath);

                if (string.IsNullOrEmpty(modelFolder))
                {
                    Autodesk.Revit.UI.TaskDialog.Show(
                        "Error",
                        "Cannot determine Revit project folder!");

                    return Result.Failed;
                }

                // Create TXT file in RVT folder
                string outputPath =
                    Path.Combine(modelFolder, "Result.txt");

                // ==================================
                // STEP 3: EXPORT DATA TO TXT
                // ==================================

                using (StreamWriter sw =
                    new StreamWriter(outputPath, false, Encoding.UTF8))
                {
                    CultureInfo culture =
                        CultureInfo.InvariantCulture;

                    // Write title
                    sw.WriteLine(
                        "==============================================================");

                    sw.WriteLine(
                        "                    WALL INFORMATION");

                    sw.WriteLine(
                        "==============================================================");

                    sw.WriteLine();

                    // Write table header
                    sw.WriteLine(
                        "ID\tBASE CONSTRAINT\tB (m)\tH (m)\tV (m3)\tAREA (m2)\tLENGTH (m)");

                    sw.WriteLine(
                        "--------------------------------------------------------------------------");

                    // Loop through all Walls
                    foreach (Wall wall in walls)
                    {
                        // Get wall information

                        string condition =
                            findCondition(wall, doc);

                        double B =
                            findWidth(wall);

                        double H =
                            findHeight(wall);

                        double V =
                            findVolume(wall);

                        double area =
                            findArea(wall);

                        double L =
                            findLength(wall);

                        // ==================================
                        // CONVERT INTERNAL UNITS TO METRIC
                        // ==================================

                        double widthM =
                            UnitUtils.ConvertFromInternalUnits(
                                B, UnitTypeId.Meters);

                        double heightM =
                            UnitUtils.ConvertFromInternalUnits(
                                H, UnitTypeId.Meters);

                        double volumeM3 =
                            UnitUtils.ConvertFromInternalUnits(
                                V, UnitTypeId.CubicMeters);

                        double areaM2 =
                            UnitUtils.ConvertFromInternalUnits(
                                area, UnitTypeId.SquareMeters);

                        double lengthM =
                            UnitUtils.ConvertFromInternalUnits(
                                L, UnitTypeId.Meters);

                        // ==================================
                        // WRITE DATA TO TXT
                        // ==================================

                        sw.WriteLine(
                            wall.Id.Value + "\t" +
                            condition + "\t" +
                            widthM.ToString("F3", culture) + "\t" +
                            heightM.ToString("F3", culture) + "\t" +
                            volumeM3.ToString("F3", culture) + "\t" +
                            areaM2.ToString("F3", culture) + "\t" +
                            lengthM.ToString("F3", culture));
                    }

                    // ==================================
                    // WRITE TOTAL WALLS
                    // ==================================

                    sw.WriteLine();

                    sw.WriteLine(
                        "--------------------------------------------------------------------------");

                    sw.WriteLine(
                        "TOTAL WALLS: " + walls.Count);

                    sw.WriteLine();

                    sw.WriteLine(
                        "                  END OF WALL INFORMATION");

                    sw.WriteLine(
                        "==============================================================");
                }

                // ==================================
                // STEP 4: SHOW RESULT
                // ==================================

                Autodesk.Revit.UI.TaskDialog.Show(
                    "Export Successfully",
                    "Wall information exported successfully!\n\n" +
                    "Total Walls: " + walls.Count +
                    "\n\nFile location:\n" + outputPath);

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;

                Autodesk.Revit.UI.TaskDialog.Show(
                    "Export Error",
                    ex.ToString());

                return Result.Failed;
            }
        }


        // ==========================================
        // FUNCTION 1: FIND WALL WIDTH (B)
        // ==========================================

        private double findWidth(Element elem)
        {
            Wall wall = elem as Wall;

            if (wall == null)
                return 0.0;

            return wall.Width;
        }


        // ==========================================
        // FUNCTION 2: FIND WALL HEIGHT (H)
        // ==========================================

        private double findHeight(Element elem)
        {
            BoundingBoxXYZ box =
                elem.get_BoundingBox(null);

            if (box == null)
                return 0.0;

            return box.Max.Z - box.Min.Z;
        }


        // ==========================================
        // FUNCTION 3: FIND WALL VOLUME (V)
        // ==========================================

        private double findVolume(Element elem)
        {
            Parameter parameter =
                elem.get_Parameter(
                    BuiltInParameter.HOST_VOLUME_COMPUTED);

            if (parameter == null || !parameter.HasValue)
                return 0.0;

            return parameter.AsDouble();
        }


        // ==========================================
        // FUNCTION 4: FIND BASE CONSTRAINT
        // ==========================================

        private string findCondition(
            Element elem, Document doc)
        {
            Parameter parameter =
                elem.get_Parameter(
                    BuiltInParameter.WALL_BASE_CONSTRAINT);

            if (parameter == null)
                return "Unknown";

            ElementId levelId =
                parameter.AsElementId();

            Element level =
                doc.GetElement(levelId);

            if (level == null)
                return "Unknown";

            return level.Name;
        }


        // ==========================================
        // FUNCTION 5: FIND WALL AREA
        // ==========================================

        private double findArea(Element elem)
        {
            Parameter parameter =
                elem.get_Parameter(
                    BuiltInParameter.HOST_AREA_COMPUTED);

            if (parameter == null || !parameter.HasValue)
                return 0.0;

            return parameter.AsDouble();
        }


        // ==========================================
        // FUNCTION 6: FIND WALL LENGTH (L)
        // ==========================================

        private double findLength(Element elem)
        {
            LocationCurve locationCurve =
                elem.Location as LocationCurve;

            if (locationCurve == null)
                return 0.0;

            return locationCurve.Curve.Length;
        }
    }
}
