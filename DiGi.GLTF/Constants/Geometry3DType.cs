namespace DiGi.GLTF.Constants
{
    /// <summary>
    /// The type names accepted by <see cref="Create.Geometry3D(string?, System.Collections.Generic.IEnumerable{Geometry.Spatial.Classes.Point3D}?, Geometry.Spatial.Classes.Plane?, Geometry.Spatial.Classes.Vector3D?, Geometry.Spatial.Interfaces.IGeometry3D?, double)"/>, one per Create tool of the 3D view. Names are case-sensitive.
    /// </summary>
    public static class Geometry3DType
    {
        /// <summary>
        /// A <see cref="Geometry.Spatial.Classes.Point3D"/> from one point.
        /// </summary>
        public const string Point3D = "Point3D";

        /// <summary>
        /// A <see cref="Geometry.Spatial.Classes.Segment3D"/> from its start and end points.
        /// </summary>
        public const string Segment3D = "Segment3D";

        /// <summary>
        /// A <see cref="Geometry.Spatial.Classes.Segment3D"/> from its midpoint and end point; the start point is the end point mirrored about the midpoint.
        /// </summary>
        public const string Segment3DFromMidpoint = "Segment3DFromMidpoint";

        /// <summary>
        /// A <see cref="Geometry.Spatial.Classes.Line3D"/> from an origin point and a direction vector, or through two points.
        /// </summary>
        public const string Line3D = "Line3D";

        /// <summary>
        /// An open <see cref="Geometry.Spatial.Classes.Polyline3D"/> through at least two points.
        /// </summary>
        public const string Polyline3D = "Polyline3D";

        /// <summary>
        /// A closed <see cref="Geometry.Spatial.Classes.Polygon3D"/> through at least three coplanar, non-collinear points.
        /// </summary>
        public const string Polygon3D = "Polygon3D";

        /// <summary>
        /// A <see cref="Geometry.Spatial.Classes.Rectangle3D"/> on a plane from two opposite corners.
        /// </summary>
        public const string Rectangle3D = "Rectangle3D";

        /// <summary>
        /// A <see cref="Geometry.Spatial.Classes.Triangle3D"/> from three non-collinear points.
        /// </summary>
        public const string Triangle3D = "Triangle3D";

        /// <summary>
        /// A <see cref="Geometry.Spatial.Classes.Plane"/> from a planar object, three points (origin, point on X, point on the positive Y side), an origin point and a normal vector, or a plane moved to an origin point.
        /// </summary>
        public const string Plane = "Plane";

        /// <summary>
        /// A <see cref="Geometry.Spatial.Classes.PolygonalFace3D"/> from a closed planar polygon or from at least three points.
        /// </summary>
        public const string PolygonalFace3D = "PolygonalFace3D";

        /// <summary>
        /// A rectangular <see cref="Geometry.Spatial.Classes.PolygonalFace3D"/> on a plane from two opposite corners.
        /// </summary>
        public const string PolygonalFace3DRectangle = "PolygonalFace3DRectangle";

        /// <summary>
        /// A <see cref="Geometry.Spatial.Classes.PolygonalFaceExtrusion"/> of a polygonal face or closed planar polygon along a vector.
        /// </summary>
        public const string PolygonalFaceExtrusion = "PolygonalFaceExtrusion";

        /// <summary>
        /// A box as a <see cref="Geometry.Spatial.Classes.PolygonalFaceExtrusion"/>: a rectangle on a plane from two opposite corners, extruded along the plane normal by the component of a vector along that normal.
        /// </summary>
        public const string Box = "Box";
    }
}
