using DiGi.Core.Interfaces;
using DiGi.Geometry.Planar.Interfaces;
using DiGi.Geometry.Spatial.Classes;
using DiGi.Geometry.Spatial.Interfaces;
using DiGi.GLTF.Classes;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Creates an editable <see cref="Classes.View3D"/> from JSON documents holding only geometry or <see cref="Classes.View3D"/> documents.
        /// <para>The documents are walked in order; a JSON object without a type name is walked into, every typed object is classified. The first <see cref="Classes.View3D"/> found keeps its name, camera, lighting, settings, document coordinate system and work plane; the objects of later ones are appended. A <see cref="Classes.View3DObject"/> is kept as it is. A DiGi.Geometry <see cref="IGeometry3D"/> becomes a <see cref="Classes.View3DObject"/> with a new <see cref="Guid"/> and no layer; an <see cref="IGeometry2D"/> is first placed on the World XY plane at elevation 0. Any other typed object, or a type name that cannot be resolved, refuses the whole input.</para>
        /// </summary>
        /// <param name="jsonNodes">The JSON documents; null entries are skipped. This value can be null.</param>
        /// <param name="reason">Null on success; otherwise why no document was created: the type name of the first object that is not geometry, or that nothing drawable was found.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns>A <see cref="Classes.View3D"/>, or null when the input holds anything but geometry and <see cref="Classes.View3D"/> documents, or nothing at all.</returns>
        public static View3D? View3D(this IEnumerable<JsonNode?>? jsonNodes, out string? reason, CancellationToken cancellationToken = default)
        {
            reason = Constants.Reason.NothingDrawable;

            if (jsonNodes is null)
            {
                return null;
            }

            View3D? view3D_First = null;
            List<View3DObject> view3DObjects = [];
            Plane? plane_Ground = null;

            foreach (JsonNode? jsonNode in jsonNodes)
            {
                if (jsonNode is null)
                {
                    continue;
                }

                Stack<JsonNode> jsonNodes_Stack = new();
                jsonNodes_Stack.Push(jsonNode);

                while (jsonNodes_Stack.Count > 0)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    JsonNode jsonNode_Current = jsonNodes_Stack.Pop();

                    if (jsonNode_Current is JsonArray jsonArray)
                    {
                        for (int i = jsonArray.Count - 1; i >= 0; i--)
                        {
                            if (jsonArray[i] is JsonNode jsonNode_Item)
                            {
                                jsonNodes_Stack.Push(jsonNode_Item);
                            }
                        }

                        continue;
                    }

                    if (jsonNode_Current is not JsonObject jsonObject)
                    {
                        continue;
                    }

                    string? typeName = Core.Query.FullTypeName(jsonObject);
                    if (typeName is null)
                    {
                        List<JsonNode> jsonNodes_Values = [];
                        foreach (KeyValuePair<string, JsonNode?> keyValuePair in jsonObject)
                        {
                            if (keyValuePair.Value is JsonNode jsonNode_Value)
                            {
                                jsonNodes_Values.Add(jsonNode_Value);
                            }
                        }

                        for (int i = jsonNodes_Values.Count - 1; i >= 0; i--)
                        {
                            jsonNodes_Stack.Push(jsonNodes_Values[i]);
                        }

                        continue;
                    }

                    Type? type = Core.Query.Type(typeName);
                    ISerializableObject? serializableObject = type is not null && typeof(ISerializableObject).IsAssignableFrom(type) ? Core.Create.SerializableObject<ISerializableObject>(jsonObject) : null;

                    if (serializableObject is View3D view3D)
                    {
                        if (view3D_First is null)
                        {
                            view3D_First = view3D;
                        }
                        else if (view3D.Objects is List<View3DObject> view3DObjects_View3D)
                        {
                            view3DObjects.AddRange(view3DObjects_View3D);
                        }

                        continue;
                    }

                    if (serializableObject is View3DObject view3DObject)
                    {
                        view3DObjects.Add(view3DObject);
                        continue;
                    }

                    IGeometry3D? geometry3D = serializableObject as IGeometry3D;
                    if (geometry3D is null && serializableObject is IGeometry2D geometry2D)
                    {
                        plane_Ground ??= Geometry.Spatial.Create.Plane(0);
                        geometry3D = Geometry.Spatial.Query.Convert(plane_Ground, geometry2D);
                    }

                    if (geometry3D is null)
                    {
                        reason = typeName;
                        return null;
                    }

                    if (View3DObject(geometry3D) is View3DObject view3DObject_Geometry)
                    {
                        view3DObjects.Add(view3DObject_Geometry);
                    }
                }
            }

            if (view3D_First is null)
            {
                if (view3DObjects.Count == 0)
                {
                    return null;
                }

                reason = null;
                return new View3D(null, null, null, null, null, null, view3DObjects);
            }

            reason = null;
            if (view3DObjects.Count == 0)
            {
                return view3D_First;
            }

            List<View3DObject> view3DObjects_Result = view3D_First.Objects ?? [];
            view3DObjects_Result.AddRange(view3DObjects);

            return new View3D(view3D_First.Name, view3D_First.Camera, view3D_First.Lighting, view3D_First.Settings, view3D_First.DocumentCoordinateSystem, view3D_First.WorkPlane, view3DObjects_Result);
        }
    }
}
