using DiGi.Geometry.Spatial.Classes;
using DiGi.Geometry.Spatial.Interfaces;
using DiGi.GLTF.Classes;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Query
    {
        /// <summary>
        /// Calculates the boolean difference of the solids of <see cref="View3DObject"/> instances: every solid of the first set minus the union of the second set; the inputs are not changed.
        /// <para>Operands are converted by <see cref="Polyhedron(View3DObject?, double)"/>. Each result is a new <see cref="View3DObject"/> with a new <see cref="System.Guid"/> and the name, layer, appearance and user text of its operand from the first set.</para>
        /// </summary>
        /// <param name="view3DObjects_1">The solids to subtract from; null entries are skipped. This value can be null.</param>
        /// <param name="view3DObjects_2">The solids to subtract; null entries are skipped. This value can be null.</param>
        /// <param name="tolerance">The distance tolerance used by the boolean operations.</param>
        /// <returns>The resulting objects, or null when either set is null, an operand is not a solid or an operation fails.</returns>
        public static List<View3DObject>? Difference(this IEnumerable<View3DObject>? view3DObjects_1, IEnumerable<View3DObject>? view3DObjects_2, double tolerance = Core.Constants.Tolerance.Distance)
        {
            if (view3DObjects_1 is null || view3DObjects_2 is null)
            {
                return null;
            }

            List<Polyhedron> polyhedrons_2 = [];
            foreach (View3DObject view3DObject in view3DObjects_2)
            {
                if (view3DObject is null)
                {
                    continue;
                }

                Polyhedron? polyhedron = Polyhedron(view3DObject, tolerance);
                if (polyhedron is null)
                {
                    return null;
                }

                polyhedrons_2.Add(polyhedron);
            }

            List<Polyhedron>? polyhedrons_Union = DiGi.Geometry.Spatial.Query.Union(polyhedrons_2, tolerance);
            if (polyhedrons_Union is null)
            {
                return null;
            }

            List<View3DObject> result = [];
            foreach (View3DObject view3DObject in view3DObjects_1)
            {
                if (view3DObject is null)
                {
                    continue;
                }

                Polyhedron? polyhedron = Polyhedron(view3DObject, tolerance);
                if (polyhedron is null)
                {
                    return null;
                }

                List<Polyhedron> polyhedrons_Current = [polyhedron];
                foreach (Polyhedron polyhedron_Union in polyhedrons_Union)
                {
                    List<Polyhedron> polyhedrons_Next = [];
                    foreach (Polyhedron polyhedron_Current in polyhedrons_Current)
                    {
                        List<Polyhedron>? polyhedrons_Difference = DiGi.Geometry.Spatial.Query.Difference<IPolygonalFace3D>(polyhedron_Current, polyhedron_Union, tolerance);
                        if (polyhedrons_Difference is null)
                        {
                            return null;
                        }

                        polyhedrons_Next.AddRange(polyhedrons_Difference);
                    }

                    polyhedrons_Current = polyhedrons_Next;
                }

                foreach (Polyhedron polyhedron_Result in polyhedrons_Current)
                {
                    if (Create.View3DObject(polyhedron_Result, view3DObject.Name, view3DObject.Layer, view3DObject.Appearance, view3DObject.Properties) is View3DObject view3DObject_Result)
                    {
                        result.Add(view3DObject_Result);
                    }
                }
            }

            return result;
        }
    }
}
