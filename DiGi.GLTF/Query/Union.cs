using DiGi.Geometry.Spatial.Classes;
using DiGi.GLTF.Classes;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Query
    {
        /// <summary>
        /// Calculates the boolean union of the solids of <see cref="View3DObject"/> instances; the inputs are not changed.
        /// <para>Each operand is converted by <see cref="Polyhedron(View3DObject?, double)"/> and the solids are united by <c>Geometry.Spatial.Query.Union</c>. Every resulting solid becomes a new <see cref="View3DObject"/> with a new <see cref="System.Guid"/> and the name, layer, appearance and user text of the first operand.</para>
        /// </summary>
        /// <param name="view3DObjects">The operands; null entries are skipped. This value can be null.</param>
        /// <param name="tolerance">The distance tolerance used by the boolean operation.</param>
        /// <returns>The resulting objects (empty for no operands), or null when the input is null, an operand is not a solid or the operation fails.</returns>
        public static List<View3DObject>? Union(this IEnumerable<View3DObject>? view3DObjects, double tolerance = Core.Constants.Tolerance.Distance)
        {
            if (view3DObjects is null)
            {
                return null;
            }

            View3DObject? view3DObject_First = null;
            List<Polyhedron> polyhedrons = [];
            foreach (View3DObject view3DObject in view3DObjects)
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

                view3DObject_First ??= view3DObject;
                polyhedrons.Add(polyhedron);
            }

            if (view3DObject_First is null)
            {
                return [];
            }

            List<Polyhedron>? polyhedrons_Union = DiGi.Geometry.Spatial.Query.Union(polyhedrons, tolerance);
            if (polyhedrons_Union is null)
            {
                return null;
            }

            List<View3DObject> result = [];
            foreach (Polyhedron polyhedron_Union in polyhedrons_Union)
            {
                if (Create.View3DObject(polyhedron_Union, view3DObject_First.Name, view3DObject_First.Layer, view3DObject_First.Appearance, view3DObject_First.Properties) is View3DObject view3DObject_Result)
                {
                    result.Add(view3DObject_Result);
                }
            }

            return result;
        }
    }
}
