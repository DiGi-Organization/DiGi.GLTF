#### [DiGi\.GLTF](DiGi.GLTF.Overview.md 'DiGi\.GLTF\.Overview')

## DiGi\.GLTF\.Constants Namespace
### Classes

<a name='DiGi.GLTF.Constants.Default'></a>

## Default Class

Default values of the `View3D` document: the viewer lighting and settings it mirrors, the edit settings, the drawing of planes and infinite lines, and the colours of geometry drawn with no appearance\.

```csharp
public static class Default
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Default
### Fields

<a name='DiGi.GLTF.Constants.Default.Altitude'></a>

## Default\.Altitude Field

The default sun altitude above the horizon in degrees; mirrors the viewer's `sunState.altitude`\.

```csharp
public const double Altitude = 49;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Constants.Default.AmbientIntensity'></a>

## Default\.AmbientIntensity Field

The default intensity of the ambient light; mirrors the viewer's `sunState.ambientIntensity`\.

```csharp
public const double AmbientIntensity = 0.6;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Constants.Default.Azimuth'></a>

## Default\.Azimuth Field

The default sun azimuth in degrees, measured clockwise from north; mirrors the viewer's `sunState.azimuth`\.

```csharp
public const double Azimuth = 144;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Constants.Default.CurveColor'></a>

## Default\.CurveColor Field

The default colour of curves and points drawn with no appearance, an amber \#d9822b, in ARGB integer form\.

Mid-luminance and saturated, so it reads on the viewer's dark ground plate (#44464c), the light [SurfaceColor](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Default.SurfaceColor 'DiGi\.GLTF\.Constants\.Default\.SurfaceColor') and the #171a21 background, and stays distinct from the blue selection and hover tint.

```csharp
public const int CurveColor = -2522581;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GLTF.Constants.Default.Fog'></a>

## Default\.Fog Field

The default fog density where 0 is no fog; mirrors the viewer's `FOG_DEFAULT`\.

```csharp
public const double Fog = 0.1;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Constants.Default.GridSpacing'></a>

## Default\.GridSpacing Field

The default spacing of the work plane grid in metres\.

```csharp
public const double GridSpacing = 1;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Constants.Default.Intensity'></a>

## Default\.Intensity Field

The default intensity of the directional sun light; mirrors the viewer's `sunState.intensity`\.

```csharp
public const double Intensity = 2.4;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Constants.Default.Line3DLength'></a>

## Default\.Line3DLength Field

The length in metres of the segment drawn for an infinite [DiGi\.Geometry\.Spatial\.Classes\.Line3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.line3d 'DiGi\.Geometry\.Spatial\.Classes\.Line3D'), centred on its origin along its direction\.

Finite and short because the viewer frames the camera and sizes the ground plate from the scene bounds.

```csharp
public const double Line3DLength = 10;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Constants.Default.Line3DOpacity'></a>

## Default\.Line3DOpacity Field

The opacity factor applied to a [DiGi\.Geometry\.Spatial\.Classes\.Line3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.line3d 'DiGi\.Geometry\.Spatial\.Classes\.Line3D'), multiplied by the opacity of its appearance, so the drawn segment reads as a construction line rather than a bounded curve\.

```csharp
public const double Line3DOpacity = 0.6;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Constants.Default.PlaneAxisLength'></a>

## Default\.PlaneAxisLength Field

The length in metres of each axis segment drawn for a [DiGi\.Geometry\.Spatial\.Classes\.Plane](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.plane 'DiGi\.Geometry\.Spatial\.Classes\.Plane')\.

```csharp
public const double PlaneAxisLength = 1;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Constants.Default.PlaneAxisThickness'></a>

## Default\.PlaneAxisThickness Field

The thickness in screen pixels of the axis segments drawn for a [DiGi\.Geometry\.Spatial\.Classes\.Plane](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.plane 'DiGi\.Geometry\.Spatial\.Classes\.Plane')\.

```csharp
public const double PlaneAxisThickness = 2;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Constants.Default.PlaneOriginSize'></a>

## Default\.PlaneOriginSize Field

The size in screen pixels of the point drawn at the origin of a [DiGi\.Geometry\.Spatial\.Classes\.Plane](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.plane 'DiGi\.Geometry\.Spatial\.Classes\.Plane')\.

```csharp
public const double PlaneOriginSize = 8;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Constants.Default.SurfaceColor'></a>

## Default\.SurfaceColor Field

The default colour of surfaces drawn with no appearance or colour, a light grey \#d2d2d7, in ARGB integer form\.

```csharp
public const int SurfaceColor = -2960681;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GLTF.Constants.Default.ViewRange'></a>

## Default\.ViewRange Field

