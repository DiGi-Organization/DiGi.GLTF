using DiGi.Core;
using DiGi.Core.Classes;
using DiGi.Core.Interfaces;
using DiGi.Geometry.Spatial.Classes;
using DiGi.Geometry.Spatial.Interfaces;
using DiGi.GLTF.Classes;
using DiGi.GLTF.Enums;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Creates a <see cref="Classes.GLTFScene"/> from the specified <see cref="Classes.GLTFNode"/> instances by translating all geometry to a local origin (0, 0, 0).
        /// <para>The reference point removed from the geometry is calculated from the combined bounding box (its centroid in X and Y, its minimum in Z) and stored in <see cref="GLTFScene.ReferencePoint"/> so the original world coordinates can be restored. This avoids floating-point precision issues in WebGL rendering of large GIS coordinates.</para>
        /// </summary>
        /// <param name="gLTFNodes">The <see cref="Classes.GLTFNode"/> instances holding geometry in world coordinates. This value can be null.</param>
        /// <param name="name">The display name of the scene.</param>
        /// <param name="gLTFLights">The <see cref="GLTFLight"/> configuration of the scene. If this value is null, default lighting (ambient light and directional sun light) is created.</param>
        /// <param name="gLTFCamera">The <see cref="GLTFCamera"/> of the scene. If this value is null, a default automatically framing camera is created.</param>
        /// <param name="referencePointOverride">When non-null, the <see cref="Point3D"/> whose X, Y and Z replace the computed <see cref="GLTFScene.ReferencePoint"/>.</param>
        /// <returns>A <see cref="Classes.GLTFScene"/> with geometry translated to the local origin, or null if <paramref name="gLTFNodes"/> is null.</returns>
        public static GLTFScene? GLTFScene(this IEnumerable<GLTFNode>? gLTFNodes, string? name = null, IEnumerable<GLTFLight>? gLTFLights = null, GLTFCamera? gLTFCamera = null, Point3D? referencePointOverride = null)
        {
            if (gLTFNodes is null)
            {
                return null;
            }

            // Performance path for large scenes: direct accessors and adopting constructors are used
            // throughout to avoid the reflection-based deep clones of the serialization pattern.
            List<GLTFNode> gLTFNodes_Temp = [];
            BoundingBox3D? boundingBox3D = null;

            foreach (GLTFNode gLTFNode in gLTFNodes)
            {
                if (gLTFNode is null)
                {
                    continue;
                }

                gLTFNodes_Temp.Add(gLTFNode);

                BoundingBox3D? boundingBox3D_Temp = Query.BoundingBox3D(gLTFNode);
                if (boundingBox3D_Temp is null)
                {
                    continue;
                }

                if (boundingBox3D is null)
                {
                    boundingBox3D = boundingBox3D_Temp;
                }
                else
                {
                    boundingBox3D.Add(boundingBox3D_Temp);
                }
            }

            Point3D? referencePoint = null;
            if (boundingBox3D is not null && boundingBox3D.GetCentroid() is Point3D centroid)
            {
                referencePoint = new Point3D(centroid.X, centroid.Y, boundingBox3D.Min.Z);
            }

            if (referencePointOverride is not null)
            {
                referencePoint = new Point3D(referencePointOverride.X, referencePointOverride.Y, referencePointOverride.Z);
            }

            List<GLTFNode> gLTFNodes_Result = [];
            if (referencePoint is null)
            {
                gLTFNodes_Result.AddRange(gLTFNodes_Temp);
            }
            else
            {
                Vector3D vector3D = new(-referencePoint.X, -referencePoint.Y, -referencePoint.Z);
                foreach (GLTFNode gLTFNode in gLTFNodes_Temp)
                {
                    Mesh3D? mesh3D = gLTFNode.Mesh3D_Direct is null ? null : new Mesh3D(gLTFNode.Mesh3D_Direct);
                    if (mesh3D is not null)
                    {
                        mesh3D.Move(vector3D);
                    }

                    List<GLTFLineSet>? gLTFLineSets = null;
                    if (gLTFNode.LineSets_Direct is List<GLTFLineSet> gLTFLineSets_Node)
                    {
                        gLTFLineSets = new(gLTFLineSets_Node.Count);
                        foreach (GLTFLineSet gLTFLineSet in gLTFLineSets_Node)
                        {
                            List<Segment3D>? segment3Ds = null;
                            if (gLTFLineSet.Segment3Ds_Direct is List<Segment3D> segment3Ds_Set)
                            {
                                segment3Ds = new(segment3Ds_Set.Count);
                                foreach (Segment3D segment3D in segment3Ds_Set)
                                {
                                    Segment3D segment3D_Moved = new(segment3D);
                                    segment3D_Moved.Move(vector3D);
                                    segment3Ds.Add(segment3D_Moved);
                                }
                            }

                            gLTFLineSets.Add(new GLTFLineSet(true, segment3Ds, gLTFLineSet.Color_Direct, gLTFLineSet.Opacity, gLTFLineSet.Thickness));
                        }
                    }

                    List<GLTFPointSet>? gLTFPointSets = null;
                    if (gLTFNode.PointSets_Direct is List<GLTFPointSet> gLTFPointSets_Node)
                    {
                        gLTFPointSets = new(gLTFPointSets_Node.Count);
                        foreach (GLTFPointSet gLTFPointSet in gLTFPointSets_Node)
                        {
                            List<Point3D>? point3Ds = null;
                            if (gLTFPointSet.Point3Ds_Direct is List<Point3D> point3Ds_Set)
                            {
                                point3Ds = new(point3Ds_Set.Count);
                                foreach (Point3D point3D in point3Ds_Set)
                                {
                                    Point3D point3D_Moved = new(point3D);
                                    point3D_Moved.Move(vector3D);
                                    point3Ds.Add(point3D_Moved);
                                }
                            }

                            gLTFPointSets.Add(new GLTFPointSet(true, point3Ds, gLTFPointSet.Color_Direct, gLTFPointSet.Opacity, gLTFPointSet.Size));
                        }
                    }

                    gLTFNodes_Result.Add(new GLTFNode(true, gLTFNode.Name, gLTFNode.Reference, mesh3D, gLTFNode.Color_Direct, gLTFNode.Opacity, gLTFNode.Properties, gLTFLineSets, gLTFPointSets));
                }
            }

            List<GLTFLight> gLTFLights_Temp = gLTFLights is null ? GLTFLights() : [.. gLTFLights];
            GLTFCamera gLTFCamera_Temp = gLTFCamera ?? new GLTFCamera("Default", null, null, 50, true);

            return new GLTFScene(true, name, referencePoint, gLTFNodes_Result, gLTFLights_Temp, gLTFCamera_Temp);
        }

        /// <summary>
        /// Creates a <see cref="Classes.GLTFScene"/> from the specified <see cref="ISerializableObject"/> instances.
        /// <para>Objects are converted through <see cref="Convert.ToGLTF_GLTFNodes(ISerializableObject?, double)"/>: registered <see cref="Interfaces.IGLTFNodeConverter"/> instances are consulted first, then <see cref="Classes.GLTFNode"/> pass-through and raw <see cref="IGeometry3D"/> triangulation. Unsupported objects are skipped.</para>
        /// </summary>
        /// <param name="serializableObjects">The <see cref="ISerializableObject"/> instances to be displayed. This value can be null.</param>
        /// <param name="name">The display name of the scene.</param>
        /// <param name="color">The default <see cref="Color"/> applied to converted geometry. This value can be null.</param>
        /// <param name="tolerance">The distance tolerance used during triangulation.</param>
        /// <returns>A <see cref="Classes.GLTFScene"/> with geometry translated to the local origin, or null if <paramref name="serializableObjects"/> is null.</returns>
        public static GLTFScene? GLTFScene(this IEnumerable<ISerializableObject>? serializableObjects, string? name = null, Color? color = null, double tolerance = Core.Constants.Tolerance.Distance)
        {
            if (serializableObjects is null)
            {
                return null;
            }

            List<GLTFNode> gLTFNodes = [];
            foreach (ISerializableObject serializableObject in serializableObjects)
            {
                List<GLTFNode>? gLTFNodes_Temp;
                if (color is not null && serializableObject is IGeometry3D geometry3D)
                {
                    // Explicit color override for raw geometry keeps the pre-registry behavior.
                    string? reference = Core.Create.UniqueReference(serializableObject)?.ToString();
                    GLTFNode? gLTFNode_Geometry = GLTFNode(geometry3D, serializableObject.GetType().Name, reference, color, 1, serializableObject.ToSystem_String(), tolerance);
                    gLTFNodes_Temp = gLTFNode_Geometry is null ? null : [gLTFNode_Geometry];
                }
                else
                {
                    gLTFNodes_Temp = Convert.ToGLTF_GLTFNodes(serializableObject, tolerance);
                }

                if (gLTFNodes_Temp is not null)
                {
                    gLTFNodes.AddRange(gLTFNodes_Temp);
                }
            }

            return GLTFScene(gLTFNodes, name);
        }

        /// <summary>
        /// Creates the default <see cref="GLTFLight"/> configuration: an ambient light and a directional sun light.
        /// <para>The directional light is named Sun so its direction can be recalculated dynamically, for example to simulate the sun position during the day.</para>
        /// </summary>
        /// <returns>A list of <see cref="GLTFLight"/> instances with the default lighting configuration.</returns>
        public static List<GLTFLight> GLTFLights()
        {
            Color color = new(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

            List<GLTFLight> result =
            [
                new GLTFLight("Ambient", LightType.Ambient, color, 0.6, null, null),
                new GLTFLight("Sun", LightType.Directional, color, 2.4, new Vector3D(-0.5, -0.7, -1), null)
            ];

            return result;
        }
    }
}
