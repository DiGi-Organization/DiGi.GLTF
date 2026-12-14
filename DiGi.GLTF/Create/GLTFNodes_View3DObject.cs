using DiGi.Core.Classes;
using DiGi.Geometry.Spatial.Classes;
using DiGi.Geometry.Spatial.Interfaces;
using DiGi.Geometry.Visual.Core.Interfaces;
using DiGi.GLTF.Classes;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Converts a <see cref="Classes.View3DObject"/> to <see cref="Classes.GLTFNode"/> instances in WORLD coordinates, honouring its <see cref="IAppearance"/>.
        /// <para>The geometry is drawn by <see cref="GLTFNode(IGeometry3D?, IAppearance?, string?, string?, string?, double)"/>, an infinite <see cref="Line3D"/> as a segment <see cref="Constants.Default.Line3DLength"/> long; a <see cref="Plane"/> is drawn as one node holding a point at its origin and three segments along its X, Y and Z axes coloured red, green and blue, each <see cref="Constants.Default.PlaneAxisLength"/> long. The node is named after the geometry type.</para>
        /// </summary>
        /// <param name="view3DObject">The <see cref="Classes.View3DObject"/> to convert. This value can be null.</param>
        /// <param name="reference">The unique reference of the nodes; null uses the <see cref="GuidObject.Guid"/> of the object.</param>
        /// <param name="properties">The JSON string with the properties shown for the nodes; null uses the JSON of the object (name, layer and user text included).</param>
        /// <param name="tolerance">The distance tolerance used during triangulation.</param>
        /// <returns>A list with one <see cref="Classes.GLTFNode"/>, or null when the object is null, has no supported geometry or its appearance is not visible.</returns>
        public static List<GLTFNode>? GLTFNodes(this View3DObject? view3DObject, string? reference, string? properties, double tolerance = Core.Constants.Tolerance.Distance)
        {
            IGeometry3D? geometry3D = view3DObject?.Geometry;
            if (view3DObject is null || geometry3D is null)
            {
                return null;
            }

            IAppearance? appearance = view3DObject.Appearance;
            if (appearance is not null && !appearance.Visible)
            {
                return null;
            }

            string reference_Temp = reference ?? view3DObject.Guid.ToString();
            string? properties_Temp = properties ?? Core.Convert.ToSystem_String(view3DObject);
            string name = geometry3D.GetType().Name;

            if (geometry3D is not Plane plane)
            {
                GLTFNode? gLTFNode = GLTFNode(geometry3D, appearance, name, reference_Temp, properties_Temp, tolerance);
                return gLTFNode is null ? null : [gLTFNode];
            }

            Point3D? origin = plane.Origin;
            Vector3D? axisX = plane.AxisX;
            Vector3D? axisY = plane.AxisY;
            Vector3D? axisZ = plane.AxisZ;
            if (origin is null || axisX is null || axisY is null || axisZ is null)
            {
                return null;
            }

            double opacity = appearance?.Opacity ?? 1;
            double length = Constants.Default.PlaneAxisLength;

            Color color_Origin = appearance?.Color ?? new Color(Constants.Default.CurveColor);
            Color color_AxisX = new(byte.MaxValue, 220, 50, 47);
            Color color_AxisY = new(byte.MaxValue, 60, 170, 60);
            Color color_AxisZ = new(byte.MaxValue, 40, 100, 220);

            List<GLTFLineSet?> gLTFLineSets =
            [
                GLTFLineSet([new Segment3D(origin, origin + (axisX.Unit * length))], color_AxisX, opacity, Constants.Default.PlaneAxisThickness),
                GLTFLineSet([new Segment3D(origin, origin + (axisY.Unit * length))], color_AxisY, opacity, Constants.Default.PlaneAxisThickness),
                GLTFLineSet([new Segment3D(origin, origin + (axisZ.Unit * length))], color_AxisZ, opacity, Constants.Default.PlaneAxisThickness),
            ];

            GLTFPointSet? gLTFPointSet = GLTFPointSet([origin], color_Origin, opacity, Constants.Default.PlaneOriginSize);

            GLTFNode? gLTFNode_Plane = GLTFNode(null, gLTFLineSets, [gLTFPointSet], name, reference_Temp, color_Origin, opacity, properties_Temp);
            return gLTFNode_Plane is null ? null : [gLTFNode_Plane];
        }
    }
}
