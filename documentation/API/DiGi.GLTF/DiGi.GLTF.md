#### [DiGi\.GLTF](DiGi.GLTF.Overview.md 'DiGi\.GLTF\.Overview')

## DiGi\.GLTF Namespace
### Classes

<a name='DiGi.GLTF.Convert'></a>

## Convert Class

```csharp
public static class Convert
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Convert
### Methods

<a name='DiGi.GLTF.Convert.ToGLTF(thisDiGi.Core.Classes.Color,double)'></a>

## Convert\.ToGLTF\(this Color, double\) Method

Converts a [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color') and opacity to a SharpGLTF [SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder')\.

```csharp
public static SharpGLTF.Materials.MaterialBuilder ToGLTF(this DiGi.Core.Classes.Color? color, double opacity=1.0);
```
#### Parameters

<a name='DiGi.GLTF.Convert.ToGLTF(thisDiGi.Core.Classes.Color,double).color'></a>

`color` [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

The [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color') used as the base color of the material\. If this value is null, white is used\.

<a name='DiGi.GLTF.Convert.ToGLTF(thisDiGi.Core.Classes.Color,double).opacity'></a>

`opacity` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The opacity of the material where 1 is fully opaque and 0 is fully transparent\.

#### Returns
[SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder')  
A double\-sided [SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder') with the given base color and alpha mode derived from the opacity\.

<a name='DiGi.GLTF.Convert.ToGLTF(thisDiGi.Geometry.Spatial.Classes.Point3D)'></a>

## Convert\.ToGLTF\(this Point3D\) Method

Converts a [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') instance to a [SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition')\.

```csharp
public static System.Nullable<SharpGLTF.Geometry.VertexTypes.VertexPosition> ToGLTF(this DiGi.Geometry.Spatial.Classes.Point3D? point3D);
```
#### Parameters

<a name='DiGi.GLTF.Convert.ToGLTF(thisDiGi.Geometry.Spatial.Classes.Point3D).point3D'></a>

`point3D` [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')

The source [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') to convert\. This value can be null\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
A [SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition') representing the point in 3D space, or null if the provided [point3D](DiGi.GLTF.md#DiGi.GLTF.Convert.ToGLTF(thisDiGi.Geometry.Spatial.Classes.Point3D).point3D 'DiGi\.GLTF\.Convert\.ToGLTF\(this DiGi\.Geometry\.Spatial\.Classes\.Point3D\)\.point3D') is null\.

<a name='DiGi.GLTF.Convert.ToGLTF(thisDiGi.Geometry.Visual.Core.Interfaces.IAppearance)'></a>

## Convert\.ToGLTF\(this IAppearance\) Method

Converts an [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.iappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance') instance to a SharpGLTF [SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder')\.

```csharp
public static SharpGLTF.Materials.MaterialBuilder? ToGLTF(this DiGi.Geometry.Visual.Core.Interfaces.IAppearance appearance);
```
#### Parameters

<a name='DiGi.GLTF.Convert.ToGLTF(thisDiGi.Geometry.Visual.Core.Interfaces.IAppearance).appearance'></a>

`appearance` [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.iappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance')

The visual appearance properties for a geometry object\. This parameter can be null\.

#### Returns
[SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder')  
A [SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder') representing the material definition if the provided appearance is not null; otherwise, null\.

<a name='DiGi.GLTF.Convert.ToGLTF(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualObject)'></a>

## Convert\.ToGLTF\(this IVisualObject\) Method

Converts a visual object into a GLTF mesh builder, extracting its geometry and appearance properties to create a 3D representation\.

```csharp
public static SharpGLTF.Geometry.MeshBuilder<SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1>? ToGLTF(this DiGi.Geometry.Visual.Core.Interfaces.IVisualObject? visualObject);
```
#### Parameters

<a name='DiGi.GLTF.Convert.ToGLTF(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualObject).visualObject'></a>

`visualObject` [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject')

The visual object to be converted\. This parameter can be null\.

#### Returns
[SharpGLTF\.Geometry\.MeshBuilder&lt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')[SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')  
A [SharpGLTF\.Geometry\.MeshBuilder&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2') containing the generated GLTF mesh data and materials, or null if the [visualObject](DiGi.GLTF.md#DiGi.GLTF.Convert.ToGLTF(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualObject).visualObject 'DiGi\.GLTF\.Convert\.ToGLTF\(this DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject\)\.visualObject') is null or lacks a valid visual representation\.

<a name='DiGi.GLTF.Convert.ToGLTF(thisDiGi.GLTF.Classes.GLTFScene)'></a>

## Convert\.ToGLTF\(this GLTFScene\) Method

Converts a [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') to a SharpGLTF [SharpGLTF\.Scenes\.SceneBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.scenes.scenebuilder 'SharpGLTF\.Scenes\.SceneBuilder')\.

Each [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') becomes a rigid mesh named after its reference. The serialized properties of the source object are attached as glTF extras so they can be displayed in a properties panel by the viewer.

```csharp
public static SharpGLTF.Scenes.SceneBuilder? ToGLTF(this DiGi.GLTF.Classes.GLTFScene? gLTFScene);
```
#### Parameters

<a name='DiGi.GLTF.Convert.ToGLTF(thisDiGi.GLTF.Classes.GLTFScene).gLTFScene'></a>

`gLTFScene` [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene')

The [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') to be converted\. This value can be null\.

#### Returns
[SharpGLTF\.Scenes\.SceneBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.scenes.scenebuilder 'SharpGLTF\.Scenes\.SceneBuilder')  
A [SharpGLTF\.Scenes\.SceneBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.scenes.scenebuilder 'SharpGLTF\.Scenes\.SceneBuilder') holding the scene geometry, or null if [gLTFScene](DiGi.GLTF.md#DiGi.GLTF.Convert.ToGLTF(thisDiGi.GLTF.Classes.GLTFScene).gLTFScene 'DiGi\.GLTF\.Convert\.ToGLTF\(this DiGi\.GLTF\.Classes\.GLTFScene\)\.gLTFScene') is null\.

<a name='DiGi.GLTF.Convert.ToGLTF_GLTFNodes(thisDiGi.Core.Interfaces.ISerializableObject,double)'></a>

## Convert\.ToGLTF\_GLTFNodes\(this ISerializableObject, double\) Method

Converts the specified [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject') into [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances holding geometry in world coordinates\.

The registered [IGLTFNodeConverter](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFNodeConverter 'DiGi\.GLTF\.Interfaces\.IGLTFNodeConverter') instances are consulted first (in registration order), keeping the engine open for extension: consuming projects plug in converters for their domain types without modifying this method. Built-in fallbacks handle [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') pass-through and raw [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D') geometry.

```csharp
public static System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFNode>? ToGLTF_GLTFNodes(this DiGi.Core.Interfaces.ISerializableObject? serializableObject, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Convert.ToGLTF_GLTFNodes(thisDiGi.Core.Interfaces.ISerializableObject,double).serializableObject'></a>

`serializableObject` [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')

The object to be converted\. This value can be null\.

<a name='DiGi.GLTF.Convert.ToGLTF_GLTFNodes(thisDiGi.Core.Interfaces.ISerializableObject,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during triangulation\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances, or null if the object is null or no converter handles it\.

<a name='DiGi.GLTF.Convert.ToSystem_Bytes(thisDiGi.GLTF.Classes.GLTFScene)'></a>

## Convert\.ToSystem\_Bytes\(this GLTFScene\) Method

Converts the specified [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') into a byte array representing a binary glTF \(\.glb\) file\.

```csharp
public static byte[]? ToSystem_Bytes(this DiGi.GLTF.Classes.GLTFScene? gLTFScene);
```
#### Parameters

<a name='DiGi.GLTF.Convert.ToSystem_Bytes(thisDiGi.GLTF.Classes.GLTFScene).gLTFScene'></a>

`gLTFScene` [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene')

The [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') instance to convert\. This value can be null\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
A byte array containing the GLB data if the conversion is successful and the input is not null; otherwise, null\.

<a name='DiGi.GLTF.Convert.ToSystem_Bytes(thisDiGi.GLTF.Classes.GLTFScene,bool)'></a>

## Convert\.ToSystem\_Bytes\(this GLTFScene, bool\) Method

Converts the specified [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') into a byte array representing a binary glTF \(\.glb\) file, optionally batching the node geometry\.

When [batched](DiGi.GLTF.md#DiGi.GLTF.Convert.ToSystem_Bytes(thisDiGi.GLTF.Classes.GLTFScene,bool).batched 'DiGi\.GLTF\.Convert\.ToSystem\_Bytes\(this DiGi\.GLTF\.Classes\.GLTFScene, bool\)\.batched') is true, all nodes are merged into one draw unit per alpha mode (see [GLTFBatches\(this GLTFScene, List&lt;GLTFBatchEntry&gt;\)](DiGi.GLTF.md#DiGi.GLTF.Create.GLTFBatches(thisDiGi.GLTF.Classes.GLTFScene,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFBatchEntry_) 'DiGi\.GLTF\.Create\.GLTFBatches\(this DiGi\.GLTF\.Classes\.GLTFScene, System\.Collections\.Generic\.List\<DiGi\.GLTF\.Classes\.GLTFBatchEntry\>\)')): per-object styling is baked into vertex colors, per-object identity is encoded in the _OBJECTID vertex attribute and the object identity map is stored in the scene extras. This reduces thousands of WebGL draw calls to one or two.

```csharp
public static byte[]? ToSystem_Bytes(this DiGi.GLTF.Classes.GLTFScene? gLTFScene, bool batched);
```
#### Parameters

<a name='DiGi.GLTF.Convert.ToSystem_Bytes(thisDiGi.GLTF.Classes.GLTFScene,bool).gLTFScene'></a>

`gLTFScene` [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene')

The [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') instance to convert\. This value can be null\.

<a name='DiGi.GLTF.Convert.ToSystem_Bytes(thisDiGi.GLTF.Classes.GLTFScene,bool).batched'></a>

`batched` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether the node geometry is merged into batched draw units\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
A byte array containing the GLB data, or null if the scene is null or has no geometry\.

<a name='DiGi.GLTF.Convert.ToSystem_Bytes(thisSharpGLTF.Scenes.SceneBuilder)'></a>

## Convert\.ToSystem\_Bytes\(this SceneBuilder\) Method

Converts the specified [SharpGLTF\.Scenes\.SceneBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.scenes.scenebuilder 'SharpGLTF\.Scenes\.SceneBuilder') instance into a byte array representing a binary glTF \(\.glb\) file\.

```csharp
public static byte[]? ToSystem_Bytes(this SharpGLTF.Scenes.SceneBuilder? sceneBuilder);
```
#### Parameters

<a name='DiGi.GLTF.Convert.ToSystem_Bytes(thisSharpGLTF.Scenes.SceneBuilder).sceneBuilder'></a>

`sceneBuilder` [SharpGLTF\.Scenes\.SceneBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.scenes.scenebuilder 'SharpGLTF\.Scenes\.SceneBuilder')

The [SharpGLTF\.Scenes\.SceneBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.scenes.scenebuilder 'SharpGLTF\.Scenes\.SceneBuilder') instance to convert\. This value can be null\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
A byte array containing the GLB data if the conversion is successful and the input is not null; otherwise, null\.

<a name='DiGi.GLTF.Convert.ToSystem_Bytes(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFBatch_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFBatchEntry_,string,DiGi.GLTF.Classes.GLTFScene)'></a>

## Convert\.ToSystem\_Bytes\(this IEnumerable\<GLTFBatch\>, IEnumerable\<GLTFBatchEntry\>, string, GLTFScene\) Method

Converts the specified [GLTFBatch](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatch 'DiGi\.GLTF\.Classes\.GLTFBatch') draw units into a byte array representing a binary glTF \(\.glb\) file\.

The binary buffer is packed directly from the batch arrays into a single allocation (positions as float32, colors as normalized unsigned byte RGBA, object ids as float32, indices as unsigned int32), minimizing memory overhead. The object identity map is written to the scene extras as objectMap so viewers can resolve picked object ids back to references and properties.

```csharp
public static byte[]? ToSystem_Bytes(this System.Collections.Generic.IEnumerable<DiGi.GLTF.Classes.GLTFBatch>? gLTFBatches, System.Collections.Generic.IEnumerable<DiGi.GLTF.Classes.GLTFBatchEntry>? gLTFBatchEntries, string? name=null, DiGi.GLTF.Classes.GLTFScene? gLTFScene_Configuration=null);
```
#### Parameters

<a name='DiGi.GLTF.Convert.ToSystem_Bytes(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFBatch_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFBatchEntry_,string,DiGi.GLTF.Classes.GLTFScene).gLTFBatches'></a>

`gLTFBatches` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[GLTFBatch](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatch 'DiGi\.GLTF\.Classes\.GLTFBatch')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [GLTFBatch](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatch 'DiGi\.GLTF\.Classes\.GLTFBatch') draw units to serialize\. This value can be null\.

<a name='DiGi.GLTF.Convert.ToSystem_Bytes(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFBatch_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFBatchEntry_,string,DiGi.GLTF.Classes.GLTFScene).gLTFBatchEntries'></a>

`gLTFBatchEntries` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[GLTFBatchEntry](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatchEntry 'DiGi\.GLTF\.Classes\.GLTFBatchEntry')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The identity entries of the batched objects; the list index of an entry is the object id encoded in the vertex attribute\. This value can be null\.

<a name='DiGi.GLTF.Convert.ToSystem_Bytes(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFBatch_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFBatchEntry_,string,DiGi.GLTF.Classes.GLTFScene).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The optional display name of the scene\.

<a name='DiGi.GLTF.Convert.ToSystem_Bytes(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFBatch_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFBatchEntry_,string,DiGi.GLTF.Classes.GLTFScene).gLTFScene_Configuration'></a>

`gLTFScene_Configuration` [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene')

The optional [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') whose configuration \(reference point, lights, camera\) is embedded in the scene extras as sceneConfiguration, making the GLB payload fully self\-describing for streamed delivery\. This value can be null\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
A byte array containing the GLB data, or null if [gLTFBatches](DiGi.GLTF.md#DiGi.GLTF.Convert.ToSystem_Bytes(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFBatch_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFBatchEntry_,string,DiGi.GLTF.Classes.GLTFScene).gLTFBatches 'DiGi\.GLTF\.Convert\.ToSystem\_Bytes\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GLTF\.Classes\.GLTFBatch\>, System\.Collections\.Generic\.IEnumerable\<DiGi\.GLTF\.Classes\.GLTFBatchEntry\>, string, DiGi\.GLTF\.Classes\.GLTFScene\)\.gLTFBatches') is null or empty\.

<a name='DiGi.GLTF.Create'></a>

## Create Class

```csharp
public static class Create
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Create
### Methods

<a name='DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double)'></a>

## Create\.Geometry3D\(string, IEnumerable\<Point3D\>, Plane, Vector3D, IGeometry3D, double\) Method

Creates the 3D geometry of one Create tool of the 3D view; the single factory behind every Create tool\.

The inputs each type reads are listed on the constants of [Geometry3DType](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Geometry3DType 'DiGi\.GLTF\.Constants\.Geometry3DType'): [Point3D](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Geometry3DType.Point3D 'DiGi\.GLTF\.Constants\.Geometry3DType\.Point3D') one point; [Segment3D](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Geometry3DType.Segment3D 'DiGi\.GLTF\.Constants\.Geometry3DType\.Segment3D') two points; [Segment3DFromMidpoint](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Geometry3DType.Segment3DFromMidpoint 'DiGi\.GLTF\.Constants\.Geometry3DType\.Segment3DFromMidpoint') the midpoint and the end point; [Line3D](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Geometry3DType.Line3D 'DiGi\.GLTF\.Constants\.Geometry3DType\.Line3D') an origin point and [vector3D](DiGi.GLTF.md#DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).vector3D 'DiGi\.GLTF\.Create\.Geometry3D\(string, System\.Collections\.Generic\.IEnumerable\<DiGi\.Geometry\.Spatial\.Classes\.Point3D\>, DiGi\.Geometry\.Spatial\.Classes\.Plane, DiGi\.Geometry\.Spatial\.Classes\.Vector3D, DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, double\)\.vector3D'), or two points; [Polyline3D](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Geometry3DType.Polyline3D 'DiGi\.GLTF\.Constants\.Geometry3DType\.Polyline3D') at least two points; [Polygon3D](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Geometry3DType.Polygon3D 'DiGi\.GLTF\.Constants\.Geometry3DType\.Polygon3D') at least three coplanar, non-collinear points; [Rectangle3D](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Geometry3DType.Rectangle3D 'DiGi\.GLTF\.Constants\.Geometry3DType\.Rectangle3D') and [PolygonalFace3DRectangle](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Geometry3DType.PolygonalFace3DRectangle 'DiGi\.GLTF\.Constants\.Geometry3DType\.PolygonalFace3DRectangle')[plane](DiGi.GLTF.md#DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).plane 'DiGi\.GLTF\.Create\.Geometry3D\(string, System\.Collections\.Generic\.IEnumerable\<DiGi\.Geometry\.Spatial\.Classes\.Point3D\>, DiGi\.Geometry\.Spatial\.Classes\.Plane, DiGi\.Geometry\.Spatial\.Classes\.Vector3D, DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, double\)\.plane') and two opposite corners (projected onto the plane); [Triangle3D](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Geometry3DType.Triangle3D 'DiGi\.GLTF\.Constants\.Geometry3DType\.Triangle3D') three non-collinear points; [Plane](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Geometry3DType.Plane 'DiGi\.GLTF\.Constants\.Geometry3DType\.Plane') the first of: a planar [source](DiGi.GLTF.md#DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).source 'DiGi\.GLTF\.Create\.Geometry3D\(string, System\.Collections\.Generic\.IEnumerable\<DiGi\.Geometry\.Spatial\.Classes\.Point3D\>, DiGi\.Geometry\.Spatial\.Classes\.Plane, DiGi\.Geometry\.Spatial\.Classes\.Vector3D, DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, double\)\.source'), three non-collinear points (the origin, a point on the X axis and a point on the positive Y side), one point and [vector3D](DiGi.GLTF.md#DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).vector3D 'DiGi\.GLTF\.Create\.Geometry3D\(string, System\.Collections\.Generic\.IEnumerable\<DiGi\.Geometry\.Spatial\.Classes\.Point3D\>, DiGi\.Geometry\.Spatial\.Classes\.Plane, DiGi\.Geometry\.Spatial\.Classes\.Vector3D, DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, double\)\.vector3D') as the normal, [plane](DiGi.GLTF.md#DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).plane 'DiGi\.GLTF\.Create\.Geometry3D\(string, System\.Collections\.Generic\.IEnumerable\<DiGi\.Geometry\.Spatial\.Classes\.Point3D\>, DiGi\.Geometry\.Spatial\.Classes\.Plane, DiGi\.Geometry\.Spatial\.Classes\.Vector3D, DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, double\)\.plane') moved to the first point when one is given; [PolygonalFace3D](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Geometry3DType.PolygonalFace3D 'DiGi\.GLTF\.Constants\.Geometry3DType\.PolygonalFace3D') a closed planar [source](DiGi.GLTF.md#DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).source 'DiGi\.GLTF\.Create\.Geometry3D\(string, System\.Collections\.Generic\.IEnumerable\<DiGi\.Geometry\.Spatial\.Classes\.Point3D\>, DiGi\.Geometry\.Spatial\.Classes\.Plane, DiGi\.Geometry\.Spatial\.Classes\.Vector3D, DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, double\)\.source'), or at least three points (projected onto [plane](DiGi.GLTF.md#DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).plane 'DiGi\.GLTF\.Create\.Geometry3D\(string, System\.Collections\.Generic\.IEnumerable\<DiGi\.Geometry\.Spatial\.Classes\.Point3D\>, DiGi\.Geometry\.Spatial\.Classes\.Plane, DiGi\.Geometry\.Spatial\.Classes\.Vector3D, DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, double\)\.plane') when it is given, otherwise coplanar); [PolygonalFaceExtrusion](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Geometry3DType.PolygonalFaceExtrusion 'DiGi\.GLTF\.Constants\.Geometry3DType\.PolygonalFaceExtrusion') a polygonal face or closed planar polygon [source](DiGi.GLTF.md#DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).source 'DiGi\.GLTF\.Create\.Geometry3D\(string, System\.Collections\.Generic\.IEnumerable\<DiGi\.Geometry\.Spatial\.Classes\.Point3D\>, DiGi\.Geometry\.Spatial\.Classes\.Plane, DiGi\.Geometry\.Spatial\.Classes\.Vector3D, DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, double\)\.source') and [vector3D](DiGi.GLTF.md#DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).vector3D 'DiGi\.GLTF\.Create\.Geometry3D\(string, System\.Collections\.Generic\.IEnumerable\<DiGi\.Geometry\.Spatial\.Classes\.Point3D\>, DiGi\.Geometry\.Spatial\.Classes\.Plane, DiGi\.Geometry\.Spatial\.Classes\.Vector3D, DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, double\)\.vector3D'); [Box](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Geometry3DType.Box 'DiGi\.GLTF\.Constants\.Geometry3DType\.Box')[plane](DiGi.GLTF.md#DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).plane 'DiGi\.GLTF\.Create\.Geometry3D\(string, System\.Collections\.Generic\.IEnumerable\<DiGi\.Geometry\.Spatial\.Classes\.Point3D\>, DiGi\.Geometry\.Spatial\.Classes\.Plane, DiGi\.Geometry\.Spatial\.Classes\.Vector3D, DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, double\)\.plane'), two opposite corners and the component of [vector3D](DiGi.GLTF.md#DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).vector3D 'DiGi\.GLTF\.Create\.Geometry3D\(string, System\.Collections\.Generic\.IEnumerable\<DiGi\.Geometry\.Spatial\.Classes\.Point3D\>, DiGi\.Geometry\.Spatial\.Classes\.Plane, DiGi\.Geometry\.Spatial\.Classes\.Vector3D, DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, double\)\.vector3D') along the plane normal as the height.

```csharp
public static DiGi.Geometry.Spatial.Interfaces.IGeometry3D? Geometry3D(string? type, System.Collections.Generic.IEnumerable<DiGi.Geometry.Spatial.Classes.Point3D>? point3Ds, DiGi.Geometry.Spatial.Classes.Plane? plane, DiGi.Geometry.Spatial.Classes.Vector3D? vector3D, DiGi.Geometry.Spatial.Interfaces.IGeometry3D? source, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).type'></a>

`type` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The type to create, one of the [Geometry3DType](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Geometry3DType 'DiGi\.GLTF\.Constants\.Geometry3DType') names \(case\-sensitive\)\.

<a name='DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).point3Ds'></a>

`point3Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The picked points in world coordinates; null entries are skipped\. This value can be null\.

<a name='DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).plane'></a>

`plane` [DiGi\.Geometry\.Spatial\.Classes\.Plane](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.plane 'DiGi\.Geometry\.Spatial\.Classes\.Plane')

The work [DiGi\.Geometry\.Spatial\.Classes\.Plane](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.plane 'DiGi\.Geometry\.Spatial\.Classes\.Plane') for the types drawn on a plane\. This value can be null\.

<a name='DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).vector3D'></a>

`vector3D` [DiGi\.Geometry\.Spatial\.Classes\.Vector3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.vector3d 'DiGi\.Geometry\.Spatial\.Classes\.Vector3D')

The direction, normal or extrusion [DiGi\.Geometry\.Spatial\.Classes\.Vector3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.vector3d 'DiGi\.Geometry\.Spatial\.Classes\.Vector3D')\. This value can be null\.

<a name='DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).source'></a>

`source` [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D')

The existing geometry the new one is made from\. This value can be null\.

<a name='DiGi.GLTF.Create.Geometry3D(string,System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Classes.Plane,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used to reject degenerate input\.

#### Returns
[DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D')  
The new [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D'), or null when the type is unknown or the input is missing or degenerate \(coincident, collinear or non\-coplanar points, a zero vector\)\.

<a name='DiGi.GLTF.Create.GLTFBatches(thisDiGi.GLTF.Classes.GLTFScene,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFBatchEntry_)'></a>

## Create\.GLTFBatches\(this GLTFScene, List\<GLTFBatchEntry\>\) Method

Merges the node geometry of the specified [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') into a minimal set of [GLTFBatch](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatch 'DiGi\.GLTF\.Classes\.GLTFBatch') draw units\.

Surfaces go into one opaque and one alpha-blended triangle batch (batch indices 0 and 1, or 0 when only one exists), followed by one line batch per (alpha mode, thickness) and one point batch per (alpha mode, size). Per-object styling is baked into vertex colors and per-object identity is encoded as a per-vertex object id, so thousands of objects render with a few WebGL draw calls while remaining individually selectable. Each part of an object occupies a contiguous vertex and index range recorded in the [Ranges](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatchEntry.Ranges 'DiGi\.GLTF\.Classes\.GLTFBatchEntry\.Ranges') of its entry.

```csharp
public static System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFBatch>? GLTFBatches(this DiGi.GLTF.Classes.GLTFScene? gLTFScene, out System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFBatchEntry> gLTFBatchEntries);
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFBatches(thisDiGi.GLTF.Classes.GLTFScene,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFBatchEntry_).gLTFScene'></a>

`gLTFScene` [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene')

The [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') to be batched\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFBatches(thisDiGi.GLTF.Classes.GLTFScene,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFBatchEntry_).gLTFBatchEntries'></a>

`gLTFBatchEntries` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFBatchEntry](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatchEntry 'DiGi\.GLTF\.Classes\.GLTFBatchEntry')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The identity entries of all batched objects; the list index of an entry is the object id encoded in the vertex attribute\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFBatch](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatch 'DiGi\.GLTF\.Classes\.GLTFBatch')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of [GLTFBatch](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatch 'DiGi\.GLTF\.Classes\.GLTFBatch') instances \(opaque triangles, blended triangles, lines, points\), or null if the scene has no valid geometry\.

<a name='DiGi.GLTF.Create.GLTFLights()'></a>

## Create\.GLTFLights\(\) Method

Creates the default [GLTFLight](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight 'DiGi\.GLTF\.Classes\.GLTFLight') configuration: an ambient light and a directional sun light\.

The directional light is named Sun so its direction can be recalculated dynamically, for example to simulate the sun position during the day.

```csharp
public static System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFLight> GLTFLights();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFLight](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight 'DiGi\.GLTF\.Classes\.GLTFLight')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of [GLTFLight](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight 'DiGi\.GLTF\.Classes\.GLTFLight') instances with the default lighting configuration\.

<a name='DiGi.GLTF.Create.GLTFLineSet(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Interfaces.ISegmentable3D_,DiGi.Core.Classes.Color,double,double)'></a>

## Create\.GLTFLineSet\(this IEnumerable\<ISegmentable3D\>, Color, double, double\) Method

Creates a [GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet') from the segments of the specified [DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.isegmentable3d 'DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D') instances\.

```csharp
public static DiGi.GLTF.Classes.GLTFLineSet? GLTFLineSet(this System.Collections.Generic.IEnumerable<DiGi.Geometry.Spatial.Interfaces.ISegmentable3D>? segmentable3Ds, DiGi.Core.Classes.Color? color, double opacity, double thickness);
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFLineSet(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Interfaces.ISegmentable3D_,DiGi.Core.Classes.Color,double,double).segmentable3Ds'></a>

`segmentable3Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.isegmentable3d 'DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.isegmentable3d 'DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D') instances whose segments form the set\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFLineSet(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Interfaces.ISegmentable3D_,DiGi.Core.Classes.Color,double,double).color'></a>

`color` [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

The [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color') of the lines\. If this value is null, the colour of the node is used\.

<a name='DiGi.GLTF.Create.GLTFLineSet(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Interfaces.ISegmentable3D_,DiGi.Core.Classes.Color,double,double).opacity'></a>

`opacity` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The opacity of the lines where 1 is fully opaque and 0 is fully transparent\.

<a name='DiGi.GLTF.Create.GLTFLineSet(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Interfaces.ISegmentable3D_,DiGi.Core.Classes.Color,double,double).thickness'></a>

`thickness` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The line thickness in screen pixels; [System\.Double\.NaN](https://learn.microsoft.com/en-us/dotnet/api/system.double.nan 'System\.Double\.NaN') or a value less than or equal to 0 means the viewer default\.

#### Returns
[GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet')  
A [GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet'), or null when there are no segments\.

<a name='DiGi.GLTF.Create.GLTFLineSet(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Interfaces.ISegmentable3D_,DiGi.Geometry.Visual.Core.Interfaces.ICurveAppearance)'></a>

## Create\.GLTFLineSet\(this IEnumerable\<ISegmentable3D\>, ICurveAppearance\) Method

Creates a [GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet') from the segments of the specified [DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.isegmentable3d 'DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D') instances styled by an [DiGi\.Geometry\.Visual\.Core\.Interfaces\.ICurveAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.icurveappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.ICurveAppearance'): its Color, Opacity and Thickness\.

```csharp
public static DiGi.GLTF.Classes.GLTFLineSet? GLTFLineSet(this System.Collections.Generic.IEnumerable<DiGi.Geometry.Spatial.Interfaces.ISegmentable3D>? segmentable3Ds, DiGi.Geometry.Visual.Core.Interfaces.ICurveAppearance? curveAppearance);
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFLineSet(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Interfaces.ISegmentable3D_,DiGi.Geometry.Visual.Core.Interfaces.ICurveAppearance).segmentable3Ds'></a>

`segmentable3Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.isegmentable3d 'DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.isegmentable3d 'DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D') instances whose segments form the set\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFLineSet(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Interfaces.ISegmentable3D_,DiGi.Geometry.Visual.Core.Interfaces.ICurveAppearance).curveAppearance'></a>

`curveAppearance` [DiGi\.Geometry\.Visual\.Core\.Interfaces\.ICurveAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.icurveappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.ICurveAppearance')

The [DiGi\.Geometry\.Visual\.Core\.Interfaces\.ICurveAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.icurveappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.ICurveAppearance') of the lines\. If this value is null, the node colour, full opacity and the viewer default thickness are used\.

#### Returns
[GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet')  
A [GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet'), or null when there are no segments or the appearance is not visible\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Classes.Mesh3D,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_,string,string,DiGi.Core.Classes.Color,double,string)'></a>

## Create\.GLTFNode\(this Mesh3D, IEnumerable\<GLTFLineSet\>, IEnumerable\<GLTFPointSet\>, string, string, Color, double, string\) Method

Creates a [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') from a surface part, line sets and point sets\.

```csharp
public static DiGi.GLTF.Classes.GLTFNode? GLTFNode(this DiGi.Geometry.Spatial.Classes.Mesh3D? mesh3D, System.Collections.Generic.IEnumerable<DiGi.GLTF.Classes.GLTFLineSet?>? gLTFLineSets, System.Collections.Generic.IEnumerable<DiGi.GLTF.Classes.GLTFPointSet?>? gLTFPointSets, string? name, string? reference, DiGi.Core.Classes.Color? color, double opacity, string? properties);
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Classes.Mesh3D,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_,string,string,DiGi.Core.Classes.Color,double,string).mesh3D'></a>

`mesh3D` [DiGi\.Geometry\.Spatial\.Classes\.Mesh3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.mesh3d 'DiGi\.Geometry\.Spatial\.Classes\.Mesh3D')

The triangulated [Mesh3D\(this IGeometry3D, double\)](DiGi.GLTF.md#DiGi.GLTF.Create.Mesh3D(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,double) 'DiGi\.GLTF\.Create\.Mesh3D\(this DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, double\)') surface of the node\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Classes.Mesh3D,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_,string,string,DiGi.Core.Classes.Color,double,string).gLTFLineSets'></a>

`gLTFLineSets` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet') instances of the node; null entries are skipped\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Classes.Mesh3D,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_,string,string,DiGi.Core.Classes.Color,double,string).gLTFPointSets'></a>

`gLTFPointSets` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet') instances of the node; null entries are skipped\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Classes.Mesh3D,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_,string,string,DiGi.Core.Classes.Color,double,string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the node\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Classes.Mesh3D,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_,string,string,DiGi.Core.Classes.Color,double,string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique reference identifying the source object of the node\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Classes.Mesh3D,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_,string,string,DiGi.Core.Classes.Color,double,string).color'></a>

`color` [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

The [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color') of the surface, also used by sets without a colour\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Classes.Mesh3D,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_,string,string,DiGi.Core.Classes.Color,double,string).opacity'></a>

`opacity` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The opacity of the surface where 1 is fully opaque and 0 is fully transparent\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Classes.Mesh3D,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_,string,string,DiGi.Core.Classes.Color,double,string).properties'></a>

`properties` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON string with the properties of the source object\. This value can be null\.

#### Returns
[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')  
A [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode'), or null when it would have no surface, no line set and no point set\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,string,string,string,double)'></a>

## Create\.GLTFNode\(this IGeometry3D, IAppearance, string, string, string, double\) Method

Creates one [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') from 3D geometry styled by an optional [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.iappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance'), in WORLD coordinates\.

Surfaces ([Mesh3D\(this IGeometry3D, double\)](DiGi.GLTF.md#DiGi.GLTF.Create.Mesh3D(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,double) 'DiGi\.GLTF\.Create\.Mesh3D\(this DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, double\)'), [DiGi\.Geometry\.Spatial\.Classes\.Polyhedron](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polyhedron 'DiGi\.Geometry\.Spatial\.Classes\.Polyhedron'), [DiGi\.Geometry\.Spatial\.Classes\.PolygonalFaceExtrusion](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polygonalfaceextrusion 'DiGi\.Geometry\.Spatial\.Classes\.PolygonalFaceExtrusion'), [DiGi\.Geometry\.Spatial\.Interfaces\.IPolygonalFace3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.ipolygonalface3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IPolygonalFace3D')) become the node surface, with edge line sets when the appearance asks for them: [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IFaceAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ifaceappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IFaceAppearance') external and internal edges, [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IMeshAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.imeshappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IMeshAppearance') boundary and auxiliary edges, [DiGi\.Geometry\.Visual\.Core\.Interfaces\.ISurfaceAppearance\.CurveAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.isurfaceappearance.curveappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.ISurfaceAppearance\.CurveAppearance') face edges. Curves ([DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.isegmentable3d 'DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D'), closed [DiGi\.Geometry\.Spatial\.Interfaces\.IPolygonal3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.ipolygonal3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IPolygonal3D') included) become an outline line set, plus a point set on their vertices when an [DiGi\.Geometry\.Visual\.Core\.Interfaces\.ICurveAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.icurveappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.ICurveAppearance') has a point appearance. An infinite [DiGi\.Geometry\.Spatial\.Classes\.Line3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.line3d 'DiGi\.Geometry\.Spatial\.Classes\.Line3D') becomes a line set of one segment centred on its origin along its direction, [Line3DLength](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Default.Line3DLength 'DiGi\.GLTF\.Constants\.Default\.Line3DLength') long, its opacity multiplied by [Line3DOpacity](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Default.Line3DOpacity 'DiGi\.GLTF\.Constants\.Default\.Line3DOpacity'). A [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') becomes a point set. With no appearance, surfaces use [SurfaceColor](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Default.SurfaceColor 'DiGi\.GLTF\.Constants\.Default\.SurfaceColor') and curves and points [CurveColor](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Default.CurveColor 'DiGi\.GLTF\.Constants\.Default\.CurveColor'). The thickness of an [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IPointAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ipointappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IPointAppearance') is the line thickness or point size in screen pixels.

```csharp
public static DiGi.GLTF.Classes.GLTFNode? GLTFNode(this DiGi.Geometry.Spatial.Interfaces.IGeometry3D? geometry3D, DiGi.Geometry.Visual.Core.Interfaces.IAppearance? appearance, string? name, string? reference, string? properties, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,string,string,string,double).geometry3D'></a>

`geometry3D` [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D')

The [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D') in world coordinates\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,string,string,string,double).appearance'></a>

`appearance` [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.iappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance')

The [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.iappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance') styling the geometry\. If this value is null, default colours are used\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,string,string,string,double).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the node\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,string,string,string,double).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique reference identifying the source object of the node\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,string,string,string,double).properties'></a>

`properties` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON string with the properties of the source object\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,string,string,string,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during triangulation\.

#### Returns
[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')  
A [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode'), or null when the geometry is null or not supported, or the appearance is not visible\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Core.Classes.Color,double,string,double)'></a>

## Create\.GLTFNode\(this IGeometry3D, string, string, Color, double, string, double\) Method

Creates a [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') from the specified [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D') by triangulating the geometry and applying the given styling\.

```csharp
public static DiGi.GLTF.Classes.GLTFNode? GLTFNode(this DiGi.Geometry.Spatial.Interfaces.IGeometry3D? geometry3D, string? name=null, string? reference=null, DiGi.Core.Classes.Color? color=null, double opacity=1.0, string? properties=null, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Core.Classes.Color,double,string,double).geometry3D'></a>

`geometry3D` [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D')

The [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D') to be converted\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Core.Classes.Color,double,string,double).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the node\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Core.Classes.Color,double,string,double).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique reference identifying the source object of the node\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Core.Classes.Color,double,string,double).color'></a>

`color` [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

The [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color') used to render the node\. If this value is null, the default color is used\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Core.Classes.Color,double,string,double).opacity'></a>

`opacity` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The opacity of the node where 1 is fully opaque and 0 is fully transparent\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Core.Classes.Color,double,string,double).properties'></a>

`properties` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON string with the properties of the source object\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Core.Classes.Color,double,string,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during triangulation\.

#### Returns
[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')  
A [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') holding the triangulated geometry, or null if the geometry is null or not supported\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Core.Interfaces.ISerializableObject,string,string,double)'></a>

## Create\.GLTFNodes\(this ISerializableObject, string, string, double\) Method

Converts any object accepted by [IsGLTFConvertible\(this Type\)](DiGi.GLTF.md#DiGi.GLTF.Query.IsGLTFConvertible(thisSystem.Type) 'DiGi\.GLTF\.Query\.IsGLTFConvertible\(this System\.Type\)') to [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances in WORLD coordinates, choosing the most specific conversion: [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') pass\-through, [View3D\(this IEnumerable&lt;JsonNode&gt;, string, CancellationToken\)](DiGi.GLTF.md#DiGi.GLTF.Create.View3D(thisSystem.Collections.Generic.IEnumerable_System.Text.Json.Nodes.JsonNode_,string,System.Threading.CancellationToken) 'DiGi\.GLTF\.Create\.View3D\(this System\.Collections\.Generic\.IEnumerable\<System\.Text\.Json\.Nodes\.JsonNode\>, string, System\.Threading\.CancellationToken\)') \(each object referenced by its Guid\), [View3DObject\(this IGeometry3D, string, string, IAppearance, Dictionary&lt;string,string&gt;\)](DiGi.GLTF.md#DiGi.GLTF.Create.View3DObject(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,System.Collections.Generic.Dictionary_string,string_) 'DiGi\.GLTF\.Create\.View3DObject\(this DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, string, string, DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance, System\.Collections\.Generic\.Dictionary\<string,string\>\)'), [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject'), [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualCollection](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualcollection 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualCollection'), [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisual 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual'), [DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.object.core.interfaces.igeometryobject 'DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject'), [DiGi\.Geometry\.Planar\.Interfaces\.IGeometry2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.igeometry2d 'DiGi\.Geometry\.Planar\.Interfaces\.IGeometry2D'), [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D')\.

Curves are outlines and closed polygons are not filled. The registered [IGLTFNodeConverter](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFNodeConverter 'DiGi\.GLTF\.Interfaces\.IGLTFNodeConverter') path ([ToGLTF\_GLTFNodes\(this ISerializableObject, double\)](DiGi.GLTF.md#DiGi.GLTF.Convert.ToGLTF_GLTFNodes(thisDiGi.Core.Interfaces.ISerializableObject,double) 'DiGi\.GLTF\.Convert\.ToGLTF\_GLTFNodes\(this DiGi\.Core\.Interfaces\.ISerializableObject, double\)')) is not used.

```csharp
public static System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFNode>? GLTFNodes(this DiGi.Core.Interfaces.ISerializableObject? serializableObject, string? reference, string? properties, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Core.Interfaces.ISerializableObject,string,string,double).serializableObject'></a>

`serializableObject` [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')

The object to convert\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Core.Interfaces.ISerializableObject,string,string,double).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique reference identifying the source object\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Core.Interfaces.ISerializableObject,string,string,double).properties'></a>

`properties` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON string with the properties of the source object\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Core.Interfaces.ISerializableObject,string,string,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during triangulation\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances, or null when the object is null, hidden or cannot be drawn\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Object.Core.Interfaces.IGeometryObject,string,string,double)'></a>

## Create\.GLTFNodes\(this IGeometryObject, string, string, double\) Method

Converts the geometry of an [DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.object.core.interfaces.igeometryobject 'DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject') \(read through [DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.object.core.interfaces.igeometryobject-1 'DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject\`1')\) to [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances in WORLD coordinates with default colours\.

```csharp
public static System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFNode>? GLTFNodes(this DiGi.Geometry.Object.Core.Interfaces.IGeometryObject? geometryObject, string? reference, string? properties, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Object.Core.Interfaces.IGeometryObject,string,string,double).geometryObject'></a>

`geometryObject` [DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.object.core.interfaces.igeometryobject 'DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject')

The [DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.object.core.interfaces.igeometryobject 'DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject') to convert\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Object.Core.Interfaces.IGeometryObject,string,string,double).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique reference identifying the source object\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Object.Core.Interfaces.IGeometryObject,string,string,double).properties'></a>

`properties` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON string with the properties of the source object\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Object.Core.Interfaces.IGeometryObject,string,string,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during triangulation\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list with one [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') named after the object type, or null when the object has no supported geometry\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Planar.Interfaces.IGeometry2D,string,string,double)'></a>

## Create\.GLTFNodes\(this IGeometry2D, string, string, double\) Method

Converts 2D geometry to [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances in WORLD coordinates: the geometry is placed on the plane z = 0, then converted like 3D geometry\.

```csharp
public static System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFNode>? GLTFNodes(this DiGi.Geometry.Planar.Interfaces.IGeometry2D? geometry2D, string? reference, string? properties, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Planar.Interfaces.IGeometry2D,string,string,double).geometry2D'></a>

`geometry2D` [DiGi\.Geometry\.Planar\.Interfaces\.IGeometry2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.igeometry2d 'DiGi\.Geometry\.Planar\.Interfaces\.IGeometry2D')

The [DiGi\.Geometry\.Planar\.Interfaces\.IGeometry2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.igeometry2d 'DiGi\.Geometry\.Planar\.Interfaces\.IGeometry2D') to convert\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Planar.Interfaces.IGeometry2D,string,string,double).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique reference identifying the source object\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Planar.Interfaces.IGeometry2D,string,string,double).properties'></a>

`properties` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON string with the properties of the source object\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Planar.Interfaces.IGeometry2D,string,string,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during triangulation\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list with one [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') named after the 2D geometry type, or null when the geometry is null or not supported\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,double)'></a>

## Create\.GLTFNodes\(this IGeometry3D, string, string, double\) Method

Converts 3D geometry to [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances in WORLD coordinates with default colours\.

Surfaces are filled; curves, closed [DiGi\.Geometry\.Spatial\.Interfaces\.IPolygonal3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.ipolygonal3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IPolygonal3D') included, are drawn as outlines; an infinite [DiGi\.Geometry\.Spatial\.Classes\.Line3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.line3d 'DiGi\.Geometry\.Spatial\.Classes\.Line3D') as a segment [Line3DLength](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Default.Line3DLength 'DiGi\.GLTF\.Constants\.Default\.Line3DLength') long, as in the `View3D` path; points as points (see [GLTFNode\(this IGeometry3D, IAppearance, string, string, string, double\)](DiGi.GLTF.md#DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,string,string,string,double) 'DiGi\.GLTF\.Create\.GLTFNode\(this DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance, string, string, string, double\)')). Unlike [GLTFNode\(this IGeometry3D, string, string, Color, double, string, double\)](DiGi.GLTF.md#DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Core.Classes.Color,double,string,double) 'DiGi\.GLTF\.Create\.GLTFNode\(this DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, string, string, DiGi\.Core\.Classes\.Color, double, string, double\)'), a closed polygon is not filled.

```csharp
public static System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFNode>? GLTFNodes(this DiGi.Geometry.Spatial.Interfaces.IGeometry3D? geometry3D, string? reference, string? properties, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,double).geometry3D'></a>

`geometry3D` [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D')

The [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D') to convert\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,double).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique reference identifying the source object\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,double).properties'></a>

`properties` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON string with the properties of the source object\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during triangulation\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list with one [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') named after the geometry type, or null when the geometry is null or not supported\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Visual.Core.Interfaces.IVisual,string,string,double)'></a>

## Create\.GLTFNodes\(this IVisual, string, string, double\) Method

Converts an [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisual 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual') to [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances in WORLD coordinates, keeping its appearance \(colour, opacity, thickness, edge appearances\)\.

2D geometry is placed on the plane z = 0. All parts of one visual (surface, edges, vertices) form one node. An [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualCollection](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualcollection 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualCollection') gives one node per visual.

```csharp
public static System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFNode>? GLTFNodes(this DiGi.Geometry.Visual.Core.Interfaces.IVisual? visual, string? reference, string? properties, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Visual.Core.Interfaces.IVisual,string,string,double).visual'></a>

`visual` [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisual 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual')

The [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisual 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual') to convert\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Visual.Core.Interfaces.IVisual,string,string,double).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique reference identifying the source object\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Visual.Core.Interfaces.IVisual,string,string,double).properties'></a>

`properties` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON string with the properties of the source object\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Visual.Core.Interfaces.IVisual,string,string,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during triangulation\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances, or null when the visual is null, hidden or its geometry is not supported\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualCollection,string,string,double)'></a>

## Create\.GLTFNodes\(this IVisualCollection, string, string, double\) Method

Converts every [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisual 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual') of an [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualCollection](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualcollection 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualCollection') to [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances in WORLD coordinates\.

The visual at index i gets the reference "<reference>/<i>" and its own JSON as properties, so every node is selectable on its own.

```csharp
public static System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFNode>? GLTFNodes(this DiGi.Geometry.Visual.Core.Interfaces.IVisualCollection? visualCollection, string? reference, string? properties, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualCollection,string,string,double).visualCollection'></a>

`visualCollection` [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualCollection](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualcollection 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualCollection')

The [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualCollection](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualcollection 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualCollection') to convert\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualCollection,string,string,double).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique reference identifying the collection\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualCollection,string,string,double).properties'></a>

`properties` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON string with the properties of the collection; not used for the nodes, which carry the JSON of their own visual\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualCollection,string,string,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during triangulation\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances, or null when the collection is null or nothing in it can be drawn\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualObject,string,string,double)'></a>

## Create\.GLTFNodes\(this IVisualObject, string, string, double\) Method

Converts the visual of an [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject') to [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances in WORLD coordinates\.

When [properties](DiGi.GLTF.md#DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualObject,string,string,double).properties 'DiGi\.GLTF\.Create\.GLTFNodes\(this DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject, string, string, double\)\.properties') is null, the nodes carry the JSON of the object the visual displays ([SourceObject\(this IVisualObject\)](DiGi.GLTF.md#DiGi.GLTF.Query.SourceObject(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualObject) 'DiGi\.GLTF\.Query\.SourceObject\(this DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject\)')), or of the visual object itself when it has none.

```csharp
public static System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFNode>? GLTFNodes(this DiGi.Geometry.Visual.Core.Interfaces.IVisualObject? visualObject, string? reference, string? properties, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualObject,string,string,double).visualObject'></a>

`visualObject` [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject')

The [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject') to convert\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualObject,string,string,double).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique reference identifying the source object\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualObject,string,string,double).properties'></a>

`properties` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON string with the properties shown for the nodes; null to use the displayed object\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualObject,string,string,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during triangulation\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances, or null when the visual object is null, has no visual or nothing can be drawn\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.GLTF.Classes.View3DObject,string,string,double)'></a>

## Create\.GLTFNodes\(this View3DObject, string, string, double\) Method

Converts a [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') to [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances in WORLD coordinates, honouring its [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.iappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance')\.

The geometry is drawn by [GLTFNode\(this IGeometry3D, IAppearance, string, string, string, double\)](DiGi.GLTF.md#DiGi.GLTF.Create.GLTFNode(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,string,string,string,double) 'DiGi\.GLTF\.Create\.GLTFNode\(this DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance, string, string, string, double\)'), an infinite [DiGi\.Geometry\.Spatial\.Classes\.Line3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.line3d 'DiGi\.Geometry\.Spatial\.Classes\.Line3D') as a segment [Line3DLength](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Default.Line3DLength 'DiGi\.GLTF\.Constants\.Default\.Line3DLength') long; a [DiGi\.Geometry\.Spatial\.Classes\.Plane](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.plane 'DiGi\.Geometry\.Spatial\.Classes\.Plane') is drawn as one node holding a point at its origin and three segments along its X, Y and Z axes coloured red, green and blue, each [PlaneAxisLength](DiGi.GLTF.Constants.md#DiGi.GLTF.Constants.Default.PlaneAxisLength 'DiGi\.GLTF\.Constants\.Default\.PlaneAxisLength') long. The node is named after the geometry type.

```csharp
public static System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFNode>? GLTFNodes(this DiGi.GLTF.Classes.View3DObject? view3DObject, string? reference, string? properties, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.GLTF.Classes.View3DObject,string,string,double).view3DObject'></a>

`view3DObject` [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')

The [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') to convert\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.GLTF.Classes.View3DObject,string,string,double).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique reference of the nodes; null uses the [DiGi\.Core\.Classes\.GuidObject\.Guid](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject.guid 'DiGi\.Core\.Classes\.GuidObject\.Guid') of the object\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.GLTF.Classes.View3DObject,string,string,double).properties'></a>

`properties` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON string with the properties shown for the nodes; null uses the JSON of the object \(name, layer and user text included\)\.

<a name='DiGi.GLTF.Create.GLTFNodes(thisDiGi.GLTF.Classes.View3DObject,string,string,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during triangulation\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list with one [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode'), or null when the object is null, has no supported geometry or its appearance is not visible\.

<a name='DiGi.GLTF.Create.GLTFPointSet(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Core.Classes.Color,double,double)'></a>

## Create\.GLTFPointSet\(this IEnumerable\<Point3D\>, Color, double, double\) Method

Creates a [GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet') from the specified points\.

```csharp
public static DiGi.GLTF.Classes.GLTFPointSet? GLTFPointSet(this System.Collections.Generic.IEnumerable<DiGi.Geometry.Spatial.Classes.Point3D>? point3Ds, DiGi.Core.Classes.Color? color, double opacity, double size);
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFPointSet(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Core.Classes.Color,double,double).point3Ds'></a>

`point3Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') instances of the set\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFPointSet(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Core.Classes.Color,double,double).color'></a>

`color` [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

The [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color') of the points\. If this value is null, the colour of the node is used\.

<a name='DiGi.GLTF.Create.GLTFPointSet(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Core.Classes.Color,double,double).opacity'></a>

`opacity` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The opacity of the points where 1 is fully opaque and 0 is fully transparent\.

<a name='DiGi.GLTF.Create.GLTFPointSet(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Core.Classes.Color,double,double).size'></a>

`size` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The point size in screen pixels; [System\.Double\.NaN](https://learn.microsoft.com/en-us/dotnet/api/system.double.nan 'System\.Double\.NaN') or a value less than or equal to 0 means the viewer default\.

#### Returns
[GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet')  
A [GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet'), or null when there are no points\.

<a name='DiGi.GLTF.Create.GLTFPointSet(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Visual.Core.Interfaces.IPointAppearance)'></a>

## Create\.GLTFPointSet\(this IEnumerable\<Point3D\>, IPointAppearance\) Method

Creates a [GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet') from the specified points styled by an [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IPointAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ipointappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IPointAppearance'): its Color, Opacity and Thickness \(the point size\)\.

```csharp
public static DiGi.GLTF.Classes.GLTFPointSet? GLTFPointSet(this System.Collections.Generic.IEnumerable<DiGi.Geometry.Spatial.Classes.Point3D>? point3Ds, DiGi.Geometry.Visual.Core.Interfaces.IPointAppearance? pointAppearance);
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFPointSet(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Visual.Core.Interfaces.IPointAppearance).point3Ds'></a>

`point3Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') instances of the set\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFPointSet(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Visual.Core.Interfaces.IPointAppearance).pointAppearance'></a>

`pointAppearance` [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IPointAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ipointappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IPointAppearance')

The [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IPointAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ipointappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IPointAppearance') of the points\. If this value is null, the node colour, full opacity and the viewer default size are used\.

#### Returns
[GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet')  
A [GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet'), or null when there are no points or the appearance is not visible\.

<a name='DiGi.GLTF.Create.GLTFScene(thisDiGi.GLTF.Classes.View3D,double,System.Threading.CancellationToken)'></a>

## Create\.GLTFScene\(this View3D, double, CancellationToken\) Method

Creates a [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') from the objects of a [View3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3D 'DiGi\.GLTF\.Classes\.View3D') document\.

Each object is converted by [GLTFNodes\(this View3DObject, string, string, double\)](DiGi.GLTF.md#DiGi.GLTF.Create.GLTFNodes(thisDiGi.GLTF.Classes.View3DObject,string,string,double) 'DiGi\.GLTF\.Create\.GLTFNodes\(this DiGi\.GLTF\.Classes\.View3DObject, string, string, double\)'), so the reference of its node is its [DiGi\.Core\.Classes\.GuidObject\.Guid](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject.guid 'DiGi\.Core\.Classes\.GuidObject\.Guid'); objects that cannot be drawn are skipped. The scene takes the name and the [GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera') of the document; without a camera it frames the whole scene on load.

```csharp
public static DiGi.GLTF.Classes.GLTFScene? GLTFScene(this DiGi.GLTF.Classes.View3D? view3D, double tolerance=1E-06, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFScene(thisDiGi.GLTF.Classes.View3D,double,System.Threading.CancellationToken).view3D'></a>

`view3D` [View3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3D 'DiGi\.GLTF\.Classes\.View3D')

The [View3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3D 'DiGi\.GLTF\.Classes\.View3D') document\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFScene(thisDiGi.GLTF.Classes.View3D,double,System.Threading.CancellationToken).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during triangulation\.

<a name='DiGi.GLTF.Create.GLTFScene(thisDiGi.GLTF.Classes.View3D,double,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\.

#### Returns
[GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene')  
A [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene'), empty when nothing can be drawn, or null when [view3D](DiGi.GLTF.md#DiGi.GLTF.Create.GLTFScene(thisDiGi.GLTF.Classes.View3D,double,System.Threading.CancellationToken).view3D 'DiGi\.GLTF\.Create\.GLTFScene\(this DiGi\.GLTF\.Classes\.View3D, double, System\.Threading\.CancellationToken\)\.view3D') is null\.

<a name='DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_DiGi.Core.Interfaces.ISerializableObject_,string,DiGi.Core.Classes.Color,double)'></a>

## Create\.GLTFScene\(this IEnumerable\<ISerializableObject\>, string, Color, double\) Method

Creates a [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') from the specified [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject') instances\.

Objects are converted through [ToGLTF\_GLTFNodes\(this ISerializableObject, double\)](DiGi.GLTF.md#DiGi.GLTF.Convert.ToGLTF_GLTFNodes(thisDiGi.Core.Interfaces.ISerializableObject,double) 'DiGi\.GLTF\.Convert\.ToGLTF\_GLTFNodes\(this DiGi\.Core\.Interfaces\.ISerializableObject, double\)'): registered [IGLTFNodeConverter](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFNodeConverter 'DiGi\.GLTF\.Interfaces\.IGLTFNodeConverter') instances are consulted first, then [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') pass-through and raw [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D') triangulation. Unsupported objects are skipped.

```csharp
public static DiGi.GLTF.Classes.GLTFScene? GLTFScene(this System.Collections.Generic.IEnumerable<DiGi.Core.Interfaces.ISerializableObject>? serializableObjects, string? name=null, DiGi.Core.Classes.Color? color=null, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_DiGi.Core.Interfaces.ISerializableObject_,string,DiGi.Core.Classes.Color,double).serializableObjects'></a>

`serializableObjects` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject') instances to be displayed\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_DiGi.Core.Interfaces.ISerializableObject_,string,DiGi.Core.Classes.Color,double).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the scene\.

<a name='DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_DiGi.Core.Interfaces.ISerializableObject_,string,DiGi.Core.Classes.Color,double).color'></a>

`color` [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

The default [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color') applied to converted geometry\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_DiGi.Core.Interfaces.ISerializableObject_,string,DiGi.Core.Classes.Color,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during triangulation\.

#### Returns
[GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene')  
A [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') with geometry translated to the local origin, or null if [serializableObjects](DiGi.GLTF.md#DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_DiGi.Core.Interfaces.ISerializableObject_,string,DiGi.Core.Classes.Color,double).serializableObjects 'DiGi\.GLTF\.Create\.GLTFScene\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.Core\.Interfaces\.ISerializableObject\>, string, DiGi\.Core\.Classes\.Color, double\)\.serializableObjects') is null\.

<a name='DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFNode_,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera,DiGi.Geometry.Spatial.Classes.Point3D)'></a>

## Create\.GLTFScene\(this IEnumerable\<GLTFNode\>, string, IEnumerable\<GLTFLight\>, GLTFCamera, Point3D\) Method

Creates a [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') from the specified [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances by translating all geometry to a local origin \(0, 0, 0\)\.

The reference point removed from the geometry is calculated from the combined bounding box (its centroid in X and Y, its minimum in Z) and stored in [ReferencePoint](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene.ReferencePoint 'DiGi\.GLTF\.Classes\.GLTFScene\.ReferencePoint') so the original world coordinates can be restored. This avoids floating-point precision issues in WebGL rendering of large GIS coordinates.

```csharp
public static DiGi.GLTF.Classes.GLTFScene? GLTFScene(this System.Collections.Generic.IEnumerable<DiGi.GLTF.Classes.GLTFNode>? gLTFNodes, string? name=null, System.Collections.Generic.IEnumerable<DiGi.GLTF.Classes.GLTFLight>? gLTFLights=null, DiGi.GLTF.Classes.GLTFCamera? gLTFCamera=null, DiGi.Geometry.Spatial.Classes.Point3D? referencePointOverride=null);
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFNode_,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera,DiGi.Geometry.Spatial.Classes.Point3D).gLTFNodes'></a>

`gLTFNodes` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances holding geometry in world coordinates\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFNode_,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera,DiGi.Geometry.Spatial.Classes.Point3D).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the scene\.

<a name='DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFNode_,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera,DiGi.Geometry.Spatial.Classes.Point3D).gLTFLights'></a>

`gLTFLights` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[GLTFLight](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight 'DiGi\.GLTF\.Classes\.GLTFLight')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [GLTFLight](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight 'DiGi\.GLTF\.Classes\.GLTFLight') configuration of the scene\. If this value is null, default lighting \(ambient light and directional sun light\) is created\.

<a name='DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFNode_,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera,DiGi.Geometry.Spatial.Classes.Point3D).gLTFCamera'></a>

`gLTFCamera` [GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera')

The [GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera') of the scene\. If this value is null, a default automatically framing camera is created\.

<a name='DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFNode_,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera,DiGi.Geometry.Spatial.Classes.Point3D).referencePointOverride'></a>

`referencePointOverride` [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')

When non\-null, the [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') whose X, Y and Z replace the computed [ReferencePoint](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene.ReferencePoint 'DiGi\.GLTF\.Classes\.GLTFScene\.ReferencePoint')\.

#### Returns
[GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene')  
A [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') with geometry translated to the local origin, or null if [gLTFNodes](DiGi.GLTF.md#DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFNode_,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera,DiGi.Geometry.Spatial.Classes.Point3D).gLTFNodes 'DiGi\.GLTF\.Create\.GLTFScene\(this System\.Collections\.Generic\.IEnumerable\<DiGi\.GLTF\.Classes\.GLTFNode\>, string, System\.Collections\.Generic\.IEnumerable\<DiGi\.GLTF\.Classes\.GLTFLight\>, DiGi\.GLTF\.Classes\.GLTFCamera, DiGi\.Geometry\.Spatial\.Classes\.Point3D\)\.gLTFNodes') is null\.

<a name='DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_System.Text.Json.Nodes.JsonNode_,string,DiGi.GLTF.Classes.GLTFConversionSummary,double,System.Threading.CancellationToken)'></a>

## Create\.GLTFScene\(this IEnumerable\<JsonNode\>, string, GLTFConversionSummary, double, CancellationToken\) Method

Creates a [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') from JSON documents, drawing every geometry and visual object found anywhere in them\.

Each document is searched with `Core.Create.SerializableObjectMatches` for types accepted by [IsGLTFConvertible\(this Type\)](DiGi.GLTF.md#DiGi.GLTF.Query.IsGLTFConvertible(thisSystem.Type) 'DiGi\.GLTF\.Query\.IsGLTFConvertible\(this System\.Type\)'); each match is converted by [GLTFNodes\(this ISerializableObject, string, string, double\)](DiGi.GLTF.md#DiGi.GLTF.Create.GLTFNodes(thisDiGi.Core.Interfaces.ISerializableObject,string,string,double) 'DiGi\.GLTF\.Create\.GLTFNodes\(this DiGi\.Core\.Interfaces\.ISerializableObject, string, string, double\)') with the reference "<document index>:<JSON Pointer>", unique per object, and the object JSON as properties.

```csharp
public static DiGi.GLTF.Classes.GLTFScene? GLTFScene(this System.Collections.Generic.IEnumerable<System.Text.Json.Nodes.JsonNode?>? jsonNodes, string? name, out DiGi.GLTF.Classes.GLTFConversionSummary? gLTFConversionSummary, double tolerance=1E-06, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_System.Text.Json.Nodes.JsonNode_,string,DiGi.GLTF.Classes.GLTFConversionSummary,double,System.Threading.CancellationToken).jsonNodes'></a>

`jsonNodes` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The JSON documents; null entries keep their index\. This value can be null\.

<a name='DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_System.Text.Json.Nodes.JsonNode_,string,DiGi.GLTF.Classes.GLTFConversionSummary,double,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the scene\.

<a name='DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_System.Text.Json.Nodes.JsonNode_,string,DiGi.GLTF.Classes.GLTFConversionSummary,double,System.Threading.CancellationToken).gLTFConversionSummary'></a>

`gLTFConversionSummary` [GLTFConversionSummary](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFConversionSummary 'DiGi\.GLTF\.Classes\.GLTFConversionSummary')

The counts of drawn, not drawn and hidden objects; set whenever [jsonNodes](DiGi.GLTF.md#DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_System.Text.Json.Nodes.JsonNode_,string,DiGi.GLTF.Classes.GLTFConversionSummary,double,System.Threading.CancellationToken).jsonNodes 'DiGi\.GLTF\.Create\.GLTFScene\(this System\.Collections\.Generic\.IEnumerable\<System\.Text\.Json\.Nodes\.JsonNode\>, string, DiGi\.GLTF\.Classes\.GLTFConversionSummary, double, System\.Threading\.CancellationToken\)\.jsonNodes') is not null, also when nothing can be drawn\.

<a name='DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_System.Text.Json.Nodes.JsonNode_,string,DiGi.GLTF.Classes.GLTFConversionSummary,double,System.Threading.CancellationToken).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during triangulation\.

<a name='DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_System.Text.Json.Nodes.JsonNode_,string,DiGi.GLTF.Classes.GLTFConversionSummary,double,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\.

#### Returns
[GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene')  
A [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene'), or null when [jsonNodes](DiGi.GLTF.md#DiGi.GLTF.Create.GLTFScene(thisSystem.Collections.Generic.IEnumerable_System.Text.Json.Nodes.JsonNode_,string,DiGi.GLTF.Classes.GLTFConversionSummary,double,System.Threading.CancellationToken).jsonNodes 'DiGi\.GLTF\.Create\.GLTFScene\(this System\.Collections\.Generic\.IEnumerable\<System\.Text\.Json\.Nodes\.JsonNode\>, string, DiGi\.GLTF\.Classes\.GLTFConversionSummary, double, System\.Threading\.CancellationToken\)\.jsonNodes') is null or nothing can be drawn\.

<a name='DiGi.GLTF.Create.InstanceBuilder(thisSharpGLTF.Scenes.SceneBuilder,DiGi.Geometry.Visual.Core.Interfaces.IVisualObject)'></a>

## Create\.InstanceBuilder\(this SceneBuilder, IVisualObject\) Method

Creates an [InstanceBuilder\(this SceneBuilder, IVisualObject\)](DiGi.GLTF.md#DiGi.GLTF.Create.InstanceBuilder(thisSharpGLTF.Scenes.SceneBuilder,DiGi.Geometry.Visual.Core.Interfaces.IVisualObject) 'DiGi\.GLTF\.Create\.InstanceBuilder\(this SharpGLTF\.Scenes\.SceneBuilder, DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject\)') by converting a visual object to a GLTF mesh and adding it to the provided scene builder\.

```csharp
public static SharpGLTF.Scenes.InstanceBuilder? InstanceBuilder(this SharpGLTF.Scenes.SceneBuilder? sceneBuilder, DiGi.Geometry.Visual.Core.Interfaces.IVisualObject? visualObject);
```
#### Parameters

<a name='DiGi.GLTF.Create.InstanceBuilder(thisSharpGLTF.Scenes.SceneBuilder,DiGi.Geometry.Visual.Core.Interfaces.IVisualObject).sceneBuilder'></a>

`sceneBuilder` [SharpGLTF\.Scenes\.SceneBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.scenes.scenebuilder 'SharpGLTF\.Scenes\.SceneBuilder')

The [SceneBuilder\(this IEnumerable&lt;MeshBuilder&lt;VertexPosition,VertexColor1&gt;&gt;\)](DiGi.GLTF.md#DiGi.GLTF.Create.SceneBuilder(thisSystem.Collections.Generic.IEnumerable_SharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1__) 'DiGi\.GLTF\.Create\.SceneBuilder\(this System\.Collections\.Generic\.IEnumerable\<SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>\>\)') used to create the instance\. This parameter can be null\.

<a name='DiGi.GLTF.Create.InstanceBuilder(thisSharpGLTF.Scenes.SceneBuilder,DiGi.Geometry.Visual.Core.Interfaces.IVisualObject).visualObject'></a>

`visualObject` [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject')

The [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject') to be converted into a GLTF mesh and instanced\. This parameter can be null\.

#### Returns
[SharpGLTF\.Scenes\.InstanceBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.scenes.instancebuilder 'SharpGLTF\.Scenes\.InstanceBuilder')  
An [InstanceBuilder\(this SceneBuilder, IVisualObject\)](DiGi.GLTF.md#DiGi.GLTF.Create.InstanceBuilder(thisSharpGLTF.Scenes.SceneBuilder,DiGi.Geometry.Visual.Core.Interfaces.IVisualObject) 'DiGi\.GLTF\.Create\.InstanceBuilder\(this SharpGLTF\.Scenes\.SceneBuilder, DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject\)') representing the created instance in the scene, or null if either the [sceneBuilder](DiGi.GLTF.md#DiGi.GLTF.Create.InstanceBuilder(thisSharpGLTF.Scenes.SceneBuilder,DiGi.Geometry.Visual.Core.Interfaces.IVisualObject).sceneBuilder 'DiGi\.GLTF\.Create\.InstanceBuilder\(this SharpGLTF\.Scenes\.SceneBuilder, DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject\)\.sceneBuilder') or [visualObject](DiGi.GLTF.md#DiGi.GLTF.Create.InstanceBuilder(thisSharpGLTF.Scenes.SceneBuilder,DiGi.Geometry.Visual.Core.Interfaces.IVisualObject).visualObject 'DiGi\.GLTF\.Create\.InstanceBuilder\(this SharpGLTF\.Scenes\.SceneBuilder, DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject\)\.visualObject') is null, or if the conversion to a GLTF mesh fails\.

<a name='DiGi.GLTF.Create.Mesh3D(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,double)'></a>

## Create\.Mesh3D\(this IGeometry3D, double\) Method

Creates a triangulated [Mesh3D\(this IGeometry3D, double\)](DiGi.GLTF.md#DiGi.GLTF.Create.Mesh3D(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,double) 'DiGi\.GLTF\.Create\.Mesh3D\(this DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, double\)') from the specified [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D')\.

Supported geometry types: [Mesh3D\(this IGeometry3D, double\)](DiGi.GLTF.md#DiGi.GLTF.Create.Mesh3D(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,double) 'DiGi\.GLTF\.Create\.Mesh3D\(this DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, double\)'), [DiGi\.Geometry\.Spatial\.Interfaces\.IPolygonalFace3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.ipolygonalface3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IPolygonalFace3D') (including [DiGi\.Geometry\.Spatial\.Classes\.PolygonalFace3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polygonalface3d 'DiGi\.Geometry\.Spatial\.Classes\.PolygonalFace3D')), [DiGi\.Geometry\.Spatial\.Interfaces\.IPolygonal3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.ipolygonal3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IPolygonal3D') (including [DiGi\.Geometry\.Spatial\.Classes\.Polygon3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polygon3d 'DiGi\.Geometry\.Spatial\.Classes\.Polygon3D')), [DiGi\.Geometry\.Spatial\.Classes\.PolygonalFaceExtrusion](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polygonalfaceextrusion 'DiGi\.Geometry\.Spatial\.Classes\.PolygonalFaceExtrusion') and [DiGi\.Geometry\.Spatial\.Classes\.Polyhedron](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polyhedron 'DiGi\.Geometry\.Spatial\.Classes\.Polyhedron').

```csharp
public static DiGi.Geometry.Spatial.Classes.Mesh3D? Mesh3D(this DiGi.Geometry.Spatial.Interfaces.IGeometry3D? geometry3D, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Create.Mesh3D(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).geometry3D'></a>

`geometry3D` [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D')

The [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D') to be triangulated\. This value can be null\.

<a name='DiGi.GLTF.Create.Mesh3D(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during triangulation\.

#### Returns
[DiGi\.Geometry\.Spatial\.Classes\.Mesh3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.mesh3d 'DiGi\.Geometry\.Spatial\.Classes\.Mesh3D')  
A [Mesh3D\(this IGeometry3D, double\)](DiGi.GLTF.md#DiGi.GLTF.Create.Mesh3D(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,double) 'DiGi\.GLTF\.Create\.Mesh3D\(this DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, double\)') representing the triangulated geometry, or null if the geometry is null or not supported\.

<a name='DiGi.GLTF.Create.SceneBuilder(thisSystem.Collections.Generic.IEnumerable_SharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1__)'></a>

## Create\.SceneBuilder\(this IEnumerable\<MeshBuilder\<VertexPosition,VertexColor1\>\>\) Method

Creates a [SceneBuilder\(this IEnumerable&lt;MeshBuilder&lt;VertexPosition,VertexColor1&gt;&gt;\)](DiGi.GLTF.md#DiGi.GLTF.Create.SceneBuilder(thisSystem.Collections.Generic.IEnumerable_SharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1__) 'DiGi\.GLTF\.Create\.SceneBuilder\(this System\.Collections\.Generic\.IEnumerable\<SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>\>\)') and populates it by adding the provided collection of mesh builders as rigid meshes with identity transforms\.

```csharp
public static SharpGLTF.Scenes.SceneBuilder? SceneBuilder(this System.Collections.Generic.IEnumerable<SharpGLTF.Geometry.MeshBuilder<SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1>> meshBuilders);
```
#### Parameters

<a name='DiGi.GLTF.Create.SceneBuilder(thisSystem.Collections.Generic.IEnumerable_SharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1__).meshBuilders'></a>

`meshBuilders` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[SharpGLTF\.Geometry\.MeshBuilder&lt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')[SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The enumerable collection of [SharpGLTF\.Geometry\.MeshBuilder&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2') to be added to the scene\. This parameter can be null\.

#### Returns
[SharpGLTF\.Scenes\.SceneBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.scenes.scenebuilder 'SharpGLTF\.Scenes\.SceneBuilder')  
A new instance of [SceneBuilder\(this IEnumerable&lt;MeshBuilder&lt;VertexPosition,VertexColor1&gt;&gt;\)](DiGi.GLTF.md#DiGi.GLTF.Create.SceneBuilder(thisSystem.Collections.Generic.IEnumerable_SharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1__) 'DiGi\.GLTF\.Create\.SceneBuilder\(this System\.Collections\.Generic\.IEnumerable\<SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>\>\)') containing the provided meshes; returns an empty [SceneBuilder\(this IEnumerable&lt;MeshBuilder&lt;VertexPosition,VertexColor1&gt;&gt;\)](DiGi.GLTF.md#DiGi.GLTF.Create.SceneBuilder(thisSystem.Collections.Generic.IEnumerable_SharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1__) 'DiGi\.GLTF\.Create\.SceneBuilder\(this System\.Collections\.Generic\.IEnumerable\<SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>\>\)') if [meshBuilders](DiGi.GLTF.md#DiGi.GLTF.Create.SceneBuilder(thisSystem.Collections.Generic.IEnumerable_SharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1__).meshBuilders 'DiGi\.GLTF\.Create\.SceneBuilder\(this System\.Collections\.Generic\.IEnumerable\<SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>\>\)\.meshBuilders') is null\.

<a name='DiGi.GLTF.Create.View3D(thisSystem.Collections.Generic.IEnumerable_System.Text.Json.Nodes.JsonNode_,string,System.Threading.CancellationToken)'></a>

## Create\.View3D\(this IEnumerable\<JsonNode\>, string, CancellationToken\) Method

Creates an editable [View3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3D 'DiGi\.GLTF\.Classes\.View3D') from JSON documents holding only geometry or [View3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3D 'DiGi\.GLTF\.Classes\.View3D') documents\.

The documents are walked in order; a JSON object without a type name is walked into, every typed object is classified. The first [View3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3D 'DiGi\.GLTF\.Classes\.View3D') found keeps its name, camera, lighting, settings, document coordinate system and work plane; the objects of later ones are appended. A [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') is kept as it is. A DiGi.Geometry [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D') becomes a [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') with a new [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid') and no layer; an [DiGi\.Geometry\.Planar\.Interfaces\.IGeometry2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.igeometry2d 'DiGi\.Geometry\.Planar\.Interfaces\.IGeometry2D') is first placed on the World XY plane at elevation 0. Any other typed object, or a type name that cannot be resolved, refuses the whole input.

```csharp
public static DiGi.GLTF.Classes.View3D? View3D(this System.Collections.Generic.IEnumerable<System.Text.Json.Nodes.JsonNode?>? jsonNodes, out string? reason, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GLTF.Create.View3D(thisSystem.Collections.Generic.IEnumerable_System.Text.Json.Nodes.JsonNode_,string,System.Threading.CancellationToken).jsonNodes'></a>

`jsonNodes` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The JSON documents; null entries are skipped\. This value can be null\.

<a name='DiGi.GLTF.Create.View3D(thisSystem.Collections.Generic.IEnumerable_System.Text.Json.Nodes.JsonNode_,string,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Null on success; otherwise why no document was created: the type name of the first object that is not geometry, or that nothing drawable was found\.

<a name='DiGi.GLTF.Create.View3D(thisSystem.Collections.Generic.IEnumerable_System.Text.Json.Nodes.JsonNode_,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\.

#### Returns
[View3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3D 'DiGi\.GLTF\.Classes\.View3D')  
A [View3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3D 'DiGi\.GLTF\.Classes\.View3D'), or null when the input holds anything but geometry and [View3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3D 'DiGi\.GLTF\.Classes\.View3D') documents, or nothing at all\.

<a name='DiGi.GLTF.Create.View3DObject(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,System.Collections.Generic.Dictionary_string,string_)'></a>

## Create\.View3DObject\(this IGeometry3D, string, string, IAppearance, Dictionary\<string,string\>\) Method

Creates a [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') with a new unique [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid') for the specified geometry\.

```csharp
public static DiGi.GLTF.Classes.View3DObject? View3DObject(this DiGi.Geometry.Spatial.Interfaces.IGeometry3D? geometry3D, string? name=null, string? layer=null, DiGi.Geometry.Visual.Core.Interfaces.IAppearance? appearance=null, System.Collections.Generic.Dictionary<string,string>? properties=null);
```
#### Parameters

<a name='DiGi.GLTF.Create.View3DObject(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,System.Collections.Generic.Dictionary_string,string_).geometry3D'></a>

`geometry3D` [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D')

The [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D') of the object in world coordinates\. This value can be null\.

<a name='DiGi.GLTF.Create.View3DObject(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,System.Collections.Generic.Dictionary_string,string_).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the object\. This value can be null\.

<a name='DiGi.GLTF.Create.View3DObject(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,System.Collections.Generic.Dictionary_string,string_).layer'></a>

`layer` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the layer the object belongs to\. This value can be null\.

<a name='DiGi.GLTF.Create.View3DObject(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,System.Collections.Generic.Dictionary_string,string_).appearance'></a>

`appearance` [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.iappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance')

The [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.iappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance') styling the object; null uses the default colours\.

<a name='DiGi.GLTF.Create.View3DObject(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,System.Collections.Generic.Dictionary_string,string_).properties'></a>

`properties` [System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

The user text of the object as key\-value pairs\. This value can be null\.

#### Returns
[View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')  
A new [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject'), or null when [geometry3D](DiGi.GLTF.md#DiGi.GLTF.Create.View3DObject(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,System.Collections.Generic.Dictionary_string,string_).geometry3D 'DiGi\.GLTF\.Create\.View3DObject\(this DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, string, string, DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance, System\.Collections\.Generic\.Dictionary\<string,string\>\)\.geometry3D') is null\.

<a name='DiGi.GLTF.Create.GLTFBatchBuilder'></a>

## Create\.GLTFBatchBuilder Class

Accumulates packed vertex and index data for a single [GLTFBatch](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatch 'DiGi\.GLTF\.Classes\.GLTFBatch') using preallocated, exactly sized buffers\.

```csharp
private sealed class Create.GLTFBatchBuilder
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → GLTFBatchBuilder

<a name='DiGi.GLTF.Modify'></a>

## Modify Class

```csharp
public static class Modify
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Modify
### Methods

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Mesh3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_)'></a>

## Modify\.Add\(this MeshBuilder\<VertexPosition,VertexColor1\>, Mesh3D, MaterialBuilder, Nullable\<VertexColor1\>\) Method

Adds the geometry from a [DiGi\.Geometry\.Spatial\.Classes\.Mesh3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.mesh3d 'DiGi\.Geometry\.Spatial\.Classes\.Mesh3D') instance to a [SharpGLTF\.Geometry\.MeshBuilder&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2') as a geometric primitive\.

```csharp
public static SharpGLTF.Geometry.PrimitiveBuilder<SharpGLTF.Materials.MaterialBuilder,SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1,SharpGLTF.Geometry.VertexTypes.VertexEmpty>? Add(this SharpGLTF.Geometry.MeshBuilder<SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1>? meshBuilder, DiGi.Geometry.Spatial.Classes.Mesh3D? mesh3D, SharpGLTF.Materials.MaterialBuilder? materialBuilder, System.Nullable<SharpGLTF.Geometry.VertexTypes.VertexColor1> vertexColor1_Override=null);
```
#### Parameters

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Mesh3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).meshBuilder'></a>

`meshBuilder` [SharpGLTF\.Geometry\.MeshBuilder&lt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')[SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')

The mesh builder used to create the primitive\. This parameter can be null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Mesh3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).mesh3D'></a>

`mesh3D` [DiGi\.Geometry\.Spatial\.Classes\.Mesh3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.mesh3d 'DiGi\.Geometry\.Spatial\.Classes\.Mesh3D')

The source three\-dimensional mesh containing vertices and indices\. This parameter can be null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Mesh3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).materialBuilder'></a>

`materialBuilder` [SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder')

The material definition to be applied to the resulting geometric primitive\. This parameter can be null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Mesh3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).vertexColor1_Override'></a>

`vertexColor1_Override` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

An optional override for the vertex color\. If this parameter is null, a default white color \(Vector4\.One\) is used\.

#### Returns
[SharpGLTF\.Geometry\.PrimitiveBuilder&lt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Geometry\.VertexTypes\.VertexEmpty](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexempty 'SharpGLTF\.Geometry\.VertexTypes\.VertexEmpty')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')  
A [SharpGLTF\.Geometry\.PrimitiveBuilder&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4') if the mesh was successfully added;
otherwise, null if any of the required parameters are null or if the geometry data is invalid\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Point3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_)'></a>

## Modify\.Add\(this MeshBuilder\<VertexPosition,VertexColor1\>, Point3D, MaterialBuilder, Nullable\<VertexColor1\>\) Method

Adds a single point to the mesh builder as a geometric primitive using the specified material and an optional vertex color override\.

```csharp
public static SharpGLTF.Geometry.PrimitiveBuilder<SharpGLTF.Materials.MaterialBuilder,SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1,SharpGLTF.Geometry.VertexTypes.VertexEmpty>? Add(this SharpGLTF.Geometry.MeshBuilder<SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1>? meshBuilder, DiGi.Geometry.Spatial.Classes.Point3D? point3D, SharpGLTF.Materials.MaterialBuilder? materialBuilder, System.Nullable<SharpGLTF.Geometry.VertexTypes.VertexColor1> vertexColor1_Override=null);
```
#### Parameters

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Point3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).meshBuilder'></a>

`meshBuilder` [SharpGLTF\.Geometry\.MeshBuilder&lt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')[SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')

The [SharpGLTF\.Geometry\.MeshBuilder&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2') instance used to construct the mesh\. This value can be null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Point3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).point3D'></a>

`point3D` [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')

The [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') representing the position of the point in three\-dimensional space\. This value can be null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Point3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).materialBuilder'></a>

`materialBuilder` [SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder')

The [SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder') defining the material for the created primitive\. This value can be null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Point3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).vertexColor1_Override'></a>

`vertexColor1_Override` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

An optional [SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1') to override the default vertex color\. If this value is null, a default white color is used\.

#### Returns
[SharpGLTF\.Geometry\.PrimitiveBuilder&lt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Geometry\.VertexTypes\.VertexEmpty](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexempty 'SharpGLTF\.Geometry\.VertexTypes\.VertexEmpty')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')  
A [SharpGLTF\.Geometry\.PrimitiveBuilder&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4') if the point was successfully added;
otherwise, null if [meshBuilder](DiGi.GLTF.md#DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Point3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).meshBuilder 'DiGi\.GLTF\.Modify\.Add\(this SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>, DiGi\.Geometry\.Spatial\.Classes\.Point3D, SharpGLTF\.Materials\.MaterialBuilder, System\.Nullable\<SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>\)\.meshBuilder'), [point3D](DiGi.GLTF.md#DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Point3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).point3D 'DiGi\.GLTF\.Modify\.Add\(this SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>, DiGi\.Geometry\.Spatial\.Classes\.Point3D, SharpGLTF\.Materials\.MaterialBuilder, System\.Nullable\<SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>\)\.point3D'), or [materialBuilder](DiGi.GLTF.md#DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Point3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).materialBuilder 'DiGi\.GLTF\.Modify\.Add\(this SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>, DiGi\.Geometry\.Spatial\.Classes\.Point3D, SharpGLTF\.Materials\.MaterialBuilder, System\.Nullable\<SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>\)\.materialBuilder') is null,
or if the conversion of [point3D](DiGi.GLTF.md#DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Point3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).point3D 'DiGi\.GLTF\.Modify\.Add\(this SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>, DiGi\.Geometry\.Spatial\.Classes\.Point3D, SharpGLTF\.Materials\.MaterialBuilder, System\.Nullable\<SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>\)\.point3D') to a GLTF vertex position fails\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Segment3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_)'></a>

## Modify\.Add\(this MeshBuilder\<VertexPosition,VertexColor1\>, Segment3D, MaterialBuilder, Nullable\<VertexColor1\>\) Method

Adds a three\-dimensional line segment to the specified mesh builder using a specific material and vertex color\.

```csharp
public static SharpGLTF.Geometry.PrimitiveBuilder<SharpGLTF.Materials.MaterialBuilder,SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1,SharpGLTF.Geometry.VertexTypes.VertexEmpty>? Add(this SharpGLTF.Geometry.MeshBuilder<SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1>? meshBuilder, DiGi.Geometry.Spatial.Classes.Segment3D? segment3D, SharpGLTF.Materials.MaterialBuilder? materialBuilder, System.Nullable<SharpGLTF.Geometry.VertexTypes.VertexColor1> vertexColor1_Override=null);
```
#### Parameters

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Segment3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).meshBuilder'></a>

`meshBuilder` [SharpGLTF\.Geometry\.MeshBuilder&lt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')[SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')

The [SharpGLTF\.Geometry\.MeshBuilder&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2') instance used to construct the mesh\. This value can be null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Segment3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).segment3D'></a>

`segment3D` [DiGi\.Geometry\.Spatial\.Classes\.Segment3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.segment3d 'DiGi\.Geometry\.Spatial\.Classes\.Segment3D')

The [DiGi\.Geometry\.Spatial\.Classes\.Segment3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.segment3d 'DiGi\.Geometry\.Spatial\.Classes\.Segment3D') representing the line segment defined by two points in 3D space to be added\. This value can be null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Segment3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).materialBuilder'></a>

`materialBuilder` [SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder')

The [SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder') defining the material used for rendering the geometric primitive\. This value can be null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Segment3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).vertexColor1_Override'></a>

`vertexColor1_Override` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

An optional [SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1') to override the default vertex color\. If this value is null, a default white color \(Vector4\.One\) is utilized\.

#### Returns
[SharpGLTF\.Geometry\.PrimitiveBuilder&lt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Geometry\.VertexTypes\.VertexEmpty](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexempty 'SharpGLTF\.Geometry\.VertexTypes\.VertexEmpty')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')  
A [SharpGLTF\.Geometry\.PrimitiveBuilder&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4') if the segment was successfully added; otherwise, null if any required parameter is null or if the segment points cannot be converted to [SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition')\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Triangle3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_)'></a>

## Modify\.Add\(this MeshBuilder\<VertexPosition,VertexColor1\>, Triangle3D, MaterialBuilder, Nullable\<VertexColor1\>\) Method

Adds a three\-dimensional triangle to the specified mesh builder using a provided material and an optional vertex color override\.

```csharp
public static SharpGLTF.Geometry.PrimitiveBuilder<SharpGLTF.Materials.MaterialBuilder,SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1,SharpGLTF.Geometry.VertexTypes.VertexEmpty>? Add(this SharpGLTF.Geometry.MeshBuilder<SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1>? meshBuilder, DiGi.Geometry.Spatial.Classes.Triangle3D? triangle3D, SharpGLTF.Materials.MaterialBuilder? materialBuilder, System.Nullable<SharpGLTF.Geometry.VertexTypes.VertexColor1> vertexColor1_Override=null);
```
#### Parameters

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Triangle3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).meshBuilder'></a>

`meshBuilder` [SharpGLTF\.Geometry\.MeshBuilder&lt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')[SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')

The [SharpGLTF\.Geometry\.MeshBuilder&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2') instance used to construct the mesh\. This value can be null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Triangle3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).triangle3D'></a>

`triangle3D` [DiGi\.Geometry\.Spatial\.Classes\.Triangle3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.triangle3d 'DiGi\.Geometry\.Spatial\.Classes\.Triangle3D')

The [DiGi\.Geometry\.Spatial\.Classes\.Triangle3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.triangle3d 'DiGi\.Geometry\.Spatial\.Classes\.Triangle3D') geometry representing the triangle to be added to the mesh\. This value can be null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Triangle3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).materialBuilder'></a>

`materialBuilder` [SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder')

The [SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder') defining the material for the geometric primitive\. This value can be null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Triangle3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).vertexColor1_Override'></a>

`vertexColor1_Override` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

An optional [SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1') override to apply to all vertices of the triangle\. If this value is null, a default color based on [System\.Numerics\.Vector4\.One](https://learn.microsoft.com/en-us/dotnet/api/system.numerics.vector4.one 'System\.Numerics\.Vector4\.One') is used\.

#### Returns
[SharpGLTF\.Geometry\.PrimitiveBuilder&lt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Geometry\.VertexTypes\.VertexEmpty](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexempty 'SharpGLTF\.Geometry\.VertexTypes\.VertexEmpty')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')  
A [SharpGLTF\.Geometry\.PrimitiveBuilder&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4') if the triangle was successfully added;
otherwise, null if [meshBuilder](DiGi.GLTF.md#DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Triangle3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).meshBuilder 'DiGi\.GLTF\.Modify\.Add\(this SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>, DiGi\.Geometry\.Spatial\.Classes\.Triangle3D, SharpGLTF\.Materials\.MaterialBuilder, System\.Nullable\<SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>\)\.meshBuilder'), [triangle3D](DiGi.GLTF.md#DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Triangle3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).triangle3D 'DiGi\.GLTF\.Modify\.Add\(this SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>, DiGi\.Geometry\.Spatial\.Classes\.Triangle3D, SharpGLTF\.Materials\.MaterialBuilder, System\.Nullable\<SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>\)\.triangle3D'), or [materialBuilder](DiGi.GLTF.md#DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Triangle3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).materialBuilder 'DiGi\.GLTF\.Modify\.Add\(this SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>, DiGi\.Geometry\.Spatial\.Classes\.Triangle3D, SharpGLTF\.Materials\.MaterialBuilder, System\.Nullable\<SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>\)\.materialBuilder') is null,
or if any vertex of the [triangle3D](DiGi.GLTF.md#DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Classes.Triangle3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).triangle3D 'DiGi\.GLTF\.Modify\.Add\(this SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>, DiGi\.Geometry\.Spatial\.Classes\.Triangle3D, SharpGLTF\.Materials\.MaterialBuilder, System\.Nullable\<SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>\)\.triangle3D') cannot be converted to a [SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition')\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Interfaces.IPolygonalFace3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_,double)'></a>

## Modify\.Add\(this MeshBuilder\<VertexPosition,VertexColor1\>, IPolygonalFace3D, MaterialBuilder, Nullable\<VertexColor1\>, double\) Method

Adds a 3D polygonal face to the specified mesh builder as a geometric primitive\.

```csharp
public static SharpGLTF.Geometry.PrimitiveBuilder<SharpGLTF.Materials.MaterialBuilder,SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1,SharpGLTF.Geometry.VertexTypes.VertexEmpty>? Add(this SharpGLTF.Geometry.MeshBuilder<SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1>? meshBuilder, DiGi.Geometry.Spatial.Interfaces.IPolygonalFace3D? polygonalFace3D, SharpGLTF.Materials.MaterialBuilder? materialBuilder, System.Nullable<SharpGLTF.Geometry.VertexTypes.VertexColor1> vertexColor1_Override=null, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Interfaces.IPolygonalFace3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_,double).meshBuilder'></a>

`meshBuilder` [SharpGLTF\.Geometry\.MeshBuilder&lt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')[SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')

The [SharpGLTF\.Geometry\.MeshBuilder&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2') instance to which the face is added\. This value can be null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Interfaces.IPolygonalFace3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_,double).polygonalFace3D'></a>

`polygonalFace3D` [DiGi\.Geometry\.Spatial\.Interfaces\.IPolygonalFace3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.ipolygonalface3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IPolygonalFace3D')

The [DiGi\.Geometry\.Spatial\.Interfaces\.IPolygonalFace3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.ipolygonalface3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IPolygonalFace3D') representing the 3D polygonal face to add\. This value can be null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Interfaces.IPolygonalFace3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_,double).materialBuilder'></a>

`materialBuilder` [SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder')

The [SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder') defining the material for the resulting primitive\. This value can be null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Interfaces.IPolygonalFace3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_,double).vertexColor1_Override'></a>

`vertexColor1_Override` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

An optional [SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1') override to apply to the vertices of the face\. Defaults to null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Interfaces.IPolygonalFace3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used when creating the mesh from the polygonal face\. Defaults to [DiGi\.Core\.Constants\.Tolerance\.Distance](https://learn.microsoft.com/en-us/dotnet/api/digi.core.constants.tolerance.distance 'DiGi\.Core\.Constants\.Tolerance\.Distance')\.

#### Returns
[SharpGLTF\.Geometry\.PrimitiveBuilder&lt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Geometry\.VertexTypes\.VertexEmpty](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexempty 'SharpGLTF\.Geometry\.VertexTypes\.VertexEmpty')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')  
A [SharpGLTF\.Geometry\.PrimitiveBuilder&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4') for the added primitive if successful; otherwise, null if [meshBuilder](DiGi.GLTF.md#DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Interfaces.IPolygonalFace3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_,double).meshBuilder 'DiGi\.GLTF\.Modify\.Add\(this SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>, DiGi\.Geometry\.Spatial\.Interfaces\.IPolygonalFace3D, SharpGLTF\.Materials\.MaterialBuilder, System\.Nullable\<SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>, double\)\.meshBuilder'), [polygonalFace3D](DiGi.GLTF.md#DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Interfaces.IPolygonalFace3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_,double).polygonalFace3D 'DiGi\.GLTF\.Modify\.Add\(this SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>, DiGi\.Geometry\.Spatial\.Interfaces\.IPolygonalFace3D, SharpGLTF\.Materials\.MaterialBuilder, System\.Nullable\<SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>, double\)\.polygonalFace3D'), or [materialBuilder](DiGi.GLTF.md#DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Interfaces.IPolygonalFace3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_,double).materialBuilder 'DiGi\.GLTF\.Modify\.Add\(this SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>, DiGi\.Geometry\.Spatial\.Interfaces\.IPolygonalFace3D, SharpGLTF\.Materials\.MaterialBuilder, System\.Nullable\<SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>, double\)\.materialBuilder') is null, or if the mesh creation fails\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Interfaces.ISegmentable3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_)'></a>

## Modify\.Add\(this MeshBuilder\<VertexPosition,VertexColor1\>, ISegmentable3D, MaterialBuilder, Nullable\<VertexColor1\>\) Method

Adds line segments from an [DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.isegmentable3d 'DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D') source to a [SharpGLTF\.Geometry\.MeshBuilder&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2') as a geometric primitive\.

```csharp
public static SharpGLTF.Geometry.PrimitiveBuilder<SharpGLTF.Materials.MaterialBuilder,SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1,SharpGLTF.Geometry.VertexTypes.VertexEmpty>? Add(this SharpGLTF.Geometry.MeshBuilder<SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1>? meshBuilder, DiGi.Geometry.Spatial.Interfaces.ISegmentable3D? segmentable3D, SharpGLTF.Materials.MaterialBuilder? materialBuilder, System.Nullable<SharpGLTF.Geometry.VertexTypes.VertexColor1> vertexColor1_Override=null);
```
#### Parameters

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Interfaces.ISegmentable3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).meshBuilder'></a>

`meshBuilder` [SharpGLTF\.Geometry\.MeshBuilder&lt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')[SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.meshbuilder-2 'SharpGLTF\.Geometry\.MeshBuilder\`2')

The mesh builder instance used to create the primitive\. This parameter can be null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Interfaces.ISegmentable3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).segmentable3D'></a>

`segmentable3D` [DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.isegmentable3d 'DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D')

The 3D geometry source that provides the line segments to be added\. This parameter can be null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Interfaces.ISegmentable3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).materialBuilder'></a>

`materialBuilder` [SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder')

The material definition to be applied to the created primitive\. This parameter can be null\.

<a name='DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Interfaces.ISegmentable3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).vertexColor1_Override'></a>

`vertexColor1_Override` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

An optional override for the vertex color of the lines\. If this value is null, a default white color \(Vector4\.One\) is used\.

#### Returns
[SharpGLTF\.Geometry\.PrimitiveBuilder&lt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Materials\.MaterialBuilder](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.materials.materialbuilder 'SharpGLTF\.Materials\.MaterialBuilder')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Geometry\.VertexTypes\.VertexPosition](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexposition 'SharpGLTF\.Geometry\.VertexTypes\.VertexPosition')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Geometry\.VertexTypes\.VertexColor1](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexcolor1 'SharpGLTF\.Geometry\.VertexTypes\.VertexColor1')[,](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')[SharpGLTF\.Geometry\.VertexTypes\.VertexEmpty](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.vertextypes.vertexempty 'SharpGLTF\.Geometry\.VertexTypes\.VertexEmpty')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4')  
A [SharpGLTF\.Geometry\.PrimitiveBuilder&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/sharpgltf.geometry.primitivebuilder-4 'SharpGLTF\.Geometry\.PrimitiveBuilder\`4') containing the generated line segments if successful;
otherwise, null if [meshBuilder](DiGi.GLTF.md#DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Interfaces.ISegmentable3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).meshBuilder 'DiGi\.GLTF\.Modify\.Add\(this SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>, DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D, SharpGLTF\.Materials\.MaterialBuilder, System\.Nullable\<SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>\)\.meshBuilder'), [segmentable3D](DiGi.GLTF.md#DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Interfaces.ISegmentable3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).segmentable3D 'DiGi\.GLTF\.Modify\.Add\(this SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>, DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D, SharpGLTF\.Materials\.MaterialBuilder, System\.Nullable\<SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>\)\.segmentable3D'), or [materialBuilder](DiGi.GLTF.md#DiGi.GLTF.Modify.Add(thisSharpGLTF.Geometry.MeshBuilder_SharpGLTF.Geometry.VertexTypes.VertexPosition,SharpGLTF.Geometry.VertexTypes.VertexColor1_,DiGi.Geometry.Spatial.Interfaces.ISegmentable3D,SharpGLTF.Materials.MaterialBuilder,System.Nullable_SharpGLTF.Geometry.VertexTypes.VertexColor1_).materialBuilder 'DiGi\.GLTF\.Modify\.Add\(this SharpGLTF\.Geometry\.MeshBuilder\<SharpGLTF\.Geometry\.VertexTypes\.VertexPosition,SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>, DiGi\.Geometry\.Spatial\.Interfaces\.ISegmentable3D, SharpGLTF\.Materials\.MaterialBuilder, System\.Nullable\<SharpGLTF\.Geometry\.VertexTypes\.VertexColor1\>\)\.materialBuilder') is null,
or if the segment data cannot be retrieved as a [System\.Collections\.Generic\.List&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')\.

<a name='DiGi.GLTF.Modify.Register(DiGi.GLTF.Interfaces.IGLTFNodeConverter)'></a>

## Modify\.Register\(IGLTFNodeConverter\) Method

Registers the specified [IGLTFNodeConverter](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFNodeConverter 'DiGi\.GLTF\.Interfaces\.IGLTFNodeConverter') so it is consulted by [ToGLTF\_GLTFNodes\(this ISerializableObject, double\)](DiGi.GLTF.md#DiGi.GLTF.Convert.ToGLTF_GLTFNodes(thisDiGi.Core.Interfaces.ISerializableObject,double) 'DiGi\.GLTF\.Convert\.ToGLTF\_GLTFNodes\(this DiGi\.Core\.Interfaces\.ISerializableObject, double\)')\.

Converters are consulted in registration order; the first converter whose CanConvert returns true wins, so register more specific converters before more general ones.

```csharp
public static bool Register(DiGi.GLTF.Interfaces.IGLTFNodeConverter? gLTFNodeConverter);
```
#### Parameters

<a name='DiGi.GLTF.Modify.Register(DiGi.GLTF.Interfaces.IGLTFNodeConverter).gLTFNodeConverter'></a>

`gLTFNodeConverter` [IGLTFNodeConverter](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFNodeConverter 'DiGi\.GLTF\.Interfaces\.IGLTFNodeConverter')

The converter to register\. This value can be null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the converter was registered; otherwise, false\.

<a name='DiGi.GLTF.Modify.Register(System.Reflection.Assembly)'></a>

## Modify\.Register\(Assembly\) Method

Registers all [IGLTFNodeConverter](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFNodeConverter 'DiGi\.GLTF\.Interfaces\.IGLTFNodeConverter') implementations with a public parameterless constructor found in the specified assembly\.

This enables plugin-like extensibility: a consuming project registers its assembly once at startup and any converter class added later is picked up without further registration code.

```csharp
public static int Register(System.Reflection.Assembly? assembly);
```
#### Parameters

<a name='DiGi.GLTF.Modify.Register(System.Reflection.Assembly).assembly'></a>

`assembly` [System\.Reflection\.Assembly](https://learn.microsoft.com/en-us/dotnet/api/system.reflection.assembly 'System\.Reflection\.Assembly')

The assembly to scan\. This value can be null\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')  
The number of converters registered\.

<a name='DiGi.GLTF.Modify.RegisteredGLTFNodeConverters()'></a>

## Modify\.RegisteredGLTFNodeConverters\(\) Method

Gets the currently registered [IGLTFNodeConverter](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFNodeConverter 'DiGi\.GLTF\.Interfaces\.IGLTFNodeConverter') snapshot in registration order\.

```csharp
internal static System.Collections.Generic.List<DiGi.GLTF.Interfaces.IGLTFNodeConverter> RegisteredGLTFNodeConverters();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[IGLTFNodeConverter](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFNodeConverter 'DiGi\.GLTF\.Interfaces\.IGLTFNodeConverter')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
An immutable snapshot of the registered converters\.

<a name='DiGi.GLTF.Query'></a>

## Query Class

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.GLTF.Query.Appearance(thisDiGi.Geometry.Visual.Core.Interfaces.IVisual)'></a>

## Query\.Appearance\(this IVisual\) Method

Gets the appearance of an [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisual 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual') through its [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisual-2 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual\`2') interface\.

The non-generic [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisual 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual') does not expose its appearance, so the generic interface is found by reflection; its Appearance property is the contract.

```csharp
public static DiGi.Geometry.Visual.Core.Interfaces.IAppearance? Appearance(this DiGi.Geometry.Visual.Core.Interfaces.IVisual? visual);
```
#### Parameters

<a name='DiGi.GLTF.Query.Appearance(thisDiGi.Geometry.Visual.Core.Interfaces.IVisual).visual'></a>

`visual` [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisual 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual')

The [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisual 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual') to read\. This value can be null\.

#### Returns
[DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.iappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance')  
The [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.iappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance') of the visual, or null when the visual is null, does not implement [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisual-2 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual\`2') or has no appearance\.

<a name='DiGi.GLTF.Query.BoundingBox3D(thisDiGi.GLTF.Classes.GLTFNode)'></a>

## Query\.BoundingBox3D\(this GLTFNode\) Method

Calculates the axis\-aligned bounding box of the geometry held by the specified [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode'): its surface, line sets and point sets\.

```csharp
public static DiGi.Geometry.Spatial.Classes.BoundingBox3D? BoundingBox3D(this DiGi.GLTF.Classes.GLTFNode? gLTFNode);
```
#### Parameters

<a name='DiGi.GLTF.Query.BoundingBox3D(thisDiGi.GLTF.Classes.GLTFNode).gLTFNode'></a>

`gLTFNode` [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')

The [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') to be evaluated\. This value can be null\.

#### Returns
[DiGi\.Geometry\.Spatial\.Classes\.BoundingBox3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.boundingbox3d 'DiGi\.Geometry\.Spatial\.Classes\.BoundingBox3D')  
A [DiGi\.Geometry\.Spatial\.Classes\.BoundingBox3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.boundingbox3d 'DiGi\.Geometry\.Spatial\.Classes\.BoundingBox3D') of the node surface, line and point geometry, or null if the node is null or has no geometry\.

<a name='DiGi.GLTF.Query.BoundingBox3D(thisDiGi.GLTF.Classes.GLTFScene)'></a>

## Query\.BoundingBox3D\(this GLTFScene\) Method

Calculates the combined axis\-aligned bounding box of all [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') geometry within the specified [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene')\.

The bounding box is expressed in the local coordinates of the scene, relative to its reference point.

```csharp
public static DiGi.Geometry.Spatial.Classes.BoundingBox3D? BoundingBox3D(this DiGi.GLTF.Classes.GLTFScene? gLTFScene);
```
#### Parameters

<a name='DiGi.GLTF.Query.BoundingBox3D(thisDiGi.GLTF.Classes.GLTFScene).gLTFScene'></a>

`gLTFScene` [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene')

The [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') to be evaluated\. This value can be null\.

#### Returns
[DiGi\.Geometry\.Spatial\.Classes\.BoundingBox3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.boundingbox3d 'DiGi\.Geometry\.Spatial\.Classes\.BoundingBox3D')  
A [DiGi\.Geometry\.Spatial\.Classes\.BoundingBox3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.boundingbox3d 'DiGi\.Geometry\.Spatial\.Classes\.BoundingBox3D') covering all node geometry, or null if the scene has no valid geometry\.

<a name='DiGi.GLTF.Query.Difference(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,double)'></a>

## Query\.Difference\(this IEnumerable\<View3DObject\>, IEnumerable\<View3DObject\>, double\) Method

Calculates the boolean difference of the solids of [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') instances: every solid of the first set minus the union of the second set; the inputs are not changed\.

Operands are converted by [Polyhedron\(this View3DObject, double\)](DiGi.GLTF.md#DiGi.GLTF.Query.Polyhedron(thisDiGi.GLTF.Classes.View3DObject,double) 'DiGi\.GLTF\.Query\.Polyhedron\(this DiGi\.GLTF\.Classes\.View3DObject, double\)'). Each result is a new [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') with a new [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid') and the name, layer, appearance and user text of its operand from the first set.

```csharp
public static System.Collections.Generic.List<DiGi.GLTF.Classes.View3DObject>? Difference(this System.Collections.Generic.IEnumerable<DiGi.GLTF.Classes.View3DObject>? view3DObjects_1, System.Collections.Generic.IEnumerable<DiGi.GLTF.Classes.View3DObject>? view3DObjects_2, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Query.Difference(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,double).view3DObjects_1'></a>

`view3DObjects_1` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The solids to subtract from; null entries are skipped\. This value can be null\.

<a name='DiGi.GLTF.Query.Difference(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,double).view3DObjects_2'></a>

`view3DObjects_2` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The solids to subtract; null entries are skipped\. This value can be null\.

<a name='DiGi.GLTF.Query.Difference(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used by the boolean operations\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The resulting objects, or null when either set is null, an operand is not a solid or an operation fails\.

<a name='DiGi.GLTF.Query.Geometry(thisDiGi.Geometry.Object.Core.Interfaces.IGeometryObject)'></a>

## Query\.Geometry\(this IGeometryObject\) Method

Gets the geometry of an [DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.object.core.interfaces.igeometryobject 'DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject') through its [DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.object.core.interfaces.igeometryobject-1 'DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject\`1') interface\.

The non-generic [DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.object.core.interfaces.igeometryobject 'DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject') does not expose its geometry, so the generic interface is found by reflection; its Geometry property is the contract.

```csharp
public static DiGi.Geometry.Core.Interfaces.IGeometry? Geometry(this DiGi.Geometry.Object.Core.Interfaces.IGeometryObject? geometryObject);
```
#### Parameters

<a name='DiGi.GLTF.Query.Geometry(thisDiGi.Geometry.Object.Core.Interfaces.IGeometryObject).geometryObject'></a>

`geometryObject` [DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.object.core.interfaces.igeometryobject 'DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject')

The [DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.object.core.interfaces.igeometryobject 'DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject') to read\. This value can be null\.

#### Returns
[DiGi\.Geometry\.Core\.Interfaces\.IGeometry](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.core.interfaces.igeometry 'DiGi\.Geometry\.Core\.Interfaces\.IGeometry')  
The [DiGi\.Geometry\.Core\.Interfaces\.IGeometry](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.core.interfaces.igeometry 'DiGi\.Geometry\.Core\.Interfaces\.IGeometry') of the object, or null when the object is null, does not implement [DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.object.core.interfaces.igeometryobject-1 'DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject\`1') or has no geometry\.

<a name='DiGi.GLTF.Query.Intersection(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,double)'></a>

## Query\.Intersection\(this IEnumerable\<View3DObject\>, IEnumerable\<View3DObject\>, double\) Method

Calculates the boolean intersection of the solids of [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') instances; the inputs are not changed\.

Operands are converted by [Polyhedron\(this View3DObject, double\)](DiGi.GLTF.md#DiGi.GLTF.Query.Polyhedron(thisDiGi.GLTF.Classes.View3DObject,double) 'DiGi\.GLTF\.Query\.Polyhedron\(this DiGi\.GLTF\.Classes\.View3DObject, double\)'). Without a second set, the solids of the first set are intersected in sequence and the results take the attributes of the first operand. With a second set, every solid of the first set is intersected with the union of the second set and its results take its own attributes. Each result is a new [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') with a new [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid') and the name, layer, appearance and user text of its operand.

```csharp
public static System.Collections.Generic.List<DiGi.GLTF.Classes.View3DObject>? Intersection(this System.Collections.Generic.IEnumerable<DiGi.GLTF.Classes.View3DObject>? view3DObjects_1, System.Collections.Generic.IEnumerable<DiGi.GLTF.Classes.View3DObject>? view3DObjects_2, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Query.Intersection(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,double).view3DObjects_1'></a>

`view3DObjects_1` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The first set of operands; null entries are skipped\. This value can be null\.

<a name='DiGi.GLTF.Query.Intersection(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,double).view3DObjects_2'></a>

`view3DObjects_2` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The second set of operands; null intersects the first set in sequence\.

<a name='DiGi.GLTF.Query.Intersection(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used by the boolean operations\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The resulting objects, empty when the solids do not overlap, or null when the first set is null, an operand is not a solid or an operation fails\.

<a name='DiGi.GLTF.Query.IsGLTFConvertible(thisSystem.Type)'></a>

## Query\.IsGLTFConvertible\(this Type\) Method

Determines whether objects of the specified type can be converted to [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances by [GLTFNodes\(this ISerializableObject, string, string, double\)](DiGi.GLTF.md#DiGi.GLTF.Create.GLTFNodes(thisDiGi.Core.Interfaces.ISerializableObject,string,string,double) 'DiGi\.GLTF\.Create\.GLTFNodes\(this DiGi\.Core\.Interfaces\.ISerializableObject, string, string, double\)')\.

True for types assignable to [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisual 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual'), [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualCollection](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualcollection 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualCollection'), [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject'), [DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.object.core.interfaces.igeometryobject 'DiGi\.Geometry\.Object\.Core\.Interfaces\.IGeometryObject'), [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D'), [DiGi\.Geometry\.Planar\.Interfaces\.IGeometry2D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.planar.interfaces.igeometry2d 'DiGi\.Geometry\.Planar\.Interfaces\.IGeometry2D'), [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode'), [View3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3D 'DiGi\.GLTF\.Classes\.View3D') or [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject'). Using this method loads the geometry and visual assemblies, so `Core.Query.Type` can resolve their type names.

```csharp
public static bool IsGLTFConvertible(this System.Type? type);
```
#### Parameters

<a name='DiGi.GLTF.Query.IsGLTFConvertible(thisSystem.Type).type'></a>

`type` [System\.Type](https://learn.microsoft.com/en-us/dotnet/api/system.type 'System\.Type')

The type to check\. This value can be null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when objects of the type can be converted; otherwise false\.

<a name='DiGi.GLTF.Query.IsVisible(thisDiGi.Core.Interfaces.ISerializableObject)'></a>

## Query\.IsVisible\(this ISerializableObject\) Method

Determines whether the specified object is visible: false only for an [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisual 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual'), or an [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject') whose visual is one, with an appearance whose Visible is false\.

```csharp
public static bool IsVisible(this DiGi.Core.Interfaces.ISerializableObject? serializableObject);
```
#### Parameters

<a name='DiGi.GLTF.Query.IsVisible(thisDiGi.Core.Interfaces.ISerializableObject).serializableObject'></a>

`serializableObject` [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')

The object to check\. This value can be null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
False when the object is hidden by its appearance; otherwise true\.

<a name='DiGi.GLTF.Query.Polyhedron(thisDiGi.GLTF.Classes.View3DObject,double)'></a>

## Query\.Polyhedron\(this View3DObject, double\) Method

Gets the closed solid of a [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') as a [DiGi\.Geometry\.Spatial\.Classes\.Polyhedron](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polyhedron 'DiGi\.Geometry\.Spatial\.Classes\.Polyhedron'), the operand of the boolean operations\.

A [DiGi\.Geometry\.Spatial\.Classes\.Polyhedron](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polyhedron 'DiGi\.Geometry\.Spatial\.Classes\.Polyhedron') is returned as a copy, a [DiGi\.Geometry\.Spatial\.Classes\.PolygonalFaceExtrusion](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polygonalfaceextrusion 'DiGi\.Geometry\.Spatial\.Classes\.PolygonalFaceExtrusion') and any other [DiGi\.Geometry\.Spatial\.Interfaces\.IPolyhedron](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.ipolyhedron 'DiGi\.Geometry\.Spatial\.Interfaces\.IPolyhedron') are converted; anything else is not a solid.

```csharp
public static DiGi.Geometry.Spatial.Classes.Polyhedron? Polyhedron(this DiGi.GLTF.Classes.View3DObject? view3DObject, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Query.Polyhedron(thisDiGi.GLTF.Classes.View3DObject,double).view3DObject'></a>

`view3DObject` [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')

The [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')\. This value can be null\.

<a name='DiGi.GLTF.Query.Polyhedron(thisDiGi.GLTF.Classes.View3DObject,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used by the conversion\.

#### Returns
[DiGi\.Geometry\.Spatial\.Classes\.Polyhedron](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polyhedron 'DiGi\.Geometry\.Spatial\.Classes\.Polyhedron')  
The [DiGi\.Geometry\.Spatial\.Classes\.Polyhedron](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polyhedron 'DiGi\.Geometry\.Spatial\.Classes\.Polyhedron'), or null when the object is null or its geometry is not a solid\.

<a name='DiGi.GLTF.Query.SourceObject(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualObject)'></a>

## Query\.SourceObject\(this IVisualObject\) Method

Gets the source object of an [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject') through its [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject-2 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject\`2') interface\.

The non-generic [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject') does not expose its object, so the generic interface is found by reflection; its Object property is the contract.

```csharp
public static DiGi.Core.Interfaces.ISerializableObject? SourceObject(this DiGi.Geometry.Visual.Core.Interfaces.IVisualObject? visualObject);
```
#### Parameters

<a name='DiGi.GLTF.Query.SourceObject(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualObject).visualObject'></a>

`visualObject` [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject')

The [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject') to read\. This value can be null\.

#### Returns
[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')  
The [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject') the visual object displays, or null when there is none\.

<a name='DiGi.GLTF.Query.Transform(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,DiGi.Geometry.Spatial.Interfaces.ITransform3D)'></a>

## Query\.Transform\(this IGeometry3D, ITransform3D\) Method

Returns a transformed copy of 3D geometry; the input is not changed\.

[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D'), [DiGi\.Geometry\.Spatial\.Classes\.Segment3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.segment3d 'DiGi\.Geometry\.Spatial\.Classes\.Segment3D'), [DiGi\.Geometry\.Spatial\.Classes\.Line3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.line3d 'DiGi\.Geometry\.Spatial\.Classes\.Line3D') and [DiGi\.Geometry\.Spatial\.Classes\.Mesh3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.mesh3d 'DiGi\.Geometry\.Spatial\.Classes\.Mesh3D') are transformed directly; [DiGi\.Geometry\.Spatial\.Classes\.Triangle3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.triangle3d 'DiGi\.Geometry\.Spatial\.Classes\.Triangle3D') and [DiGi\.Geometry\.Spatial\.Classes\.Polyline3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polyline3d 'DiGi\.Geometry\.Spatial\.Classes\.Polyline3D') through their points. A [DiGi\.Geometry\.Spatial\.Classes\.Plane](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.plane 'DiGi\.Geometry\.Spatial\.Classes\.Plane') is rebuilt from its transformed origin and axes, and [DiGi\.Geometry\.Spatial\.Classes\.Polygon3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polygon3d 'DiGi\.Geometry\.Spatial\.Classes\.Polygon3D'), [DiGi\.Geometry\.Spatial\.Classes\.Rectangle3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.rectangle3d 'DiGi\.Geometry\.Spatial\.Classes\.Rectangle3D') and [DiGi\.Geometry\.Spatial\.Classes\.PolygonalFace3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polygonalface3d 'DiGi\.Geometry\.Spatial\.Classes\.PolygonalFace3D') keep their 2D geometry on the transformed plane, which is exact for rigid transforms (move, rotate). A [DiGi\.Geometry\.Spatial\.Classes\.PolygonalFaceExtrusion](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.polygonalfaceextrusion 'DiGi\.Geometry\.Spatial\.Classes\.PolygonalFaceExtrusion') transforms its surface and vector, a [Polyhedron\(this View3DObject, double\)](DiGi.GLTF.md#DiGi.GLTF.Query.Polyhedron(thisDiGi.GLTF.Classes.View3DObject,double) 'DiGi\.GLTF\.Query\.Polyhedron\(this DiGi\.GLTF\.Classes\.View3DObject, double\)') each face.

```csharp
public static DiGi.Geometry.Spatial.Interfaces.IGeometry3D? Transform(this DiGi.Geometry.Spatial.Interfaces.IGeometry3D? geometry3D, DiGi.Geometry.Spatial.Interfaces.ITransform3D? transform3D);
```
#### Parameters

<a name='DiGi.GLTF.Query.Transform(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,DiGi.Geometry.Spatial.Interfaces.ITransform3D).geometry3D'></a>

`geometry3D` [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D')

The [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D') to transform\. This value can be null\.

<a name='DiGi.GLTF.Query.Transform(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,DiGi.Geometry.Spatial.Interfaces.ITransform3D).transform3D'></a>

`transform3D` [DiGi\.Geometry\.Spatial\.Interfaces\.ITransform3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.itransform3d 'DiGi\.Geometry\.Spatial\.Interfaces\.ITransform3D')

The [DiGi\.Geometry\.Spatial\.Interfaces\.ITransform3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.itransform3d 'DiGi\.Geometry\.Spatial\.Interfaces\.ITransform3D') to apply, such as `Geometry.Spatial.Create.Transform3D.Translation` or `Rotation`\. This value can be null\.

#### Returns
[DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D')  
The transformed copy, or null when either argument is null or the geometry type cannot be transformed\.

<a name='DiGi.GLTF.Query.Transform(thisDiGi.GLTF.Classes.View3DObject,DiGi.Geometry.Spatial.Interfaces.ITransform3D)'></a>

## Query\.Transform\(this View3DObject, ITransform3D\) Method

Returns a copy of a [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') with transformed geometry; its [DiGi\.Core\.Classes\.GuidObject\.Guid](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject.guid 'DiGi\.Core\.Classes\.GuidObject\.Guid'), name, layer, appearance and user text are kept and the input is not changed\.

The geometry is transformed by [Transform\(this IGeometry3D, ITransform3D\)](DiGi.GLTF.md#DiGi.GLTF.Query.Transform(thisDiGi.Geometry.Spatial.Interfaces.IGeometry3D,DiGi.Geometry.Spatial.Interfaces.ITransform3D) 'DiGi\.GLTF\.Query\.Transform\(this DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D, DiGi\.Geometry\.Spatial\.Interfaces\.ITransform3D\)').

```csharp
public static DiGi.GLTF.Classes.View3DObject? Transform(this DiGi.GLTF.Classes.View3DObject? view3DObject, DiGi.Geometry.Spatial.Interfaces.ITransform3D? transform3D);
```
#### Parameters

<a name='DiGi.GLTF.Query.Transform(thisDiGi.GLTF.Classes.View3DObject,DiGi.Geometry.Spatial.Interfaces.ITransform3D).view3DObject'></a>

`view3DObject` [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')

The [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') to transform\. This value can be null\.

<a name='DiGi.GLTF.Query.Transform(thisDiGi.GLTF.Classes.View3DObject,DiGi.Geometry.Spatial.Interfaces.ITransform3D).transform3D'></a>

`transform3D` [DiGi\.Geometry\.Spatial\.Interfaces\.ITransform3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.itransform3d 'DiGi\.Geometry\.Spatial\.Interfaces\.ITransform3D')

The [DiGi\.Geometry\.Spatial\.Interfaces\.ITransform3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.itransform3d 'DiGi\.Geometry\.Spatial\.Interfaces\.ITransform3D') to apply\. This value can be null\.

#### Returns
[View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')  
The transformed copy, or null when either argument is null or the geometry cannot be transformed\.

<a name='DiGi.GLTF.Query.Transform(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Interfaces.ITransform3D)'></a>

## Query\.Transform\(this IEnumerable\<Point3D\>, ITransform3D\) Method

Returns transformed copies of points; the input is not changed\.

```csharp
public static System.Collections.Generic.List<DiGi.Geometry.Spatial.Classes.Point3D>? Transform(this System.Collections.Generic.IEnumerable<DiGi.Geometry.Spatial.Classes.Point3D>? point3Ds, DiGi.Geometry.Spatial.Interfaces.ITransform3D? transform3D);
```
#### Parameters

<a name='DiGi.GLTF.Query.Transform(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Interfaces.ITransform3D).point3Ds'></a>

`point3Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') instances to transform; null entries are skipped\. This value can be null\.

<a name='DiGi.GLTF.Query.Transform(thisSystem.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Geometry.Spatial.Interfaces.ITransform3D).transform3D'></a>

`transform3D` [DiGi\.Geometry\.Spatial\.Interfaces\.ITransform3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.itransform3d 'DiGi\.Geometry\.Spatial\.Interfaces\.ITransform3D')

The [DiGi\.Geometry\.Spatial\.Interfaces\.ITransform3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.itransform3d 'DiGi\.Geometry\.Spatial\.Interfaces\.ITransform3D') to apply\. This value can be null\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The transformed copies, or null when either argument is null or a point cannot be transformed\.

<a name='DiGi.GLTF.Query.Union(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,double)'></a>

## Query\.Union\(this IEnumerable\<View3DObject\>, double\) Method

Calculates the boolean union of the solids of [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') instances; the inputs are not changed\.

Each operand is converted by [Polyhedron\(this View3DObject, double\)](DiGi.GLTF.md#DiGi.GLTF.Query.Polyhedron(thisDiGi.GLTF.Classes.View3DObject,double) 'DiGi\.GLTF\.Query\.Polyhedron\(this DiGi\.GLTF\.Classes\.View3DObject, double\)') and the solids are united by `Geometry.Spatial.Query.Union`. Every resulting solid becomes a new [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') with a new [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid') and the name, layer, appearance and user text of the first operand.

```csharp
public static System.Collections.Generic.List<DiGi.GLTF.Classes.View3DObject>? Union(this System.Collections.Generic.IEnumerable<DiGi.GLTF.Classes.View3DObject>? view3DObjects, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.GLTF.Query.Union(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,double).view3DObjects'></a>

`view3DObjects` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The operands; null entries are skipped\. This value can be null\.

<a name='DiGi.GLTF.Query.Union(thisSystem.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used by the boolean operation\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The resulting objects \(empty for no operands\), or null when the input is null, an operand is not a solid or the operation fails\.

<a name='DiGi.GLTF.Query.Visual(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualObject)'></a>

## Query\.Visual\(this IVisualObject\) Method

Gets the visual of an [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject') through its [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject-1 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject\`1') interface\.

The non-generic [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject') does not expose its visual, so the generic interface is found by reflection; its Visual property is the contract.

```csharp
public static DiGi.Geometry.Visual.Core.Interfaces.IVisual? Visual(this DiGi.Geometry.Visual.Core.Interfaces.IVisualObject? visualObject);
```
#### Parameters

<a name='DiGi.GLTF.Query.Visual(thisDiGi.Geometry.Visual.Core.Interfaces.IVisualObject).visualObject'></a>

`visualObject` [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject')

The [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject') to read\. This value can be null\.

#### Returns
[DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisual 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual')  
The [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisual 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisual') of the object, or null when the object is null, does not implement [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.ivisualobject-1 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IVisualObject\`1') or has no visual\.