using DiGi.Geometry.Spatial.Classes;
using DiGi.GLTF.Classes;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Query
    {
        /// <summary>
        /// Calculates the boolean intersection of the solids of <see cref="View3DObject"/> instances; the inputs are not changed.
        /// <para>Operands are converted by <see cref="Polyhedron(View3DObject?, double)"/>. Without a second set, the solids of the first set are intersected in sequence and the results take the attributes of the first operand. With a second set, every solid of the first set is intersected with the union of the second set and its results take its own attributes. Each result is a new <see cref="View3DObject"/> with a new <see cref="System.Guid"/> and the name, layer, appearance and user text of its operand.</para>
        /// </summary>
        /// <param name="view3DObjects_1">The first set of operands; null entries are skipped. This value can be null.</param>
        /// <param name="view3DObjects_2">The second set of operands; null intersects the first set in sequence.</param>
        /// <param name="tolerance">The distance tolerance used by the boolean operations.</param>
        /// <returns>The resulting objects, empty when the solids do not overlap, or null when the first set is null, an operand is not a solid or an operation fails.</returns>
        public static List<View3DObject>? Intersection(this IEnumerable<View3DObject>? view3DObjects_1, IEnumerable<View3DObject>? view3DObjects_2, double tolerance = Core.Constants.Tolerance.Distance)
        {
            if (view3DObjects_1 is null)
            {
                return null;
            }

            List<View3DObject> view3DObjects_Operands = [];
            List<Polyhedron> polyhedrons_1 = [];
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

                view3DObjects_Operands.Add(view3DObject);
                polyhedrons_1.Add(polyhedron);
            }

            List<View3DObject> result = [];
            if (polyhedrons_1.Count == 0)
            {
                return result;
            }

            if (view3DObjects_2 is null)
            {
                List<Polyhedron> polyhedrons_Current = [polyhedrons_1[0]];
                for (int i = 1; i < polyhedrons_1.Count && polyhedrons_Current.Count != 0; i++)
                {
                    List<Polyhedron> polyhedrons_Next = [];
                    foreach (Polyhedron polyhedron_Current in polyhedrons_Current)
                    {
                        List<Polyhedron>? polyhedrons_Intersection = DiGi.Geometry.Spatial.Query.Intersection(polyhedron_Current, polyhedrons_1[i], tolerance);
                        if (polyhedrons_Intersection is null)
                        {
                            return null;
                        }

                        polyhedrons_Next.AddRange(polyhedrons_Intersection);
                    }

                    polyhedrons_Current = polyhedrons_Next;
                }

                View3DObject view3DObject_First = view3DObjects_Operands[0];
                foreach (Polyhedron polyhedron_Result in polyhedrons_Current)
                {
                    if (Create.View3DObject(polyhedron_Result, view3DObject_First.Name, view3DObject_First.Layer, view3DObject_First.Appearance, view3DObject_First.Properties) is View3DObject view3DObject_Result)
                    {
                        result.Add(view3DObject_Result);
                    }
                }

                return result;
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

            for (int i = 0; i < polyhedrons_1.Count; i++)
            {
                View3DObject view3DObject_Operand = view3DObjects_Operands[i];
                foreach (Polyhedron polyhedron_Union in polyhedrons_Union)
                {
                    List<Polyhedron>? polyhedrons_Intersection = DiGi.Geometry.Spatial.Query.Intersection(polyhedrons_1[i], polyhedron_Union, tolerance);
                    if (polyhedrons_Intersection is null)
                    {
                        return null;
                    }

                    foreach (Polyhedron polyhedron_Result in polyhedrons_Intersection)
                    {
                        if (Create.View3DObject(polyhedron_Result, view3DObject_Operand.Name, view3DObject_Operand.Layer, view3DObject_Operand.Appearance, view3DObject_Operand.Properties) is View3DObject view3DObject_Result)
                        {
                            result.Add(view3DObject_Result);
                        }
                    }
                }
            }

            return result;
        }
    }
}
