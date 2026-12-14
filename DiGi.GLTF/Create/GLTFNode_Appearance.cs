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
        /// Creates one <see cref="Classes.GLTFNode"/> from 3D geometry styled by an optional <see cref="IAppearance"/>, in WORLD coordinates.
        /// <para>Surfaces (<see cref="Mesh3D"/>, <see cref="Polyhedron"/>, <see cref="PolygonalFaceExtrusion"/>, <see cref="IPolygonalFace3D"/>) become the node surface, with edge line sets when the appearance asks for them: <see cref="IFaceAppearance"/> external and internal edges, <see cref="IMeshAppearance"/> boundary and auxiliary edges, <see cref="ISurfaceAppearance.CurveAppearance"/> face edges. Curves (<see cref="ISegmentable3D"/>, closed <see cref="IPolygonal3D"/> included) become an outline line set, plus a point set on their vertices when an <see cref="ICurveAppearance"/> has a point appearance. An infinite <see cref="Line3D"/> becomes a line set of one segment centred on its origin along its direction, <see cref="Constants.Default.Line3DLength"/> long, its opacity multiplied by <see cref="Constants.Default.Line3DOpacity"/>. A <see cref="Point3D"/> becomes a point set. With no appearance, surfaces use <see cref="Constants.Default.SurfaceColor"/> and curves and points <see cref="Constants.Default.CurveColor"/>. The thickness of an <see cref="IPointAppearance"/> is the line thickness or point size in screen pixels.</para>
        /// </summary>
        /// <param name="geometry3D">The <see cref="IGeometry3D"/> in world coordinates. This value can be null.</param>
        /// <param name="appearance">The <see cref="IAppearance"/> styling the geometry. If this value is null, default colours are used.</param>
        /// <param name="name">The display name of the node.</param>
        /// <param name="reference">The unique reference identifying the source object of the node.</param>
        /// <param name="properties">The JSON string with the properties of the source object. This value can be null.</param>
        /// <param name="tolerance">The distance tolerance used during triangulation.</param>
        /// <returns>A <see cref="Classes.GLTFNode"/>, or null when the geometry is null or not supported, or the appearance is not visible.</returns>
        public static GLTFNode? GLTFNode(this IGeometry3D? geometry3D, IAppearance? appearance, string? name, string? reference, string? properties, double tolerance = Core.Constants.Tolerance.Distance)
        {
            if (geometry3D is null || (appearance is not null && !appearance.Visible))
            {
                return null;
            }

            Color color_Surface = new(Constants.Default.SurfaceColor);
            Color color_Curve = new(Constants.Default.CurveColor);

            double opacity = appearance?.Opacity ?? 1;
            double thickness = appearance is IPointAppearance pointAppearance ? pointAppearance.Thickness : double.NaN;

            if (geometry3D is Mesh3D || geometry3D is Polyhedron || geometry3D is PolygonalFaceExtrusion || geometry3D is IPolygonalFace3D)
            {
                Mesh3D? mesh3D = Mesh3D(geometry3D, tolerance);
                if (mesh3D is null)
                {
                    return null;
                }

                List<GLTFLineSet?> gLTFLineSets = [];

                if (appearance is IFaceAppearance faceAppearance && geometry3D is IPolygonalFace3D polygonalFace3D_Face)
                {
                    if (faceAppearance.ExternalEdgeAppearance is ICurveAppearance curveAppearance_External && curveAppearance_External.Visible && polygonalFace3D_Face.ExternalEdge is IPolygonal3D polygonal3D_External)
                    {
                        gLTFLineSets.Add(GLTFLineSet([polygonal3D_External], curveAppearance_External.Color ?? color_Curve, curveAppearance_External.Opacity, curveAppearance_External.Thickness));
                    }

                    if (faceAppearance.InternalEdgeAppearance is ICurveAppearance curveAppearance_Internal && curveAppearance_Internal.Visible && polygonalFace3D_Face.InternalEdges is List<IPolygonal3D> polygonal3Ds_Internal)
                    {
                        gLTFLineSets.Add(GLTFLineSet(polygonal3Ds_Internal, curveAppearance_Internal.Color ?? color_Curve, curveAppearance_Internal.Opacity, curveAppearance_Internal.Thickness));
                    }
                }
                else if (appearance is IMeshAppearance meshAppearance && geometry3D is Mesh3D mesh3D_Source)
                {
                    List<Polyloop>? polyloops = mesh3D_Source.GetBoundaryEdges(out List<Segment3D>? segment3Ds_Auxiliary);

                    if (meshAppearance.BoundaryEdgeAppearance is ICurveAppearance curveAppearance_Boundary && curveAppearance_Boundary.Visible && polyloops is not null)
                    {
                        gLTFLineSets.Add(GLTFLineSet(polyloops, curveAppearance_Boundary.Color ?? color_Curve, curveAppearance_Boundary.Opacity, curveAppearance_Boundary.Thickness));
                    }

                    if (meshAppearance.AuxiliaryEdgeAppearance is ICurveAppearance curveAppearance_Auxiliary && curveAppearance_Auxiliary.Visible && segment3Ds_Auxiliary is not null)
                    {
                        gLTFLineSets.Add(GLTFLineSet(segment3Ds_Auxiliary, curveAppearance_Auxiliary.Color ?? color_Curve, curveAppearance_Auxiliary.Opacity, curveAppearance_Auxiliary.Thickness));
                    }
                }
                else if (appearance is ISurfaceAppearance surfaceAppearance && geometry3D is IPolygonalFace3D polygonalFace3D_Surface)
                {
                    if (surfaceAppearance.CurveAppearance is ICurveAppearance curveAppearance_Surface && curveAppearance_Surface.Visible && polygonalFace3D_Surface.Edges is List<IPolygonal3D> polygonal3Ds_Edges)
                    {
                        gLTFLineSets.Add(GLTFLineSet(polygonal3Ds_Edges, curveAppearance_Surface.Color ?? color_Curve, curveAppearance_Surface.Opacity, curveAppearance_Surface.Thickness));
                    }
                }

                return GLTFNode(mesh3D, gLTFLineSets, null, name, reference, appearance?.Color ?? color_Surface, opacity, properties);
            }

            if (geometry3D is ISegmentable3D segmentable3D)
            {
                Color color = appearance?.Color ?? color_Curve;

                GLTFLineSet? gLTFLineSet = GLTFLineSet([segmentable3D], color, opacity, thickness);
                if (gLTFLineSet is null)
                {
                    return null;
                }

                GLTFPointSet? gLTFPointSet = null;
                if (appearance is ICurveAppearance curveAppearance && curveAppearance.PointAppearance is IPointAppearance pointAppearance_Vertex)
                {
                    gLTFPointSet = GLTFPointSet(segmentable3D.GetPoints(), pointAppearance_Vertex);
                }

                return GLTFNode(null, [gLTFLineSet], [gLTFPointSet], name, reference, color, opacity, properties);
            }

            if (geometry3D is Line3D line3D)
            {
                Point3D? origin = line3D.Origin;
                Vector3D? direction = line3D.Direction;
                if (origin is null || direction is null || double.IsNaN(direction.Length) || direction.Length <= 0)
                {
                    return null;
                }

                Vector3D? vector3D = direction.Unit * (Constants.Default.Line3DLength / 2);
                Point3D? point3D_Start = origin - vector3D;
                Point3D? point3D_End = origin + vector3D;
                if (point3D_Start is null || point3D_End is null)
                {
                    return null;
                }

                Color color = appearance?.Color ?? color_Curve;
                double opacity_Line3D = opacity * Constants.Default.Line3DOpacity;

                GLTFLineSet? gLTFLineSet = GLTFLineSet([new Segment3D(point3D_Start, point3D_End)], color, opacity_Line3D, thickness);
                if (gLTFLineSet is null)
                {
                    return null;
                }

                return GLTFNode(null, [gLTFLineSet], null, name, reference, color, opacity_Line3D, properties);
            }

            if (geometry3D is Point3D point3D)
            {
                Color color = appearance?.Color ?? color_Curve;

                return GLTFNode(null, null, [GLTFPointSet([point3D], color, opacity, thickness)], name, reference, color, opacity, properties);
            }

            return null;
        }
    }
}