The default view range; [System\.Double\.NaN](https://learn.microsoft.com/en-us/dotnet/api/system.double.nan 'System\.Double\.NaN') keeps the range configured by the hosting page\.

```csharp
public const double ViewRange = NaN;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Constants.Geometry3DType'></a>

## Geometry3DType Class

The type names accepted by [Geometry3D\(string, IEnumerable&lt;Point3D&gt;, Plane, Vector3D, IGeometry3D, double\)](DiGi.GLTF.md#DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double) 'DiGi\.GLTF\.Create\.Geometry3D\(string, System\.Collections\.Generic\.IEnumerable\<DiGi\.Geometry\.Spatial\.Classes\.Point3D\>, DiGi\.Geometry\.Spatial\.Classes\.Plane, DiGi\.Geometry\.Spatial\.Classes\.Vector3D, DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, double\)'), one per Create tool of the 3D view\. Names are case\-sensitive\.

```csharp
public static class Geometry3DType
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Geometry3DType
### Fields

<a name='DiGi.GLTF.Constants.Geometry3DType.Box'></a>

## Geometry3DType\.Box Field

A box as a [DiGi\.Geometry\.Spatial\.Classes\.PolygonalFaceExtrusion](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polygonalfaceextrusion 'DiGi\.Geometry\.Spatial\.Classes\.PolygonalFaceExtrusion'): a rectangle on a plane from two opposite corners, extruded along the plane normal by the component of a vector along that normal\.

```csharp
public const string Box = "Box";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Constants.Geometry3DType.Line3D'></a>

## Geometry3DType\.Line3D Field

A [DiGi\.Geometry\.Spatial\.Classes\.Line3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.line3d 'DiGi\.Geometry\.Spatial\.Classes\.Line3D') from an origin point and a direction vector, or through two points\.

```csharp
public const string Line3D = "Line3D";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Constants.Geometry3DType.Plane'></a>

## Geometry3DType\.Plane Field

A [DiGi\.Geometry\.Spatial\.Classes\.Plane](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.plane 'DiGi\.Geometry\.Spatial\.Classes\.Plane') from a planar object, three points \(origin, point on X, point on the positive Y side\), an origin point and a normal vector, or a plane moved to an origin point\.

```csharp
public const string Plane = "Plane";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Constants.Geometry3DType.Point3D'></a>

## Geometry3DType\.Point3D Field

A [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') from one point\.

```csharp
public const string Point3D = "Point3D";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Constants.Geometry3DType.Polygon3D'></a>

## Geometry3DType\.Polygon3D Field

A closed [DiGi\.Geometry\.Spatial\.Classes\.Polygon3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polygon3d 'DiGi\.Geometry\.Spatial\.Classes\.Polygon3D') through at least three coplanar, non\-collinear points\.

```csharp
public const string Polygon3D = "Polygon3D";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Constants.Geometry3DType.PolygonalFace3D'></a>

## Geometry3DType\.PolygonalFace3D Field

A [DiGi\.Geometry\.Spatial\.Classes\.PolygonalFace3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polygonalface3d 'DiGi\.Geometry\.Spatial\.Classes\.PolygonalFace3D') from a closed planar polygon or from at least three points\.

```csharp
public const string PolygonalFace3D = "PolygonalFace3D";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Constants.Geometry3DType.PolygonalFace3DRectangle'></a>

## Geometry3DType\.PolygonalFace3DRectangle Field

A rectangular [DiGi\.Geometry\.Spatial\.Classes\.PolygonalFace3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polygonalface3d 'DiGi\.Geometry\.Spatial\.Classes\.PolygonalFace3D') on a plane from two opposite corners\.

```csharp
public const string PolygonalFace3DRectangle = "PolygonalFace3DRectangle";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Constants.Geometry3DType.PolygonalFaceExtrusion'></a>

## Geometry3DType\.PolygonalFaceExtrusion Field

A [DiGi\.Geometry\.Spatial\.Classes\.PolygonalFaceExtrusion](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polygonalfaceextrusion 'DiGi\.Geometry\.Spatial\.Classes\.PolygonalFaceExtrusion') of a polygonal face or closed planar polygon along a vector\.

```csharp
public const string PolygonalFaceExtrusion = "PolygonalFaceExtrusion";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Constants.Geometry3DType.Polyline3D'></a>

## Geometry3DType\.Polyline3D Field

An open [DiGi\.Geometry\.Spatial\.Classes\.Polyline3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polyline3d 'DiGi\.Geometry\.Spatial\.Classes\.Polyline3D') through at least two points\.

```csharp
public const string Polyline3D = "Polyline3D";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Constants.Geometry3DType.Rectangle3D'></a>

## Geometry3DType\.Rectangle3D Field

A [DiGi\.Geometry\.Spatial\.Classes\.Rectangle3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.rectangle3d 'DiGi\.Geometry\.Spatial\.Classes\.Rectangle3D') on a plane from two opposite corners\.

```csharp
public const string Rectangle3D = "Rectangle3D";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Constants.Geometry3DType.Segment3D'></a>

## Geometry3DType\.Segment3D Field

A [DiGi\.Geometry\.Spatial\.Classes\.Segment3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.segment3d 'DiGi\.Geometry\.Spatial\.Classes\.Segment3D') from its start and end points\.

```csharp
public const string Segment3D = "Segment3D";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Constants.Geometry3DType.Segment3DFromMidpoint'></a>

## Geometry3DType\.Segment3DFromMidpoint Field

A [DiGi\.Geometry\.Spatial\.Classes\.Segment3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.segment3d 'DiGi\.Geometry\.Spatial\.Classes\.Segment3D') from its midpoint and end point; the start point is the end point mirrored about the midpoint\.

```csharp
public const string Segment3DFromMidpoint = "Segment3DFromMidpoint";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Constants.Geometry3DType.Triangle3D'></a>

## Geometry3DType\.Triangle3D Field

A [DiGi\.Geometry\.Spatial\.Classes\.Triangle3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.triangle3d 'DiGi\.Geometry\.Spatial\.Classes\.Triangle3D') from three non\-collinear points\.

```csharp
public const string Triangle3D = "Triangle3D";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Constants.Reason'></a>

## Reason Class

Reasons reported when no editable `View3D` document can be created\.

```csharp
public static class Reason
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Reason
### Fields

<a name='DiGi.GLTF.Constants.Reason.NothingDrawable'></a>

## Reason\.NothingDrawable Field

The input holds no geometry and no `View3D` document\.

```csharp
public const string NothingDrawable = "Nothing drawable";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')