using DiGi.Geometry.Spatial.Classes;
using DiGi.Geometry.Visual.Core.Interfaces;
using DiGi.GLTF.Classes;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Creates a <see cref="Classes.GLTFPointSet"/> from the specified points styled by an <see cref="IPointAppearance"/>: its Color, Opacity and Thickness (the point size).
        /// </summary>
        /// <param name="point3Ds">The <see cref="Point3D"/> instances of the set. This value can be null.</param>
        /// <param name="pointAppearance">The <see cref="IPointAppearance"/> of the points. If this value is null, the node colour, full opacity and the viewer default size are used.</param>
        /// <returns>A <see cref="Classes.GLTFPointSet"/>, or null when there are no points or the appearance is not visible.</returns>
        public static GLTFPointSet? GLTFPointSet(this IEnumerable<Point3D>? point3Ds, IPointAppearance? pointAppearance)
        {
            if (pointAppearance is null)
            {
                return GLTFPointSet(point3Ds, null, 1, double.NaN);
            }

            if (!pointAppearance.Visible)
            {
                return null;
            }

            return GLTFPointSet(point3Ds, pointAppearance.Color, pointAppearance.Opacity, pointAppearance.Thickness);
        }
    }
}
