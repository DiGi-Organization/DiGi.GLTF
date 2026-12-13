using DiGi.Geometry.Spatial.Classes;
using DiGi.Geometry.Spatial.Interfaces;
using DiGi.GLTF.Classes;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Query
    {
        /// <summary>
        /// Returns a transformed copy of 3D geometry; the input is not changed.
        /// <para><see cref="Point3D"/>, <see cref="Segment3D"/>, <see cref="Line3D"/> and <see cref="Mesh3D"/> are transformed directly; <see cref="Triangle3D"/> and <see cref="Polyline3D"/> through their points. A <see cref="Plane"/> is rebuilt from its transformed origin and axes, and <see cref="Polygon3D"/>, <see cref="Rectangle3D"/> and <see cref="PolygonalFace3D"/> keep their 2D geometry on the transformed plane, which is exact for rigid transforms (move, rotate). A <see cref="PolygonalFaceExtrusion"/> transforms its surface and vector, a <see cref="Polyhedron"/> each face.</para>
        /// </summary>
        /// <param name="geometry3D">The <see cref="IGeometry3D"/> to transform. This value can be null.</param>
        /// <param name="transform3D">The <see cref="ITransform3D"/> to apply, such as <c>Geometry.Spatial.Create.Transform3D.Translation</c> or <c>Rotation</c>. This value can be null.</param>
        /// <returns>The transformed copy, or null when either argument is null or the geometry type cannot be transformed.</returns>
        public static IGeometry3D? Transform(this IGeometry3D? geometry3D, ITransform3D? transform3D)
        {
            if (transform3D is null || Core.Query.Clone(geometry3D) is not IGeometry3D geometry3D_Clone)
            {
                return null;
            }

            switch (geometry3D_Clone)
            {
                case Point3D point3D:
                    return point3D.Transform(transform3D) ? point3D : null;

                case Segment3D segment3D:
                    return segment3D.Transform(transform3D) ? segment3D : null;

                case Line3D line3D:
                    return line3D.Transform(transform3D) ? line3D : null;

                case Mesh3D mesh3D:
                    return mesh3D.Transform(transform3D) ? mesh3D : null;

                case Plane plane:
                    Point3D? origin = plane.Origin;
                    Vector3D? axisX = plane.AxisX;
                    Vector3D? axisY = plane.AxisY;
                    if (origin is null || axisX is null || axisY is null || !origin.Transform(transform3D) || !axisX.Transform(transform3D) || !axisY.Transform(transform3D))
                    {
                        return null;
                    }

                    return new Plane(origin, axisX, axisY);

                case Triangle3D triangle3D:
                    List<Point3D>? point3Ds_Triangle = Transform(triangle3D.GetPoints(), transform3D);
                    return point3Ds_Triangle is null || point3Ds_Triangle.Count != 3 ? null : new Triangle3D(point3Ds_Triangle[0], point3Ds_Triangle[1], point3Ds_Triangle[2]);

                case Polyline3D polyline3D:
                    List<Point3D>? point3Ds_Polyline = Transform(polyline3D.GetPoints(), transform3D);
                    return point3Ds_Polyline is null ? null : new Polyline3D(point3Ds_Polyline);

                case Polygon3D polygon3D:
                    return Transform(polygon3D.Plane, transform3D) is Plane plane_Polygon ? new Polygon3D(plane_Polygon, polygon3D.Geometry2D) : null;

                case Rectangle3D rectangle3D:
                    return Transform(rectangle3D.Plane, transform3D) is Plane plane_Rectangle ? new Rectangle3D(plane_Rectangle, rectangle3D.Geometry2D) : null;

                case PolygonalFace3D polygonalFace3D:
                    return Transform(polygonalFace3D.Plane, transform3D) is Plane plane_Face ? new PolygonalFace3D(plane_Face, polygonalFace3D.Geometry2D) : null;

                case PolygonalFaceExtrusion polygonalFaceExtrusion:
                    Vector3D? vector3D = polygonalFaceExtrusion.Vector;
                    if (vector3D is null || !vector3D.Transform(transform3D) || Transform(polygonalFaceExtrusion.Surface, transform3D) is not IPolygonalFace3D polygonalFace3D_Surface)
                    {
                        return null;
                    }

                    return new PolygonalFaceExtrusion(polygonalFace3D_Surface, vector3D);

                case Polyhedron polyhedron:
                    List<IPolygonalFace3D>? polygonalFace3Ds = polyhedron.PolygonalFaces;
                    if (polygonalFace3Ds is null)
                    {
                        return null;
                    }

                    List<IPolygonalFace3D> polygonalFace3Ds_Transformed = [];
                    foreach (IPolygonalFace3D polygonalFace3D_Polyhedron in polygonalFace3Ds)
                    {
                        IPolygonalFace3D? polygonalFace3D_Concrete = DiGi.Geometry.Spatial.Create.PolygonalFace3D(polygonalFace3D_Polyhedron);
                        if (Transform(polygonalFace3D_Concrete, transform3D) is not IPolygonalFace3D polygonalFace3D_Transformed)
                        {
                            return null;
                        }

                        polygonalFace3Ds_Transformed.Add(polygonalFace3D_Transformed);
                    }

                    return DiGi.Geometry.Spatial.Create.Polyhedron(polygonalFace3Ds_Transformed);

                default:
                    return null;
            }
        }

        /// <summary>
        /// Returns transformed copies of points; the input is not changed.
        /// </summary>
        /// <param name="point3Ds">The <see cref="Point3D"/> instances to transform; null entries are skipped. This value can be null.</param>
        /// <param name="transform3D">The <see cref="ITransform3D"/> to apply. This value can be null.</param>
        /// <returns>The transformed copies, or null when either argument is null or a point cannot be transformed.</returns>
        public static List<Point3D>? Transform(this IEnumerable<Point3D>? point3Ds, ITransform3D? transform3D)
        {
            if (point3Ds is null || transform3D is null)
            {
                return null;
            }

            List<Point3D> result = [];
            foreach (Point3D point3D in point3Ds)
            {
                if (point3D is null)
                {
                    continue;
                }

                Point3D point3D_Transformed = new(point3D);
                if (!point3D_Transformed.Transform(transform3D))
                {
                    return null;
                }

                result.Add(point3D_Transformed);
            }

            return result;
        }

        /// <summary>
        /// Returns a copy of a <see cref="View3DObject"/> with transformed geometry; its <see cref="Core.Classes.GuidObject.Guid"/>, name, layer, appearance and user text are kept and the input is not changed.
        /// <para>The geometry is transformed by <see cref="Transform(IGeometry3D?, ITransform3D?)"/>.</para>
        /// </summary>
        /// <param name="view3DObject">The <see cref="View3DObject"/> to transform. This value can be null.</param>
        /// <param name="transform3D">The <see cref="ITransform3D"/> to apply. This value can be null.</param>
        /// <returns>The transformed copy, or null when either argument is null or the geometry cannot be transformed.</returns>
        public static View3DObject? Transform(this View3DObject? view3DObject, ITransform3D? transform3D)
        {
            if (view3DObject is null || Transform(view3DObject.Geometry, transform3D) is not IGeometry3D geometry3D)
            {
                return null;
            }

            return new View3DObject(view3DObject.Guid, geometry3D, view3DObject.Name, view3DObject.Layer, view3DObject.Appearance, view3DObject.Properties);
        }
    }
}
