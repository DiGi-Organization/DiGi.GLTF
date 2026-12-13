using DiGi.Core.Classes;
using DiGi.Geometry.Spatial.Classes;
using DiGi.GLTF.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GLTF.Classes
{
    /// <summary>
    /// Represents a 3D view document: the camera, lighting and settings of the view, its document coordinate system and work plane, and the <see cref="View3DObject"/> instances it holds.
    /// <para>All coordinates are world DiGi coordinates (Z up). Loading the document restores every setting of the view.</para>
    /// </summary>
    public class View3D : SerializableObject, IGLTFSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(Camera))]
        private readonly GLTFCamera? camera;

        [JsonInclude, JsonPropertyName(nameof(Lighting))]
        private readonly View3DLighting? lighting;

        [JsonInclude, JsonPropertyName(nameof(Settings))]
        private readonly View3DSettings? settings;

        [JsonInclude, JsonPropertyName(nameof(DocumentCoordinateSystem))]
        private readonly CoordinateSystem3D? documentCoordinateSystem;

        [JsonInclude, JsonPropertyName(nameof(WorkPlane))]
        private readonly Plane? workPlane;

        [JsonInclude, JsonPropertyName(nameof(Objects))]
        private readonly List<View3DObject>? objects;

        /// <summary>
        /// Initializes a new instance of the <see cref="View3D"/> class.
        /// </summary>
        /// <param name="name">The display name of the view. This value can be null.</param>
        /// <param name="camera">The <see cref="GLTFCamera"/> of the view; null frames the whole scene on load.</param>
        /// <param name="lighting">The <see cref="View3DLighting"/> of the view; null uses the viewer defaults.</param>
        /// <param name="settings">The <see cref="View3DSettings"/> of the view; null uses the viewer defaults.</param>
        /// <param name="documentCoordinateSystem">The document <see cref="CoordinateSystem3D"/>; null is World XY at the origin.</param>
        /// <param name="workPlane">The active work <see cref="Plane"/>; null is the XY plane of the document coordinate system.</param>
        /// <param name="objects">The <see cref="View3DObject"/> instances of the view; null entries are skipped. This value can be null.</param>
        public View3D(string? name, GLTFCamera? camera, View3DLighting? lighting, View3DSettings? settings, CoordinateSystem3D? documentCoordinateSystem, Plane? workPlane, IEnumerable<View3DObject>? objects)
        {
            this.name = name;
            this.camera = Core.Query.Clone(camera);
            this.lighting = Core.Query.Clone(lighting);
            this.settings = Core.Query.Clone(settings);
            this.documentCoordinateSystem = Core.Query.Clone(documentCoordinateSystem);
            this.workPlane = Core.Query.Clone(workPlane);
            this.objects = Core.Query.CloneAndFilterNulls(objects);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="View3D"/> class by copying an existing <see cref="View3D"/> instance.
        /// </summary>
        /// <param name="view3D">The <see cref="View3D"/> instance to copy from. This value can be null.</param>
        public View3D(View3D? view3D)
            : base(view3D)
        {
            if (view3D is not null)
            {
                name = view3D.name;
                camera = Core.Query.Clone(view3D.camera);
                lighting = Core.Query.Clone(view3D.lighting);
                settings = Core.Query.Clone(view3D.settings);
                documentCoordinateSystem = Core.Query.Clone(view3D.documentCoordinateSystem);
                workPlane = Core.Query.Clone(view3D.workPlane);
                objects = Core.Query.CloneAndFilterNulls(view3D.objects);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="View3D"/> class using the specified <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The <see cref="JsonObject"/> containing the data to initialize the view. This value can be null.</param>
        public View3D(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets a copy of the <see cref="GLTFCamera"/> of the view; null frames the whole scene on load.
        /// </summary>
        [JsonIgnore]
        public GLTFCamera? Camera
        {
            get
            {
                return Core.Query.Clone(camera);
            }
        }

        /// <summary>
        /// Gets a copy of the document <see cref="CoordinateSystem3D"/>; null is World XY at the origin.
        /// </summary>
        [JsonIgnore]
        public CoordinateSystem3D? DocumentCoordinateSystem
        {
            get
            {
                return Core.Query.Clone(documentCoordinateSystem);
            }
        }

        /// <summary>
        /// Gets a copy of the <see cref="View3DLighting"/> of the view; null uses the viewer defaults.
        /// </summary>
        [JsonIgnore]
        public View3DLighting? Lighting
        {
            get
            {
                return Core.Query.Clone(lighting);
            }
        }

        /// <summary>
        /// Gets the display name of the view.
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
        /// Gets copies of the <see cref="View3DObject"/> instances of the view.
        /// </summary>
        [JsonIgnore]
        public List<View3DObject>? Objects
        {
            get
            {
                return Core.Query.CloneAndFilterNulls(objects);
            }
        }

        /// <summary>
        /// Gets a copy of the <see cref="View3DSettings"/> of the view; null uses the viewer defaults.
        /// </summary>
        [JsonIgnore]
        public View3DSettings? Settings
        {
            get
            {
                return Core.Query.Clone(settings);
            }
        }

        /// <summary>
        /// Gets a copy of the active work <see cref="Plane"/>; null is the XY plane of the document coordinate system.
        /// </summary>
        [JsonIgnore]
        public Plane? WorkPlane
        {
            get
            {
                return Core.Query.Clone(workPlane);
            }
        }
    }
}
