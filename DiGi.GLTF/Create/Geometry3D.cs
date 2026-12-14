using DiGi.Geometry.Planar.Classes;
using DiGi.Geometry.Spatial.Classes;
using DiGi.Geometry.Spatial.Interfaces;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the 3D geometry of one Create tool of the 3D view; the single factory behind every Create tool.
        /// <para>The inputs each type reads are listed on the constants of <see cref="Constants.Geometry3DType"/>: <see cref="Constants.Geometry3DType.Point3D"/> one point; <see cref="Constants.Geometry3DType.Segment3D"/> two points; <see cref="Constants.Geometry3DType.Segment3DFromMidpoint"/> the midpoint and the end point; <see cref="Constants.Geometry3DType.Line3D"/> an origin point and <paramref name="vector3D"/>, or two points; <see cref="Constants.Geometry3DType.Polyline3D"/> at least two points; <see cref="Constants.Geometry3DType.Polygon3D"/> at least three coplanar, non-collinear points; <see cref="Constants.Geometry3DType.Rectangle3D"/> and <see cref="Constants.Geometry3DType.PolygonalFace3DRectangle"/> <paramref name="plane"/> and two opposite corners (projected onto the plane); <see cref="Constants.Geometry3DType.Triangle3D"/> three non-collinear points; <see cref="Constants.Geometry3DType.Plane"/> the first of: a planar <paramref name="source"/>, three non-collinear points (the origin, a point on the X axis and a point on the positive Y side), one point and <paramref name="vector3D"/> as the normal, <paramref name="plane"/> moved to the first point when one is given; <see cref="Constants.Geometry3DType.PolygonalFace3D"/> a closed planar <paramref name="source"/>, or at least three points (projected onto <paramref name="plane"/> when it is given, otherwise coplanar); <see cref="Constants.Geometry3DType.PolygonalFaceExtrusion"/> a polygonal face or closed planar polygon <paramref name="source"/> and <paramref name="vector3D"/>; <see cref="Constants.Geometry3DType.Box"/> <paramref name="plane"/>, two opposite corners and the component of <paramref name="vector3D"/> along the plane normal as the height.</para>
        /// </summary>
        /// <param name="type">The type to create, one of the <see cref="Constants.Geometry3DType"/> names (case-sensitive).</param>
        /// <param name="point3Ds">The picked points in world coordinates; null entries are skipped. This value can be null.</param>
        /// <param name="plane">The work <see cref="Plane"/> for the types drawn on a plane. This value can be null.</param>
        /// <param name="vector3D">The direction, normal or extrusion <see cref="Vector3D"/>. This value can be null.</param>
        /// <param name="source">The existing geometry the new one is made from. This value can be null.</param>
        /// <param name="tolerance">The distance tolerance used to reject degenerate input.</param>
        /// <returns>The new <see cref="IGeometry3D"/>, or null when the type is unknown or the input is missing or degenerate (coincident, collinear or non-coplanar points, a zero vector).</returns>
        public static IGeometry3D? Geometry3D(string? type, IEnumerable<Point3D>? point3Ds, Plane? plane, Vector3D? vector3D, IGeometry3D? source, double tolerance = Core.Constants.Tolerance.Distance)
        {
            if (type is null)
            {
                return null;
            }

            List<Point3D> point3Ds_Temp = [];
            if (point3Ds is not null)
            {
                foreach (Point3D point3D in point3Ds)
                {
                    if (point3D is not null)
                    {
                        point3Ds_Temp.Add(point3D);
                    }
                }
            }

            bool vectorValid = vector3D is not null && vector3D.Length > tolerance;

            switch (type)
            {
                case Constants.Geometry3DType.Point3D:
                    return point3Ds_Temp.Count < 1 ? null : new Point3D(point3Ds_Temp[0]);

                case Constants.Geometry3DType.Segment3D:
                    if (point3Ds_Temp.Count < 2 || point3Ds_Temp[0].Distance(point3Ds_Temp[1]) <= tolerance)
                    {
                        return null;
                    }

                    return new Segment3D(point3Ds_Temp[0], point3Ds_Temp[1]);

                case Constants.Geometry3DType.Segment3DFromMidpoint:
                    if (point3Ds_Temp.Count < 2 || point3Ds_Temp[0].Distance(point3Ds_Temp[1]) <= tolerance)
                    {
                        return null;
                    }

                    return new Segment3D(point3Ds_Temp[0] - (point3Ds_Temp[1] - point3Ds_Temp[0]), point3Ds_Temp[1]);

                case Constants.Geometry3DType.Line3D:
                    if (point3Ds_Temp.Count >= 1 && vectorValid)
                    {
                        return new Line3D(point3Ds_Temp[0], vector3D);
                    }

                    if (point3Ds_Temp.Count >= 2 && point3Ds_Temp[0].Distance(point3Ds_Temp[1]) > tolerance)
                    {
                        return new Line3D(point3Ds_Temp[0], point3Ds_Temp[1]);
                    }

                    return null;

                case Constants.Geometry3DType.Polyline3D:
                    if (point3Ds_Temp.Count < 2 || (point3Ds_Temp.Count == 2 && point3Ds_Temp[0].Distance(point3Ds_Temp[1]) <= tolerance))
                    {
                        return null;
                    }

                    return new Polyline3D(point3Ds_Temp);

                case Constants.Geometry3DType.Polygon3D:
                    if (point3Ds_Temp.Count < 3 || Geometry.Spatial.Query.Collinear(point3Ds_Temp, tolerance) || !Geometry.Spatial.Query.Coplanar(point3Ds_Temp, tolerance))
                    {
                        return null;
                    }

                    return Geometry.Spatial.Create.Polygon3D(point3Ds_Temp, tolerance);

                case Constants.Geometry3DType.Rectangle3D:
                case Constants.Geometry3DType.PolygonalFace3DRectangle:
                case Constants.Geometry3DType.Box:
                    if (plane is null || point3Ds_Temp.Count < 2)
                    {
                        return null;
                    }

                    Point2D? point2D_1 = Geometry.Spatial.Query.Convert(plane, point3Ds_Temp[0]);
                    Point2D? point2D_2 = Geometry.Spatial.Query.Convert(plane, point3Ds_Temp[1]);
                    if (point2D_1 is null || point2D_2 is null)
                    {
                        return null;
                    }

                    BoundingBox2D boundingBox2D = new(point2D_1, point2D_2);
                    if (boundingBox2D.Width <= tolerance || boundingBox2D.Height <= tolerance)
                    {
                        return null;
                    }

                    Rectangle3D? rectangle3D = Geometry.Spatial.Query.Convert(plane, boundingBox2D);
                    if (rectangle3D is null || type == Constants.Geometry3DType.Rectangle3D)
                    {
                        return rectangle3D;
                    }

                    PolygonalFace3D polygonalFace3D_Rectangle = new(rectangle3D);
                    if (type == Constants.Geometry3DType.PolygonalFace3DRectangle)
                    {
                        return polygonalFace3D_Rectangle;
                    }

                    Vector3D? normal = plane.Normal;
                    if (normal is null || vector3D is null)
                    {
                        return null;
                    }

                    double height = vector3D.DotProduct(normal);
                    if (System.Math.Abs(height) <= tolerance)
                    {
                        return null;
                    }

                    return new PolygonalFaceExtrusion(polygonalFace3D_Rectangle, normal * height);

                case Constants.Geometry3DType.Triangle3D:
                    if (point3Ds_Temp.Count < 3 || Geometry.Spatial.Query.Collinear([point3Ds_Temp[0], point3Ds_Temp[1], point3Ds_Temp[2]], tolerance))
                    {
                        return null;
                    }

                    return new Triangle3D(point3Ds_Temp[0], point3Ds_Temp[1], point3Ds_Temp[2]);

                case Constants.Geometry3DType.Plane:
                    if (source is Plane plane_Source)
                    {
                        return new Plane(plane_Source);
                    }

                    if (source is IPlanar planar)
                    {
                        return planar.Plane;
                    }

                    if (point3Ds_Temp.Count >= 3)
                    {
                        if (Geometry.Spatial.Query.Collinear([point3Ds_Temp[0], point3Ds_Temp[1], point3Ds_Temp[2]], tolerance))
                        {
                            return null;
                        }

                        Vector3D? axisX = (point3Ds_Temp[1] - point3Ds_Temp[0])?.Unit;
                        Vector3D? vector3D_InPlane = point3Ds_Temp[2] - point3Ds_Temp[0];
                        if (axisX is null || vector3D_InPlane is null)
                        {
                            return null;
                        }

                        Vector3D? axisY = vector3D_InPlane - (axisX * vector3D_InPlane.DotProduct(axisX));
                        if (axisY is null || axisY.Length <= tolerance)
                        {
                            return null;
                        }

                        return new Plane(point3Ds_Temp[0], axisX, axisY);
                    }

                    if (point3Ds_Temp.Count >= 1 && vectorValid)
                    {
                        return new Plane(point3Ds_Temp[0], vector3D);
                    }

                    if (plane is null)
                    {
                        return null;
                    }

                    return point3Ds_Temp.Count >= 1 ? new Plane(plane, point3Ds_Temp[0]) : new Plane(plane);

                case Constants.Geometry3DType.PolygonalFace3D:
                    if (source is IPolygonalFace3D polygonalFace3D_Source)
                    {
                        return Geometry.Spatial.Create.PolygonalFace3D(polygonalFace3D_Source);
                    }

                    if (source is IPolygonal3D polygonal3D_Source)
                    {
                        return Geometry.Spatial.Create.PolygonalFace3D(polygonal3D_Source, null, tolerance);
                    }

                    if (point3Ds_Temp.Count < 3 || Geometry.Spatial.Query.Collinear(point3Ds_Temp, tolerance))
                    {
                        return null;
                    }

                    if (plane is not null)
                    {
                        List<Point2D> point2Ds = [];
                        foreach (Point3D point3D in point3Ds_Temp)
                        {
                            Point2D? point2D = Geometry.Spatial.Query.Convert(plane, point3D);
                            if (point2D is null)
                            {
                                return null;
                            }

                            point2Ds.Add(point2D);
                        }

                        return Geometry.Spatial.Create.PolygonalFace3D(plane, [.. point2Ds]);
                    }

                    if (!Geometry.Spatial.Query.Coplanar(point3Ds_Temp, tolerance))
                    {
                        return null;
                    }

                    Polygon3D? polygon3D = Geometry.Spatial.Create.Polygon3D(point3Ds_Temp, tolerance);
                    return polygon3D is null ? null : new PolygonalFace3D(polygon3D);

                case Constants.Geometry3DType.PolygonalFaceExtrusion:
                    if (!vectorValid)
                    {
                        return null;
                    }

                    IPolygonalFace3D? polygonalFace3D_Extrusion = source as IPolygonalFace3D;
                    if (polygonalFace3D_Extrusion is null && source is IPolygonal3D polygonal3D_Extrusion)
                    {
                        polygonalFace3D_Extrusion = Geometry.Spatial.Create.PolygonalFace3D(polygonal3D_Extrusion, null, tolerance);
                    }

                    return polygonalFace3D_Extrusion is null ? null : new PolygonalFaceExtrusion(polygonalFace3D_Extrusion, vector3D);

                default:
                    return null;
            }
        }
    }
}
