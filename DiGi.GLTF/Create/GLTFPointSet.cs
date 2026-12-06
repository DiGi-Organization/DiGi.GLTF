using DiGi.Core.Classes;
using DiGi.Geometry.Spatial.Classes;
using DiGi.GLTF.Classes;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Creates a <see cref="Classes.GLTFPointSet"/> from the specified points.
        /// </summary>
        /// <param name="point3Ds">The <see cref="Point3D"/> instances of the set. This value can be null.</param>
        /// <param name="color">The <see cref="Color"/> of the points. If this value is null, the colour of the node is used.</param>
        /// <param name="opacity">The opacity of the points where 1 is fully opaque and 0 is fully transparent.</param>
        /// <param name="size">The point size in screen pixels; <see cref="double.NaN"/> or a value less than or equal to 0 means the viewer default.</param>
        /// <returns>A <see cref="Classes.GLTFPointSet"/>, or null when there are no points.</returns>
        public static GLTFPointSet? GLTFPointSet(this IEnumerable<Point3D>? point3Ds, Color? color, double opacity, double size)
        {
            if (point3Ds is null)
            {
                return null;
            }

            List<Point3D> point3Ds_Temp = [];
            foreach (Point3D point3D in point3Ds)
            {
                if (point3D is not null)
                {
                    point3Ds_Temp.Add(new Point3D(point3D));
                }
            }

            if (point3Ds_Temp.Count == 0)
            {
                return null;
            }

            return new GLTFPointSet(true, point3Ds_Temp, Core.Query.Clone(color), opacity, size);
        }
    }
}
