namespace DiGi.GLTF.Constants
{
    /// <summary>
    /// Default values of the <c>View3D</c> document: the viewer lighting and settings it mirrors, the edit settings, the drawing of planes and infinite lines, and the colours of geometry drawn with no appearance.
    /// </summary>
    public static class Default
    {
        /// <summary>
        /// The default sun azimuth in degrees, measured clockwise from north; mirrors the viewer's <c>sunState.azimuth</c>.
        /// </summary>
        public const double Azimuth = 144;

        /// <summary>
        /// The default sun altitude above the horizon in degrees; mirrors the viewer's <c>sunState.altitude</c>.
        /// </summary>
        public const double Altitude = 49;

        /// <summary>
        /// The default intensity of the directional sun light; mirrors the viewer's <c>sunState.intensity</c>.
        /// </summary>
        public const double Intensity = 2.4;

        /// <summary>
        /// The default intensity of the ambient light; mirrors the viewer's <c>sunState.ambientIntensity</c>.
        /// </summary>
        public const double AmbientIntensity = 0.6;

        /// <summary>
        /// The default fog density where 0 is no fog; mirrors the viewer's <c>FOG_DEFAULT</c>.
        /// </summary>
        public const double Fog = 0.1;

        /// <summary>
        /// The default view range; <see cref="double.NaN"/> keeps the range configured by the hosting page.
        /// </summary>
        public const double ViewRange = double.NaN;

        /// <summary>
        /// The default spacing of the work plane grid in metres.
        /// </summary>
        public const double GridSpacing = 1;

        /// <summary>
        /// The length in metres of each axis segment drawn for a <see cref="Geometry.Spatial.Classes.Plane"/>.
        /// </summary>
        public const double PlaneAxisLength = 1;

        /// <summary>
        /// The size in screen pixels of the point drawn at the origin of a <see cref="Geometry.Spatial.Classes.Plane"/>.
        /// </summary>
        public const double PlaneOriginSize = 8;

        /// <summary>
        /// The thickness in screen pixels of the axis segments drawn for a <see cref="Geometry.Spatial.Classes.Plane"/>.
        /// </summary>
        public const double PlaneAxisThickness = 2;

        /// <summary>
        /// The length in metres of the segment drawn for an infinite <see cref="Geometry.Spatial.Classes.Line3D"/>, centred on its origin along its direction.
        /// <para>Finite and short because the viewer frames the camera and sizes the ground plate from the scene bounds.</para>
        /// </summary>
        public const double Line3DLength = 10;

        /// <summary>
        /// The opacity factor applied to a <see cref="Geometry.Spatial.Classes.Line3D"/>, multiplied by the opacity of its appearance, so the drawn segment reads as a construction line rather than a bounded curve.
        /// </summary>
        public const double Line3DOpacity = 0.6;

        /// <summary>
        /// The default colour of curves and points drawn with no appearance, an amber #d9822b, in ARGB integer form.
        /// <para>Mid-luminance and saturated, so it reads on the viewer's dark ground plate (#44464c), the light <see cref="SurfaceColor"/> and the #171a21 background, and stays distinct from the blue selection and hover tint.</para>
        /// </summary>
        public const int CurveColor = unchecked((int)0xFFD9822B);

        /// <summary>
        /// The default colour of surfaces drawn with no appearance or colour, a light grey #d2d2d7, in ARGB integer form.
        /// </summary>
        public const int SurfaceColor = unchecked((int)0xFFD2D2D7);
    }
}
