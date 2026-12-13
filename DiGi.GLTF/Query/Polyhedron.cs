using DiGi.Geometry.Spatial.Classes;
using DiGi.Geometry.Spatial.Interfaces;
using DiGi.GLTF.Classes;

namespace DiGi.GLTF
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the closed solid of a <see cref="View3DObject"/> as a <see cref="Geometry.Spatial.Classes.Polyhedron"/>, the operand of the boolean operations.
        /// <para>A <see cref="Geometry.Spatial.Classes.Polyhedron"/> is returned as a copy, a <see cref="PolygonalFaceExtrusion"/> and any other <see cref="IPolyhedron"/> are converted; anything else is not a solid.</para>
        /// </summary>
        /// <param name="view3DObject">The <see cref="View3DObject"/>. This value can be null.</param>
        /// <param name="tolerance">The distance tolerance used by the conversion.</param>
        /// <returns>The <see cref="Geometry.Spatial.Classes.Polyhedron"/>, or null when the object is null or its geometry is not a solid.</returns>
        public static Polyhedron? Polyhedron(this View3DObject? view3DObject, double tolerance = Core.Constants.Tolerance.Distance)
        {
            return view3DObject?.Geometry switch
            {
                Polyhedron polyhedron => polyhedron,
                PolygonalFaceExtrusion polygonalFaceExtrusion => DiGi.Geometry.Spatial.Create.Polyhedron(polygonalFaceExtrusion, tolerance),
                IPolyhedron polyhedron_Interface => DiGi.Geometry.Spatial.Create.Polyhedron(polyhedron_Interface),
                _ => null,
            };
        }
    }
}
