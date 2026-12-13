using DiGi.Core.Classes;
using DiGi.Geometry.Spatial.Interfaces;
using DiGi.Geometry.Visual.Core.Interfaces;
using DiGi.GLTF.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GLTF.Classes
{
    /// <summary>
    /// Represents one object of a <see cref="View3D"/> document: a 3D geometry with its name, layer, appearance and Rhino-style user text.
    /// <para>The object is the unit of selection, undo and agent references; its <see cref="GuidObject.Guid"/> is the reference of the nodes drawn for it.</para>
    /// </summary>
    public class View3DObject : GuidObject, IGLTFSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Geometry))]
        private readonly IGeometry3D? geometry;

        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(Layer))]
        private readonly string? layer;

        [JsonInclude, JsonPropertyName(nameof(Appearance))]
        private readonly IAppearance? appearance;

        [JsonInclude, JsonPropertyName(nameof(Properties))]
        private readonly Dictionary<string, string>? properties;

        /// <summary>
        /// Initializes a new instance of the <see cref="View3DObject"/> class.
        /// </summary>
        /// <param name="guid">The unique identifier of the object.</param>
        /// <param name="geometry">The <see cref="IGeometry3D"/> of the object in world coordinates. This value can be null.</param>
        /// <param name="name">The display name of the object. This value can be null.</param>
        /// <param name="layer">The name of the layer the object belongs to. This value can be null.</param>
        /// <param name="appearance">The <see cref="IAppearance"/> styling the object; null uses the default colours.</param>
        /// <param name="properties">The user text of the object as key-value pairs. This value can be null.</param>
        public View3DObject(Guid guid, IGeometry3D? geometry, string? name, string? layer, IAppearance? appearance, Dictionary<string, string>? properties)
            : base(guid)
        {
            this.geometry = Core.Query.Clone(geometry);
            this.name = name;
            this.layer = layer;
            this.appearance = Core.Query.Clone(appearance);
            this.properties = properties is null ? null : new Dictionary<string, string>(properties);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="View3DObject"/> class by copying an existing <see cref="View3DObject"/> instance, its <see cref="GuidObject.Guid"/> included.
        /// </summary>
        /// <param name="view3DObject">The <see cref="View3DObject"/> instance to copy from. This value can be null.</param>
        public View3DObject(View3DObject? view3DObject)
            : base(view3DObject)
        {
            if (view3DObject is not null)
            {
                geometry = Core.Query.Clone(view3DObject.geometry);
                name = view3DObject.name;
                layer = view3DObject.layer;
                appearance = Core.Query.Clone(view3DObject.appearance);
                properties = view3DObject.properties is null ? null : new Dictionary<string, string>(view3DObject.properties);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="View3DObject"/> class using the specified <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The <see cref="JsonObject"/> containing the data to initialize the object. This value can be null.</param>
        public View3DObject(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets a copy of the <see cref="IAppearance"/> styling the object; null when the default colours are used.
        /// </summary>
        [JsonIgnore]
        public IAppearance? Appearance
        {
            get
            {
                return Core.Query.Clone(appearance);
            }
        }

        /// <summary>
        /// Gets a copy of the <see cref="IGeometry3D"/> of the object in world coordinates.
        /// </summary>
        [JsonIgnore]
        public IGeometry3D? Geometry
        {
            get
            {
                return Core.Query.Clone(geometry);
            }
        }

        /// <summary>
        /// Gets the name of the layer the object belongs to.
        /// </summary>
        [JsonIgnore]
        public string? Layer
        {
            get
            {
                return layer;
            }
        }

        /// <summary>
        /// Gets the display name of the object.
        /// </summary>
        [JsonIgnore]
        public string? Name
        {
            get
            {
                return name;
            }
        }

        /// <summary>
        /// Gets a copy of the user text of the object as key-value pairs.
        /// </summary>
        [JsonIgnore]
        public Dictionary<string, string>? Properties
        {
            get
            {
                return properties is null ? null : new Dictionary<string, string>(properties);
            }
        }
    }
}
