using DiGi.Core.Classes;
using DiGi.GLTF.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GLTF.Classes
{
    /// <summary>
    /// Represents the display and edit settings of a 3D view; the first eight members mirror the web viewer's <c>environmentState</c> and the last four are edit settings.
    /// </summary>
    public class View3DSettings : SerializableObject, IGLTFSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(GizmoVisible))]
        private readonly bool gizmoVisible = true;

        [JsonInclude, JsonPropertyName(nameof(TerrainVisible))]
        private readonly bool terrainVisible = true;

        [JsonInclude, JsonPropertyName(nameof(GroundVisible))]
        private readonly bool groundVisible = true;

        [JsonInclude, JsonPropertyName(nameof(TerminalVisible))]
        private readonly bool terminalVisible = true;

        [JsonInclude, JsonPropertyName(nameof(ShadowsVisible))]
        private readonly bool shadowsVisible = true;

        [JsonInclude, JsonPropertyName(nameof(Fog))]
        private readonly double fog = Constants.Default.Fog;

        [JsonInclude, JsonPropertyName(nameof(ViewRange))]
        private readonly double viewRange = Constants.Default.ViewRange;

        [JsonInclude, JsonPropertyName(nameof(UnlitColors))]
        private readonly bool unlitColors = false;

        [JsonInclude, JsonPropertyName(nameof(GridVisible))]
        private readonly bool gridVisible = true;

        [JsonInclude, JsonPropertyName(nameof(GridSpacing))]
        private readonly double gridSpacing = Constants.Default.GridSpacing;

        [JsonInclude, JsonPropertyName(nameof(Snaps))]
        private readonly List<string>? snaps;

        [JsonInclude, JsonPropertyName(nameof(Ortho))]
        private readonly bool ortho = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="View3DSettings"/> class.
        /// </summary>
        /// <param name="gizmoVisible">A value indicating whether the gizmo is visible.</param>
        /// <param name="terrainVisible">A value indicating whether the terrain is visible.</param>
        /// <param name="groundVisible">A value indicating whether the ground is visible.</param>
        /// <param name="terminalVisible">A value indicating whether the status terminal is visible.</param>
        /// <param name="shadowsVisible">A value indicating whether shadows are visible.</param>
        /// <param name="fog">The fog density where 0 is no fog.</param>
        /// <param name="viewRange">The view range; <see cref="double.NaN"/> keeps the range configured by the hosting page.</param>
        /// <param name="unlitColors">A value indicating whether flat colours without shading are used.</param>
        /// <param name="gridVisible">A value indicating whether the grid on the active work plane is visible.</param>
        /// <param name="gridSpacing">The spacing of the work plane grid in metres.</param>
        /// <param name="snaps">The enabled object snaps such as End, Mid, Vertex and Grid; null enables none.</param>
        /// <param name="ortho">A value indicating whether picked points are constrained to the work plane axes.</param>
        public View3DSettings(
            bool gizmoVisible,
            bool terrainVisible,
            bool groundVisible,
            bool terminalVisible,
            bool shadowsVisible,
            double fog,
            double viewRange,
            bool unlitColors,
            bool gridVisible,
            double gridSpacing,
            List<string>? snaps,
            bool ortho)
        {
            this.gizmoVisible = gizmoVisible;
            this.terrainVisible = terrainVisible;
            this.groundVisible = groundVisible;
            this.terminalVisible = terminalVisible;
            this.shadowsVisible = shadowsVisible;
            this.fog = fog;
            this.viewRange = viewRange;
            this.unlitColors = unlitColors;
            this.gridVisible = gridVisible;
            this.gridSpacing = gridSpacing;
            this.snaps = snaps is null ? null : [.. snaps];
            this.ortho = ortho;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="View3DSettings"/> class by copying an existing <see cref="View3DSettings"/> instance.
        /// </summary>
        /// <param name="view3DSettings">The <see cref="View3DSettings"/> instance to copy from. This value can be null.</param>
        public View3DSettings(View3DSettings? view3DSettings)
            : base(view3DSettings)
        {
            if (view3DSettings != null)
            {
                gizmoVisible = view3DSettings.gizmoVisible;
                terrainVisible = view3DSettings.terrainVisible;
                groundVisible = view3DSettings.groundVisible;
                terminalVisible = view3DSettings.terminalVisible;
                shadowsVisible = view3DSettings.shadowsVisible;
                fog = view3DSettings.fog;
                viewRange = view3DSettings.viewRange;
                unlitColors = view3DSettings.unlitColors;
                gridVisible = view3DSettings.gridVisible;
                gridSpacing = view3DSettings.gridSpacing;
                snaps = view3DSettings.snaps is null ? null : [.. view3DSettings.snaps];
                ortho = view3DSettings.ortho;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="View3DSettings"/> class using the specified <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The <see cref="JsonObject"/> containing the data to initialize the settings. This value can be null.</param>
        public View3DSettings(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the fog density where 0 is no fog.
        /// </summary>
        [JsonIgnore]
        public double Fog
        {
            get
            {
                return fog;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the gizmo is visible.
        /// </summary>
        [JsonIgnore]
        public bool GizmoVisible
        {
            get
            {
                return gizmoVisible;
            }
        }

        /// <summary>
        /// Gets the spacing of the work plane grid in metres.
        /// </summary>
        [JsonIgnore]
        public double GridSpacing
        {
            get
            {
                return gridSpacing;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the grid on the active work plane is visible.
        /// </summary>
        [JsonIgnore]
        public bool GridVisible
        {
            get
            {
                return gridVisible;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the ground is visible.
        /// </summary>
        [JsonIgnore]
        public bool GroundVisible
        {
            get
            {
                return groundVisible;
            }
        }

        /// <summary>
        /// Gets a value indicating whether picked points are constrained to the work plane axes.
        /// </summary>
        [JsonIgnore]
        public bool Ortho
        {
            get
            {
                return ortho;
            }
        }

        /// <summary>
        /// Gets a value indicating whether shadows are visible.
        /// </summary>
        [JsonIgnore]
        public bool ShadowsVisible
        {
            get
            {
                return shadowsVisible;
            }
        }

        /// <summary>
        /// Gets the enabled object snaps such as End, Mid, Vertex and Grid, or null if none are enabled.
        /// </summary>
        [JsonIgnore]
        public List<string>? Snaps
        {
            get
            {
                return snaps is null ? null : [.. snaps];
            }
        }

        /// <summary>
        /// Gets a value indicating whether the status terminal is visible.
        /// </summary>
        [JsonIgnore]
        public bool TerminalVisible
        {
            get
            {
                return terminalVisible;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the terrain is visible.
        /// </summary>
        [JsonIgnore]
        public bool TerrainVisible
        {
            get
            {
                return terrainVisible;
            }
        }

        /// <summary>
        /// Gets a value indicating whether flat colours without shading are used.
        /// </summary>
        [JsonIgnore]
        public bool UnlitColors
        {
            get
            {
                return unlitColors;
            }
        }

        /// <summary>
        /// Gets the view range; <see cref="double.NaN"/> keeps the range configured by the hosting page.
        /// </summary>
        [JsonIgnore]
        public double ViewRange
        {
            get
            {
                return viewRange;
            }
        }
    }
}