#### [DiGi\.GLTF](DiGi.GLTF.Overview.md 'DiGi\.GLTF\.Overview')

## DiGi\.GLTF\.Classes Namespace
### Classes

<a name='DiGi.GLTF.Classes.GLTFBatch'></a>

## GLTFBatch Class

Represents a single merged draw unit: the geometry of many [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances sharing the same alpha mode, packed into contiguous vertex and index buffers\.

Per-object styling is baked into the vertex colors and per-object identity is encoded in the object id vertex attribute, so the whole batch renders as one WebGL draw call while individual objects remain selectable.

```csharp
public class GLTFBatch
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → GLTFBatch
### Constructors

<a name='DiGi.GLTF.Classes.GLTFBatch.GLTFBatch(bool,float[],byte[],float[],int[],float[],float[])'></a>

## GLTFBatch\(bool, float\[\], byte\[\], float\[\], int\[\], float\[\], float\[\]\) Constructor

Initializes a new instance of the [GLTFBatch](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatch 'DiGi\.GLTF\.Classes\.GLTFBatch') class\.

```csharp
public GLTFBatch(bool blended, float[] positions, byte[] colors, float[] objectIds, int[] indexes, float[] min, float[] max);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFBatch.GLTFBatch(bool,float[],byte[],float[],int[],float[],float[]).blended'></a>

`blended` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether the batch requires alpha blending \(any contained object is semi\-transparent\)\.

<a name='DiGi.GLTF.Classes.GLTFBatch.GLTFBatch(bool,float[],byte[],float[],int[],float[],float[]).positions'></a>

`positions` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The packed vertex positions \(3 floats per vertex\)\.

<a name='DiGi.GLTF.Classes.GLTFBatch.GLTFBatch(bool,float[],byte[],float[],int[],float[],float[]).colors'></a>

`colors` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The packed vertex colors \(4 bytes RGBA per vertex, normalized\)\.

<a name='DiGi.GLTF.Classes.GLTFBatch.GLTFBatch(bool,float[],byte[],float[],int[],float[],float[]).objectIds'></a>

`objectIds` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The packed per\-vertex object identifiers \(1 float per vertex\) indexing the batch entry list\.

<a name='DiGi.GLTF.Classes.GLTFBatch.GLTFBatch(bool,float[],byte[],float[],int[],float[],float[]).indexes'></a>

`indexes` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The packed triangle indices \(3 ints per triangle\)\.

<a name='DiGi.GLTF.Classes.GLTFBatch.GLTFBatch(bool,float[],byte[],float[],int[],float[],float[]).min'></a>

`min` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The component\-wise minimum of the positions \(3 floats\)\.

<a name='DiGi.GLTF.Classes.GLTFBatch.GLTFBatch(bool,float[],byte[],float[],int[],float[],float[]).max'></a>

`max` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The component\-wise maximum of the positions \(3 floats\)\.

<a name='DiGi.GLTF.Classes.GLTFBatch.GLTFBatch(int,double,bool,float[],byte[],float[],int[],float[],float[])'></a>

## GLTFBatch\(int, double, bool, float\[\], byte\[\], float\[\], int\[\], float\[\], float\[\]\) Constructor

Initializes a new instance of the [GLTFBatch](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatch 'DiGi\.GLTF\.Classes\.GLTFBatch') class with the given glTF primitive mode\.

```csharp
public GLTFBatch(int mode, double pixelSize, bool blended, float[] positions, byte[] colors, float[] objectIds, int[] indexes, float[] min, float[] max);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFBatch.GLTFBatch(int,double,bool,float[],byte[],float[],int[],float[],float[]).mode'></a>

`mode` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The glTF primitive mode: 4 triangles, 1 lines, 0 points\.

<a name='DiGi.GLTF.Classes.GLTFBatch.GLTFBatch(int,double,bool,float[],byte[],float[],int[],float[],float[]).pixelSize'></a>

`pixelSize` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The line thickness or point size in screen pixels; [System\.Double\.NaN](https://learn.microsoft.com/en-us/dotnet/api/system.double.nan 'System\.Double\.NaN') for triangles or the viewer default\.

<a name='DiGi.GLTF.Classes.GLTFBatch.GLTFBatch(int,double,bool,float[],byte[],float[],int[],float[],float[]).blended'></a>

`blended` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether the batch requires alpha blending \(any contained object is semi\-transparent\)\.

<a name='DiGi.GLTF.Classes.GLTFBatch.GLTFBatch(int,double,bool,float[],byte[],float[],int[],float[],float[]).positions'></a>

`positions` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The packed vertex positions \(3 floats per vertex\)\.

<a name='DiGi.GLTF.Classes.GLTFBatch.GLTFBatch(int,double,bool,float[],byte[],float[],int[],float[],float[]).colors'></a>

`colors` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The packed vertex colors \(4 bytes RGBA per vertex, normalized\)\.

<a name='DiGi.GLTF.Classes.GLTFBatch.GLTFBatch(int,double,bool,float[],byte[],float[],int[],float[],float[]).objectIds'></a>

`objectIds` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The packed per\-vertex object identifiers \(1 float per vertex\) indexing the batch entry list\.

<a name='DiGi.GLTF.Classes.GLTFBatch.GLTFBatch(int,double,bool,float[],byte[],float[],int[],float[],float[]).indexes'></a>

`indexes` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The packed indices \(3 per triangle, 2 per line segment, none for points\)\.

<a name='DiGi.GLTF.Classes.GLTFBatch.GLTFBatch(int,double,bool,float[],byte[],float[],int[],float[],float[]).min'></a>

`min` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The component\-wise minimum of the positions \(3 floats\)\.

<a name='DiGi.GLTF.Classes.GLTFBatch.GLTFBatch(int,double,bool,float[],byte[],float[],int[],float[],float[]).max'></a>

`max` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The component\-wise maximum of the positions \(3 floats\)\.
### Properties

<a name='DiGi.GLTF.Classes.GLTFBatch.Blended'></a>

## GLTFBatch\.Blended Property

Gets a value indicating whether the batch requires alpha blending\.

```csharp
public bool Blended { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GLTF.Classes.GLTFBatch.Colors'></a>

## GLTFBatch\.Colors Property

Gets the packed vertex colors \(4 bytes RGBA per vertex, normalized\)\.

```csharp
public byte[] Colors { get; }
```

#### Property Value
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

<a name='DiGi.GLTF.Classes.GLTFBatch.Indexes'></a>

## GLTFBatch\.Indexes Property

Gets the packed triangle indices \(3 ints per triangle\)\.

```csharp
public int[] Indexes { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

<a name='DiGi.GLTF.Classes.GLTFBatch.Max'></a>

## GLTFBatch\.Max Property

Gets the component\-wise maximum of the positions \(3 floats\)\.

```csharp
public float[] Max { get; }
```

#### Property Value
[System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

<a name='DiGi.GLTF.Classes.GLTFBatch.Min'></a>

## GLTFBatch\.Min Property

Gets the component\-wise minimum of the positions \(3 floats\)\.

```csharp
public float[] Min { get; }
```

#### Property Value
[System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

<a name='DiGi.GLTF.Classes.GLTFBatch.Mode'></a>

## GLTFBatch\.Mode Property

Gets the glTF primitive mode: 4 triangles, 1 lines, 0 points\.

```csharp
public int Mode { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GLTF.Classes.GLTFBatch.ObjectIds'></a>

## GLTFBatch\.ObjectIds Property

Gets the packed per\-vertex object identifiers \(1 float per vertex\) indexing the batch entry list\.

```csharp
public float[] ObjectIds { get; }
```

#### Property Value
[System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

<a name='DiGi.GLTF.Classes.GLTFBatch.PixelSize'></a>

## GLTFBatch\.PixelSize Property

Gets the line thickness or point size in screen pixels; [System\.Double\.NaN](https://learn.microsoft.com/en-us/dotnet/api/system.double.nan 'System\.Double\.NaN') for triangles or the viewer default\.

```csharp
public double PixelSize { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Classes.GLTFBatch.Positions'></a>

## GLTFBatch\.Positions Property

Gets the packed vertex positions \(3 floats per vertex\)\.

```csharp
public float[] Positions { get; }
```

#### Property Value
[System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

<a name='DiGi.GLTF.Classes.GLTFBatchEntry'></a>

## GLTFBatchEntry Class

Represents the identity of a single object inside a [GLTFBatch](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatch 'DiGi\.GLTF\.Classes\.GLTFBatch'): its reference, its serialized properties and its contiguous vertex and index ranges within the merged buffers\.

The index of the entry in the entry list is the object id encoded in the batch vertex attribute, allowing viewers to map a picked vertex back to the original object.

```csharp
public class GLTFBatchEntry
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → GLTFBatchEntry
### Constructors

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.GLTFBatchEntry(string,string,string,int,int,int,int,int)'></a>

## GLTFBatchEntry\(string, string, string, int, int, int, int, int\) Constructor

Initializes a new instance of the [GLTFBatchEntry](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatchEntry 'DiGi\.GLTF\.Classes\.GLTFBatchEntry') class\.

```csharp
public GLTFBatchEntry(string? reference, string? name, string? properties, int batchIndex, int vertexStart, int vertexCount, int indexStart, int indexCount);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.GLTFBatchEntry(string,string,string,int,int,int,int,int).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique reference identifying the source object\.

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.GLTFBatchEntry(string,string,string,int,int,int,int,int).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the source object\.

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.GLTFBatchEntry(string,string,string,int,int,int,int,int).properties'></a>

`properties` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON string with the properties of the source object\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.GLTFBatchEntry(string,string,string,int,int,int,int,int).batchIndex'></a>

`batchIndex` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The index of the [GLTFBatch](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatch 'DiGi\.GLTF\.Classes\.GLTFBatch') containing the object geometry\.

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.GLTFBatchEntry(string,string,string,int,int,int,int,int).vertexStart'></a>

`vertexStart` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first vertex of the object within the merged vertex buffers\.

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.GLTFBatchEntry(string,string,string,int,int,int,int,int).vertexCount'></a>

`vertexCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of vertices of the object\.

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.GLTFBatchEntry(string,string,string,int,int,int,int,int).indexStart'></a>

`indexStart` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first index of the object within the merged index buffer\.

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.GLTFBatchEntry(string,string,string,int,int,int,int,int).indexCount'></a>

`indexCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of indices of the object\.

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.GLTFBatchEntry(string,string,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFBatchRange_)'></a>

## GLTFBatchEntry\(string, string, string, List\<GLTFBatchRange\>\) Constructor

Initializes a new instance of the [GLTFBatchEntry](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatchEntry 'DiGi\.GLTF\.Classes\.GLTFBatchEntry') class for an object made of several parts\.

The batch, vertex and index members describe the first range, for consumers that read a single range.

```csharp
public GLTFBatchEntry(string? reference, string? name, string? properties, System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFBatchRange> ranges);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.GLTFBatchEntry(string,string,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFBatchRange_).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique reference identifying the source object\.

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.GLTFBatchEntry(string,string,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFBatchRange_).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the source object\.

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.GLTFBatchEntry(string,string,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFBatchRange_).properties'></a>

`properties` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON string with the properties of the source object\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.GLTFBatchEntry(string,string,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFBatchRange_).ranges'></a>

`ranges` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFBatchRange](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatchRange 'DiGi\.GLTF\.Classes\.GLTFBatchRange')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The [GLTFBatchRange](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatchRange 'DiGi\.GLTF\.Classes\.GLTFBatchRange') parts of the object, in the order surface, line sets, point sets; at least one\.
### Properties

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.BatchIndex'></a>

## GLTFBatchEntry\.BatchIndex Property

Gets the index of the [GLTFBatch](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatch 'DiGi\.GLTF\.Classes\.GLTFBatch') containing the object geometry\.

```csharp
public int BatchIndex { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.IndexCount'></a>

## GLTFBatchEntry\.IndexCount Property

Gets the number of indices of the object\.

```csharp
public int IndexCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.IndexStart'></a>

## GLTFBatchEntry\.IndexStart Property

Gets the first index of the object within the merged index buffer\.

```csharp
public int IndexStart { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.Name'></a>

## GLTFBatchEntry\.Name Property

Gets the display name of the source object\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.Properties'></a>

## GLTFBatchEntry\.Properties Property

Gets the JSON string with the properties of the source object\.

```csharp
public string? Properties { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.Ranges'></a>

## GLTFBatchEntry\.Ranges Property

Gets the [GLTFBatchRange](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatchRange 'DiGi\.GLTF\.Classes\.GLTFBatchRange') parts of the object, in the order surface, line sets, point sets\.

```csharp
public System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFBatchRange> Ranges { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFBatchRange](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatchRange 'DiGi\.GLTF\.Classes\.GLTFBatchRange')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.Reference'></a>

## GLTFBatchEntry\.Reference Property

Gets the unique reference identifying the source object\.

```csharp
public string? Reference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.VertexCount'></a>

## GLTFBatchEntry\.VertexCount Property

Gets the number of vertices of the object\.

```csharp
public int VertexCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GLTF.Classes.GLTFBatchEntry.VertexStart'></a>

## GLTFBatchEntry\.VertexStart Property

Gets the first vertex of the object within the merged vertex buffers\.

```csharp
public int VertexStart { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GLTF.Classes.GLTFBatchRange'></a>

## GLTFBatchRange Class

Represents one part of a batched object \(its surface, a line set or a point set\): the [GLTFBatch](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatch 'DiGi\.GLTF\.Classes\.GLTFBatch') holding it and its contiguous vertex and index ranges\.

```csharp
public class GLTFBatchRange
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → GLTFBatchRange
### Constructors

<a name='DiGi.GLTF.Classes.GLTFBatchRange.GLTFBatchRange(int,int,int,int,int,string)'></a>

## GLTFBatchRange\(int, int, int, int, int, string\) Constructor

Initializes a new instance of the [GLTFBatchRange](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatchRange 'DiGi\.GLTF\.Classes\.GLTFBatchRange') class\.

```csharp
public GLTFBatchRange(int batchIndex, int vertexStart, int vertexCount, int indexStart, int indexCount, string kind);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFBatchRange.GLTFBatchRange(int,int,int,int,int,string).batchIndex'></a>

`batchIndex` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The index of the [GLTFBatch](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatch 'DiGi\.GLTF\.Classes\.GLTFBatch') containing the part\.

<a name='DiGi.GLTF.Classes.GLTFBatchRange.GLTFBatchRange(int,int,int,int,int,string).vertexStart'></a>

`vertexStart` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first vertex of the part within the batch vertex buffers\.

<a name='DiGi.GLTF.Classes.GLTFBatchRange.GLTFBatchRange(int,int,int,int,int,string).vertexCount'></a>

`vertexCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of vertices of the part\.

<a name='DiGi.GLTF.Classes.GLTFBatchRange.GLTFBatchRange(int,int,int,int,int,string).indexStart'></a>

`indexStart` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first index of the part within the batch index buffer\.

<a name='DiGi.GLTF.Classes.GLTFBatchRange.GLTFBatchRange(int,int,int,int,int,string).indexCount'></a>

`indexCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of indices of the part \(0 for points\)\.

<a name='DiGi.GLTF.Classes.GLTFBatchRange.GLTFBatchRange(int,int,int,int,int,string).kind'></a>

`kind` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The kind of the part: mesh, lines or points\.
### Properties

<a name='DiGi.GLTF.Classes.GLTFBatchRange.BatchIndex'></a>

## GLTFBatchRange\.BatchIndex Property

Gets the index of the [GLTFBatch](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFBatch 'DiGi\.GLTF\.Classes\.GLTFBatch') containing the part\.

```csharp
public int BatchIndex { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GLTF.Classes.GLTFBatchRange.IndexCount'></a>

## GLTFBatchRange\.IndexCount Property

Gets the number of indices of the part \(0 for points\)\.

```csharp
public int IndexCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GLTF.Classes.GLTFBatchRange.IndexStart'></a>

## GLTFBatchRange\.IndexStart Property

Gets the first index of the part within the batch index buffer\.

```csharp
public int IndexStart { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GLTF.Classes.GLTFBatchRange.Kind'></a>

## GLTFBatchRange\.Kind Property

Gets the kind of the part: mesh, lines or points\.

```csharp
public string Kind { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Classes.GLTFBatchRange.VertexCount'></a>

## GLTFBatchRange\.VertexCount Property

Gets the number of vertices of the part\.

```csharp
public int VertexCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GLTF.Classes.GLTFBatchRange.VertexStart'></a>

## GLTFBatchRange\.VertexStart Property

Gets the first vertex of the part within the batch vertex buffers\.

```csharp
public int VertexStart { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GLTF.Classes.GLTFCamera'></a>

## GLTFCamera Class

Represents a camera within a [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene'), defined by its position, target, field of view and automatic framing behavior\.

```csharp
public class GLTFCamera : DiGi.Core.Classes.SerializableObject, DiGi.GLTF.Interfaces.IGLTFSerializableObject, DiGi.GLTF.Interfaces.IGLTFObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → GLTFCamera

Implements [IGLTFSerializableObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFSerializableObject 'DiGi\.GLTF\.Interfaces\.IGLTFSerializableObject'), [IGLTFObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFObject 'DiGi\.GLTF\.Interfaces\.IGLTFObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GLTF.Classes.GLTFCamera.GLTFCamera(DiGi.GLTF.Classes.GLTFCamera)'></a>

## GLTFCamera\(GLTFCamera\) Constructor

Initializes a new instance of the [GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera') class by copying an existing [GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera') instance\.

```csharp
public GLTFCamera(DiGi.GLTF.Classes.GLTFCamera? gLTFCamera);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFCamera.GLTFCamera(DiGi.GLTF.Classes.GLTFCamera).gLTFCamera'></a>

`gLTFCamera` [GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera')

The [GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera') instance to copy from\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFCamera.GLTFCamera(string,DiGi.Geometry.Spatial.Classes.Point3D,DiGi.Geometry.Spatial.Classes.Point3D,double,bool)'></a>

## GLTFCamera\(string, Point3D, Point3D, double, bool\) Constructor

Initializes a new instance of the [GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera') class\.

```csharp
public GLTFCamera(string? name, DiGi.Geometry.Spatial.Classes.Point3D? position, DiGi.Geometry.Spatial.Classes.Point3D? target, double fieldOfView, bool autoFrame);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFCamera.GLTFCamera(string,DiGi.Geometry.Spatial.Classes.Point3D,DiGi.Geometry.Spatial.Classes.Point3D,double,bool).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the camera\.

<a name='DiGi.GLTF.Classes.GLTFCamera.GLTFCamera(string,DiGi.Geometry.Spatial.Classes.Point3D,DiGi.Geometry.Spatial.Classes.Point3D,double,bool).position'></a>

`position` [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')

The [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') position of the camera\. This value can be null when [autoFrame](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera.GLTFCamera(string,DiGi.Geometry.Spatial.Classes.Point3D,DiGi.Geometry.Spatial.Classes.Point3D,double,bool).autoFrame 'DiGi\.GLTF\.Classes\.GLTFCamera\.GLTFCamera\(string, DiGi\.Geometry\.Spatial\.Classes\.Point3D, DiGi\.Geometry\.Spatial\.Classes\.Point3D, double, bool\)\.autoFrame') is true\.

<a name='DiGi.GLTF.Classes.GLTFCamera.GLTFCamera(string,DiGi.Geometry.Spatial.Classes.Point3D,DiGi.Geometry.Spatial.Classes.Point3D,double,bool).target'></a>

`target` [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')

The [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') the camera looks at\. This value can be null when [autoFrame](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera.GLTFCamera(string,DiGi.Geometry.Spatial.Classes.Point3D,DiGi.Geometry.Spatial.Classes.Point3D,double,bool).autoFrame 'DiGi\.GLTF\.Classes\.GLTFCamera\.GLTFCamera\(string, DiGi\.Geometry\.Spatial\.Classes\.Point3D, DiGi\.Geometry\.Spatial\.Classes\.Point3D, double, bool\)\.autoFrame') is true\.

<a name='DiGi.GLTF.Classes.GLTFCamera.GLTFCamera(string,DiGi.Geometry.Spatial.Classes.Point3D,DiGi.Geometry.Spatial.Classes.Point3D,double,bool).fieldOfView'></a>

`fieldOfView` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The vertical field of view in degrees\.

<a name='DiGi.GLTF.Classes.GLTFCamera.GLTFCamera(string,DiGi.Geometry.Spatial.Classes.Point3D,DiGi.Geometry.Spatial.Classes.Point3D,double,bool).autoFrame'></a>

`autoFrame` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether the camera automatically frames the whole scene bounding box on load\.

<a name='DiGi.GLTF.Classes.GLTFCamera.GLTFCamera(System.Text.Json.Nodes.JsonObject)'></a>

## GLTFCamera\(JsonObject\) Constructor

Initializes a new instance of the [GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera') class using the specified [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')\.

```csharp
public GLTFCamera(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFCamera.GLTFCamera(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the data to initialize the camera\. This value can be null\.
### Properties

<a name='DiGi.GLTF.Classes.GLTFCamera.AutoFrame'></a>

## GLTFCamera\.AutoFrame Property

Gets a value indicating whether the camera automatically frames the whole scene bounding box on load\.

```csharp
public bool AutoFrame { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GLTF.Classes.GLTFCamera.FieldOfView'></a>

## GLTFCamera\.FieldOfView Property

Gets the vertical field of view in degrees\.

```csharp
public double FieldOfView { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Classes.GLTFCamera.Name'></a>

## GLTFCamera\.Name Property

Gets the display name of the camera\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Classes.GLTFCamera.Position'></a>

## GLTFCamera\.Position Property

Gets the [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') position of the camera\.

```csharp
public DiGi.Geometry.Spatial.Classes.Point3D? Position { get; }
```

#### Property Value
[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')

<a name='DiGi.GLTF.Classes.GLTFCamera.Target'></a>

## GLTFCamera\.Target Property

Gets the [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') the camera looks at\.

```csharp
public DiGi.Geometry.Spatial.Classes.Point3D? Target { get; }
```

#### Property Value
[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')

<a name='DiGi.GLTF.Classes.GLTFConversionSummary'></a>

## GLTFConversionSummary Class

Summarises a conversion of objects to a [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene'): how many nodes of each kind were drawn, how many objects of each type could not be drawn, and how many were hidden by their appearance\.

```csharp
public class GLTFConversionSummary : DiGi.Core.Classes.SerializableObject, DiGi.GLTF.Interfaces.IGLTFSerializableObject, DiGi.GLTF.Interfaces.IGLTFObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → GLTFConversionSummary

Implements [IGLTFSerializableObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFSerializableObject 'DiGi\.GLTF\.Interfaces\.IGLTFSerializableObject'), [IGLTFObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFObject 'DiGi\.GLTF\.Interfaces\.IGLTFObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GLTF.Classes.GLTFConversionSummary.GLTFConversionSummary(DiGi.GLTF.Classes.GLTFConversionSummary)'></a>

## GLTFConversionSummary\(GLTFConversionSummary\) Constructor

Initializes a new instance of the [GLTFConversionSummary](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFConversionSummary 'DiGi\.GLTF\.Classes\.GLTFConversionSummary') class by copying an existing [GLTFConversionSummary](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFConversionSummary 'DiGi\.GLTF\.Classes\.GLTFConversionSummary') instance\.

```csharp
public GLTFConversionSummary(DiGi.GLTF.Classes.GLTFConversionSummary? gLTFConversionSummary);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFConversionSummary.GLTFConversionSummary(DiGi.GLTF.Classes.GLTFConversionSummary).gLTFConversionSummary'></a>

`gLTFConversionSummary` [GLTFConversionSummary](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFConversionSummary 'DiGi\.GLTF\.Classes\.GLTFConversionSummary')

The [GLTFConversionSummary](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFConversionSummary 'DiGi\.GLTF\.Classes\.GLTFConversionSummary') instance to copy from\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFConversionSummary.GLTFConversionSummary(System.Collections.Generic.IDictionary_string,int_,System.Collections.Generic.IDictionary_string,int_,int)'></a>

## GLTFConversionSummary\(IDictionary\<string,int\>, IDictionary\<string,int\>, int\) Constructor

Initializes a new instance of the [GLTFConversionSummary](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFConversionSummary 'DiGi\.GLTF\.Classes\.GLTFConversionSummary') class\.

```csharp
public GLTFConversionSummary(System.Collections.Generic.IDictionary<string,int>? drawn, System.Collections.Generic.IDictionary<string,int>? notDrawn, int hidden);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFConversionSummary.GLTFConversionSummary(System.Collections.Generic.IDictionary_string,int_,System.Collections.Generic.IDictionary_string,int_,int).drawn'></a>

`drawn` [System\.Collections\.Generic\.IDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')

The number of drawn nodes per node name \(the short type name of the source\)\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFConversionSummary.GLTFConversionSummary(System.Collections.Generic.IDictionary_string,int_,System.Collections.Generic.IDictionary_string,int_,int).notDrawn'></a>

`notDrawn` [System\.Collections\.Generic\.IDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')

The number of objects that could not be drawn per short type name\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFConversionSummary.GLTFConversionSummary(System.Collections.Generic.IDictionary_string,int_,System.Collections.Generic.IDictionary_string,int_,int).hidden'></a>

`hidden` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of objects hidden by their appearance\.

<a name='DiGi.GLTF.Classes.GLTFConversionSummary.GLTFConversionSummary(System.Text.Json.Nodes.JsonObject)'></a>

## GLTFConversionSummary\(JsonObject\) Constructor

Initializes a new instance of the [GLTFConversionSummary](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFConversionSummary 'DiGi\.GLTF\.Classes\.GLTFConversionSummary') class using the specified [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')\.

```csharp
public GLTFConversionSummary(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFConversionSummary.GLTFConversionSummary(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the data to initialize the summary\. This value can be null\.
### Properties

<a name='DiGi.GLTF.Classes.GLTFConversionSummary.Drawn'></a>

## GLTFConversionSummary\.Drawn Property

Gets a copy of the number of drawn nodes per node name \(the short type name of the source\)\.

```csharp
public System.Collections.Generic.Dictionary<string,int>? Drawn { get; }
```

#### Property Value
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

<a name='DiGi.GLTF.Classes.GLTFConversionSummary.Hidden'></a>

## GLTFConversionSummary\.Hidden Property

Gets the number of objects hidden by their appearance\.

```csharp
public int Hidden { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GLTF.Classes.GLTFConversionSummary.NotDrawn'></a>

## GLTFConversionSummary\.NotDrawn Property

Gets a copy of the number of objects that could not be drawn per short type name\.

```csharp
public System.Collections.Generic.Dictionary<string,int>? NotDrawn { get; }
```

#### Property Value
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

<a name='DiGi.GLTF.Classes.GLTFLight'></a>

## GLTFLight Class

Represents a light source within a [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene'), defined by its type, color, intensity, direction and position\.

```csharp
public class GLTFLight : DiGi.Core.Classes.SerializableObject, DiGi.GLTF.Interfaces.IGLTFSerializableObject, DiGi.GLTF.Interfaces.IGLTFObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → GLTFLight

Implements [IGLTFSerializableObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFSerializableObject 'DiGi\.GLTF\.Interfaces\.IGLTFSerializableObject'), [IGLTFObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFObject 'DiGi\.GLTF\.Interfaces\.IGLTFObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GLTF.Classes.GLTFLight.GLTFLight(DiGi.GLTF.Classes.GLTFLight)'></a>

## GLTFLight\(GLTFLight\) Constructor

Initializes a new instance of the [GLTFLight](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight 'DiGi\.GLTF\.Classes\.GLTFLight') class by copying an existing [GLTFLight](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight 'DiGi\.GLTF\.Classes\.GLTFLight') instance\.

```csharp
public GLTFLight(DiGi.GLTF.Classes.GLTFLight? gLTFLight);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFLight.GLTFLight(DiGi.GLTF.Classes.GLTFLight).gLTFLight'></a>

`gLTFLight` [GLTFLight](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight 'DiGi\.GLTF\.Classes\.GLTFLight')

The [GLTFLight](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight 'DiGi\.GLTF\.Classes\.GLTFLight') instance to copy from\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFLight.GLTFLight(string,DiGi.GLTF.Enums.LightType,DiGi.Core.Classes.Color,double,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Classes.Point3D)'></a>

## GLTFLight\(string, LightType, Color, double, Vector3D, Point3D\) Constructor

Initializes a new instance of the [GLTFLight](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight 'DiGi\.GLTF\.Classes\.GLTFLight') class\.

```csharp
public GLTFLight(string? name, DiGi.GLTF.Enums.LightType lightType, DiGi.Core.Classes.Color? color, double intensity, DiGi.Geometry.Spatial.Classes.Vector3D? direction, DiGi.Geometry.Spatial.Classes.Point3D? position);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFLight.GLTFLight(string,DiGi.GLTF.Enums.LightType,DiGi.Core.Classes.Color,double,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Classes.Point3D).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the light\.

<a name='DiGi.GLTF.Classes.GLTFLight.GLTFLight(string,DiGi.GLTF.Enums.LightType,DiGi.Core.Classes.Color,double,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Classes.Point3D).lightType'></a>

`lightType` [LightType](DiGi.GLTF.Enums.md#DiGi.GLTF.Enums.LightType 'DiGi\.GLTF\.Enums\.LightType')

The [LightType](DiGi.GLTF.Enums.md#DiGi.GLTF.Enums.LightType 'DiGi\.GLTF\.Enums\.LightType') of the light\.

<a name='DiGi.GLTF.Classes.GLTFLight.GLTFLight(string,DiGi.GLTF.Enums.LightType,DiGi.Core.Classes.Color,double,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Classes.Point3D).color'></a>

`color` [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

The [Color](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight.Color 'DiGi\.GLTF\.Classes\.GLTFLight\.Color') of the emitted light\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFLight.GLTFLight(string,DiGi.GLTF.Enums.LightType,DiGi.Core.Classes.Color,double,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Classes.Point3D).intensity'></a>

`intensity` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The intensity of the light where 1 is the default full intensity\.

<a name='DiGi.GLTF.Classes.GLTFLight.GLTFLight(string,DiGi.GLTF.Enums.LightType,DiGi.Core.Classes.Color,double,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Classes.Point3D).direction'></a>

`direction` [DiGi\.Geometry\.Spatial\.Classes\.Vector3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.vector3d 'DiGi\.Geometry\.Spatial\.Classes\.Vector3D')

The [DiGi\.Geometry\.Spatial\.Classes\.Vector3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.vector3d 'DiGi\.Geometry\.Spatial\.Classes\.Vector3D') direction of the light rays for directional lights\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFLight.GLTFLight(string,DiGi.GLTF.Enums.LightType,DiGi.Core.Classes.Color,double,DiGi.Geometry.Spatial.Classes.Vector3D,DiGi.Geometry.Spatial.Classes.Point3D).position'></a>

`position` [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')

The [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') position of the light for point lights\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFLight.GLTFLight(System.Text.Json.Nodes.JsonObject)'></a>

## GLTFLight\(JsonObject\) Constructor

Initializes a new instance of the [GLTFLight](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight 'DiGi\.GLTF\.Classes\.GLTFLight') class using the specified [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')\.

```csharp
public GLTFLight(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFLight.GLTFLight(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the data to initialize the light\. This value can be null\.
### Properties

<a name='DiGi.GLTF.Classes.GLTFLight.Color'></a>

## GLTFLight\.Color Property

Gets the [Color](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight.Color 'DiGi\.GLTF\.Classes\.GLTFLight\.Color') of the emitted light\.

```csharp
public DiGi.Core.Classes.Color? Color { get; }
```

#### Property Value
[DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

<a name='DiGi.GLTF.Classes.GLTFLight.Direction'></a>

## GLTFLight\.Direction Property

Gets the [DiGi\.Geometry\.Spatial\.Classes\.Vector3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.vector3d 'DiGi\.Geometry\.Spatial\.Classes\.Vector3D') direction of the light rays for directional lights\.

```csharp
public DiGi.Geometry.Spatial.Classes.Vector3D? Direction { get; }
```

#### Property Value
[DiGi\.Geometry\.Spatial\.Classes\.Vector3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.vector3d 'DiGi\.Geometry\.Spatial\.Classes\.Vector3D')

<a name='DiGi.GLTF.Classes.GLTFLight.Intensity'></a>

## GLTFLight\.Intensity Property

Gets the intensity of the light where 1 is the default full intensity\.

```csharp
public double Intensity { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Classes.GLTFLight.LightType'></a>

## GLTFLight\.LightType Property

Gets the [LightType](DiGi.GLTF.Enums.md#DiGi.GLTF.Enums.LightType 'DiGi\.GLTF\.Enums\.LightType') of the light\.

```csharp
public DiGi.GLTF.Enums.LightType LightType { get; }
```

#### Property Value
[LightType](DiGi.GLTF.Enums.md#DiGi.GLTF.Enums.LightType 'DiGi\.GLTF\.Enums\.LightType')

<a name='DiGi.GLTF.Classes.GLTFLight.Name'></a>

## GLTFLight\.Name Property

Gets the display name of the light\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Classes.GLTFLight.Position'></a>

## GLTFLight\.Position Property

Gets the [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') position of the light for point lights\.

```csharp
public DiGi.Geometry.Spatial.Classes.Point3D? Position { get; }
```

#### Property Value
[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')

<a name='DiGi.GLTF.Classes.GLTFLineSet'></a>

## GLTFLineSet Class

Represents a set of line segments of a [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') drawn with one colour, opacity and screen\-space thickness\.

```csharp
public class GLTFLineSet : DiGi.Core.Classes.SerializableObject, DiGi.GLTF.Interfaces.IGLTFSerializableObject, DiGi.GLTF.Interfaces.IGLTFObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → GLTFLineSet

Implements [IGLTFSerializableObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFSerializableObject 'DiGi\.GLTF\.Interfaces\.IGLTFSerializableObject'), [IGLTFObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFObject 'DiGi\.GLTF\.Interfaces\.IGLTFObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GLTF.Classes.GLTFLineSet.GLTFLineSet(bool,System.Collections.Generic.List_DiGi.Geometry.Spatial.Classes.Segment3D_,DiGi.Core.Classes.Color,double,double)'></a>

## GLTFLineSet\(bool, List\<Segment3D\>, Color, double, double\) Constructor

Initializes a new instance of the [GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet') class adopting the given instances without cloning\.

Performance path for large scene generation: the caller transfers ownership of [segment3Ds](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet.GLTFLineSet(bool,System.Collections.Generic.List_DiGi.Geometry.Spatial.Classes.Segment3D_,DiGi.Core.Classes.Color,double,double).segment3Ds 'DiGi\.GLTF\.Classes\.GLTFLineSet\.GLTFLineSet\(bool, System\.Collections\.Generic\.List\<DiGi\.Geometry\.Spatial\.Classes\.Segment3D\>, DiGi\.Core\.Classes\.Color, double, double\)\.segment3Ds') and [color](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet.GLTFLineSet(bool,System.Collections.Generic.List_DiGi.Geometry.Spatial.Classes.Segment3D_,DiGi.Core.Classes.Color,double,double).color 'DiGi\.GLTF\.Classes\.GLTFLineSet\.GLTFLineSet\(bool, System\.Collections\.Generic\.List\<DiGi\.Geometry\.Spatial\.Classes\.Segment3D\>, DiGi\.Core\.Classes\.Color, double, double\)\.color') and must not mutate them afterwards.

```csharp
internal GLTFLineSet(bool adopt, System.Collections.Generic.List<DiGi.Geometry.Spatial.Classes.Segment3D>? segment3Ds, DiGi.Core.Classes.Color? color, double opacity, double thickness);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFLineSet.GLTFLineSet(bool,System.Collections.Generic.List_DiGi.Geometry.Spatial.Classes.Segment3D_,DiGi.Core.Classes.Color,double,double).adopt'></a>

`adopt` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Signature discriminator; always pass true\.

<a name='DiGi.GLTF.Classes.GLTFLineSet.GLTFLineSet(bool,System.Collections.Generic.List_DiGi.Geometry.Spatial.Classes.Segment3D_,DiGi.Core.Classes.Color,double,double).segment3Ds'></a>

`segment3Ds` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Geometry\.Spatial\.Classes\.Segment3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.segment3d 'DiGi\.Geometry\.Spatial\.Classes\.Segment3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The [DiGi\.Geometry\.Spatial\.Classes\.Segment3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.segment3d 'DiGi\.Geometry\.Spatial\.Classes\.Segment3D') list adopted by the set\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFLineSet.GLTFLineSet(bool,System.Collections.Generic.List_DiGi.Geometry.Spatial.Classes.Segment3D_,DiGi.Core.Classes.Color,double,double).color'></a>

`color` [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

The [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color') adopted by the set\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFLineSet.GLTFLineSet(bool,System.Collections.Generic.List_DiGi.Geometry.Spatial.Classes.Segment3D_,DiGi.Core.Classes.Color,double,double).opacity'></a>

`opacity` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The opacity of the lines\.

<a name='DiGi.GLTF.Classes.GLTFLineSet.GLTFLineSet(bool,System.Collections.Generic.List_DiGi.Geometry.Spatial.Classes.Segment3D_,DiGi.Core.Classes.Color,double,double).thickness'></a>

`thickness` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The line thickness in screen pixels\.

<a name='DiGi.GLTF.Classes.GLTFLineSet.GLTFLineSet(DiGi.GLTF.Classes.GLTFLineSet)'></a>

## GLTFLineSet\(GLTFLineSet\) Constructor

Initializes a new instance of the [GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet') class by copying an existing [GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet') instance\.

```csharp
public GLTFLineSet(DiGi.GLTF.Classes.GLTFLineSet? gLTFLineSet);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFLineSet.GLTFLineSet(DiGi.GLTF.Classes.GLTFLineSet).gLTFLineSet'></a>

`gLTFLineSet` [GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet')

The [GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet') instance to copy from\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFLineSet.GLTFLineSet(System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Segment3D_,DiGi.Core.Classes.Color,double,double)'></a>

## GLTFLineSet\(IEnumerable\<Segment3D\>, Color, double, double\) Constructor

Initializes a new instance of the [GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet') class\.

```csharp
public GLTFLineSet(System.Collections.Generic.IEnumerable<DiGi.Geometry.Spatial.Classes.Segment3D>? segment3Ds, DiGi.Core.Classes.Color? color, double opacity, double thickness);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFLineSet.GLTFLineSet(System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Segment3D_,DiGi.Core.Classes.Color,double,double).segment3Ds'></a>

`segment3Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Geometry\.Spatial\.Classes\.Segment3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.segment3d 'DiGi\.Geometry\.Spatial\.Classes\.Segment3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [DiGi\.Geometry\.Spatial\.Classes\.Segment3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.segment3d 'DiGi\.Geometry\.Spatial\.Classes\.Segment3D') instances of the set\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFLineSet.GLTFLineSet(System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Segment3D_,DiGi.Core.Classes.Color,double,double).color'></a>

`color` [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

The [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color') of the lines\. If this value is null, the colour of the node is used\.

<a name='DiGi.GLTF.Classes.GLTFLineSet.GLTFLineSet(System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Segment3D_,DiGi.Core.Classes.Color,double,double).opacity'></a>

`opacity` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The opacity of the lines where 1 is fully opaque and 0 is fully transparent\.

<a name='DiGi.GLTF.Classes.GLTFLineSet.GLTFLineSet(System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Segment3D_,DiGi.Core.Classes.Color,double,double).thickness'></a>

`thickness` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The line thickness in screen pixels; [System\.Double\.NaN](https://learn.microsoft.com/en-us/dotnet/api/system.double.nan 'System\.Double\.NaN') or a value less than or equal to 0 means the viewer default\.

<a name='DiGi.GLTF.Classes.GLTFLineSet.GLTFLineSet(System.Text.Json.Nodes.JsonObject)'></a>

## GLTFLineSet\(JsonObject\) Constructor

Initializes a new instance of the [GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet') class using the specified [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')\.

```csharp
public GLTFLineSet(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFLineSet.GLTFLineSet(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the data to initialize the set\. This value can be null\.
### Properties

<a name='DiGi.GLTF.Classes.GLTFLineSet.Color'></a>

## GLTFLineSet\.Color Property

Gets the [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color') of the lines; null means the colour of the node\.

```csharp
public DiGi.Core.Classes.Color? Color { get; }
```

#### Property Value
[DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

<a name='DiGi.GLTF.Classes.GLTFLineSet.Color_Direct'></a>

## GLTFLineSet\.Color\_Direct Property

Gets the [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color') of the lines without cloning\.

Performance path for large scene generation: the returned instance must not be mutated.

```csharp
internal DiGi.Core.Classes.Color? Color_Direct { internal get; }
```

#### Property Value
[DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

<a name='DiGi.GLTF.Classes.GLTFLineSet.Opacity'></a>

## GLTFLineSet\.Opacity Property

Gets the opacity of the lines where 1 is fully opaque and 0 is fully transparent\.

```csharp
public double Opacity { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Classes.GLTFLineSet.Segment3Ds'></a>

## GLTFLineSet\.Segment3Ds Property

Gets copies of the [DiGi\.Geometry\.Spatial\.Classes\.Segment3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.segment3d 'DiGi\.Geometry\.Spatial\.Classes\.Segment3D') instances of the set\.

```csharp
public System.Collections.Generic.List<DiGi.Geometry.Spatial.Classes.Segment3D>? Segment3Ds { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Geometry\.Spatial\.Classes\.Segment3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.segment3d 'DiGi\.Geometry\.Spatial\.Classes\.Segment3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GLTF.Classes.GLTFLineSet.Segment3Ds_Direct'></a>

## GLTFLineSet\.Segment3Ds\_Direct Property

Gets the [DiGi\.Geometry\.Spatial\.Classes\.Segment3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.segment3d 'DiGi\.Geometry\.Spatial\.Classes\.Segment3D') instances of the set without cloning\.

Performance path for large scene generation: the returned instances must not be mutated.

```csharp
internal System.Collections.Generic.List<DiGi.Geometry.Spatial.Classes.Segment3D>? Segment3Ds_Direct { internal get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Geometry\.Spatial\.Classes\.Segment3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.segment3d 'DiGi\.Geometry\.Spatial\.Classes\.Segment3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GLTF.Classes.GLTFLineSet.Thickness'></a>

## GLTFLineSet\.Thickness Property

Gets the line thickness in screen pixels; [System\.Double\.NaN](https://learn.microsoft.com/en-us/dotnet/api/system.double.nan 'System\.Double\.NaN') or a value less than or equal to 0 means the viewer default\.

```csharp
public double Thickness { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Classes.GLTFModel'></a>

## GLTFModel Class

Represents a model holding multiple [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') instances together with general model properties\.

```csharp
public class GLTFModel : DiGi.Core.Classes.SerializableObject, DiGi.GLTF.Interfaces.IGLTFSerializableObject, DiGi.GLTF.Interfaces.IGLTFObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → GLTFModel

Implements [IGLTFSerializableObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFSerializableObject 'DiGi\.GLTF\.Interfaces\.IGLTFSerializableObject'), [IGLTFObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFObject 'DiGi\.GLTF\.Interfaces\.IGLTFObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GLTF.Classes.GLTFModel.GLTFModel(DiGi.GLTF.Classes.GLTFModel)'></a>

## GLTFModel\(GLTFModel\) Constructor

Initializes a new instance of the [GLTFModel](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFModel 'DiGi\.GLTF\.Classes\.GLTFModel') class by copying an existing [GLTFModel](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFModel 'DiGi\.GLTF\.Classes\.GLTFModel') instance\.

```csharp
public GLTFModel(DiGi.GLTF.Classes.GLTFModel? gLTFModel);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFModel.GLTFModel(DiGi.GLTF.Classes.GLTFModel).gLTFModel'></a>

`gLTFModel` [GLTFModel](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFModel 'DiGi\.GLTF\.Classes\.GLTFModel')

The [GLTFModel](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFModel 'DiGi\.GLTF\.Classes\.GLTFModel') instance to copy from\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFModel.GLTFModel(string,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFScene_)'></a>

## GLTFModel\(string, string, IEnumerable\<GLTFScene\>\) Constructor

Initializes a new instance of the [GLTFModel](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFModel 'DiGi\.GLTF\.Classes\.GLTFModel') class\.

```csharp
public GLTFModel(string? name, string? description, System.Collections.Generic.IEnumerable<DiGi.GLTF.Classes.GLTFScene>? scenes);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFModel.GLTFModel(string,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFScene_).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the model\.

<a name='DiGi.GLTF.Classes.GLTFModel.GLTFModel(string,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFScene_).description'></a>

`description` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The description of the model\.

<a name='DiGi.GLTF.Classes.GLTFModel.GLTFModel(string,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFScene_).scenes'></a>

`scenes` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') instances contained in the model\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFModel.GLTFModel(System.Text.Json.Nodes.JsonObject)'></a>

## GLTFModel\(JsonObject\) Constructor

Initializes a new instance of the [GLTFModel](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFModel 'DiGi\.GLTF\.Classes\.GLTFModel') class using the specified [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')\.

```csharp
public GLTFModel(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFModel.GLTFModel(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the data to initialize the model\. This value can be null\.
### Properties

<a name='DiGi.GLTF.Classes.GLTFModel.Description'></a>

## GLTFModel\.Description Property

Gets the description of the model\.

```csharp
public string? Description { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Classes.GLTFModel.Name'></a>

## GLTFModel\.Name Property

Gets the display name of the model\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Classes.GLTFModel.Scenes'></a>

## GLTFModel\.Scenes Property

Gets the [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') instances contained in the model\.

```csharp
public System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFScene>? Scenes { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GLTF.Classes.GLTFNode'></a>

## GLTFNode Class

Represents a single displayable and selectable object within a [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene'), holding triangulated geometry, styling and the serialized properties of the source object\.

```csharp
public class GLTFNode : DiGi.Core.Classes.SerializableObject, DiGi.GLTF.Interfaces.IGLTFSerializableObject, DiGi.GLTF.Interfaces.IGLTFObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → GLTFNode

Implements [IGLTFSerializableObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFSerializableObject 'DiGi\.GLTF\.Interfaces\.IGLTFSerializableObject'), [IGLTFObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFObject 'DiGi\.GLTF\.Interfaces\.IGLTFObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(bool,string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFPointSet_)'></a>

## GLTFNode\(bool, string, string, Mesh3D, Color, double, string, List\<GLTFLineSet\>, List\<GLTFPointSet\>\) Constructor

Initializes a new instance of the [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') class adopting the given instances without cloning\.

Performance path for large scene generation: the caller transfers ownership of [mesh3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode.GLTFNode(bool,string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFPointSet_).mesh3D 'DiGi\.GLTF\.Classes\.GLTFNode\.GLTFNode\(bool, string, string, DiGi\.Geometry\.Spatial\.Classes\.Mesh3D, DiGi\.Core\.Classes\.Color, double, string, System\.Collections\.Generic\.List\<DiGi\.GLTF\.Classes\.GLTFLineSet\>, System\.Collections\.Generic\.List\<DiGi\.GLTF\.Classes\.GLTFPointSet\>\)\.mesh3D'), [color](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode.GLTFNode(bool,string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFPointSet_).color 'DiGi\.GLTF\.Classes\.GLTFNode\.GLTFNode\(bool, string, string, DiGi\.Geometry\.Spatial\.Classes\.Mesh3D, DiGi\.Core\.Classes\.Color, double, string, System\.Collections\.Generic\.List\<DiGi\.GLTF\.Classes\.GLTFLineSet\>, System\.Collections\.Generic\.List\<DiGi\.GLTF\.Classes\.GLTFPointSet\>\)\.color'), [lineSets](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode.GLTFNode(bool,string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFPointSet_).lineSets 'DiGi\.GLTF\.Classes\.GLTFNode\.GLTFNode\(bool, string, string, DiGi\.Geometry\.Spatial\.Classes\.Mesh3D, DiGi\.Core\.Classes\.Color, double, string, System\.Collections\.Generic\.List\<DiGi\.GLTF\.Classes\.GLTFLineSet\>, System\.Collections\.Generic\.List\<DiGi\.GLTF\.Classes\.GLTFPointSet\>\)\.lineSets') and [pointSets](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode.GLTFNode(bool,string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFPointSet_).pointSets 'DiGi\.GLTF\.Classes\.GLTFNode\.GLTFNode\(bool, string, string, DiGi\.Geometry\.Spatial\.Classes\.Mesh3D, DiGi\.Core\.Classes\.Color, double, string, System\.Collections\.Generic\.List\<DiGi\.GLTF\.Classes\.GLTFLineSet\>, System\.Collections\.Generic\.List\<DiGi\.GLTF\.Classes\.GLTFPointSet\>\)\.pointSets') and must not mutate them afterwards.

```csharp
internal GLTFNode(bool adopt, string? name, string? reference, DiGi.Geometry.Spatial.Classes.Mesh3D? mesh3D, DiGi.Core.Classes.Color? color, double opacity, string? properties, System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFLineSet>? lineSets=null, System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFPointSet>? pointSets=null);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(bool,string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFPointSet_).adopt'></a>

`adopt` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Signature discriminator; always pass true\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(bool,string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFPointSet_).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the node\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(bool,string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFPointSet_).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique reference identifying the source object of the node\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(bool,string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFPointSet_).mesh3D'></a>

`mesh3D` [DiGi\.Geometry\.Spatial\.Classes\.Mesh3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.mesh3d 'DiGi\.Geometry\.Spatial\.Classes\.Mesh3D')

The triangulated [DiGi\.Geometry\.Spatial\.Classes\.Mesh3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.mesh3d 'DiGi\.Geometry\.Spatial\.Classes\.Mesh3D') geometry adopted by the node\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(bool,string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFPointSet_).color'></a>

`color` [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

The [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color') adopted by the node\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(bool,string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFPointSet_).opacity'></a>

`opacity` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The opacity of the node where 1 is fully opaque and 0 is fully transparent\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(bool,string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFPointSet_).properties'></a>

`properties` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON string with the properties of the source object\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(bool,string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFPointSet_).lineSets'></a>

`lineSets` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The [GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet') list adopted by the node\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(bool,string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFPointSet_).pointSets'></a>

`pointSets` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The [GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet') list adopted by the node\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(DiGi.GLTF.Classes.GLTFNode)'></a>

## GLTFNode\(GLTFNode\) Constructor

Initializes a new instance of the [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') class by copying an existing [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instance\.

```csharp
public GLTFNode(DiGi.GLTF.Classes.GLTFNode? gLTFNode);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(DiGi.GLTF.Classes.GLTFNode).gLTFNode'></a>

`gLTFNode` [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')

The [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instance to copy from\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string)'></a>

## GLTFNode\(string, string, Mesh3D, Color, double, string\) Constructor

Initializes a new instance of the [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') class with surface geometry only\.

Kept next to the overload with line and point sets for compatibility with existing callers; it leaves [LineSets](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode.LineSets 'DiGi\.GLTF\.Classes\.GLTFNode\.LineSets') and [PointSets](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode.PointSets 'DiGi\.GLTF\.Classes\.GLTFNode\.PointSets') null.

```csharp
public GLTFNode(string? name, string? reference, DiGi.Geometry.Spatial.Classes.Mesh3D? mesh3D, DiGi.Core.Classes.Color? color, double opacity, string? properties);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the node\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique reference identifying the source object of the node\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string).mesh3D'></a>

`mesh3D` [DiGi\.Geometry\.Spatial\.Classes\.Mesh3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.mesh3d 'DiGi\.Geometry\.Spatial\.Classes\.Mesh3D')

The triangulated [Mesh3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode.Mesh3D 'DiGi\.GLTF\.Classes\.GLTFNode\.Mesh3D') geometry of the node\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string).color'></a>

`color` [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

The [Color](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode.Color 'DiGi\.GLTF\.Classes\.GLTFNode\.Color') used to render the node\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string).opacity'></a>

`opacity` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The opacity of the node where 1 is fully opaque and 0 is fully transparent\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string).properties'></a>

`properties` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON string with the properties of the source object displayed in the properties panel\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_)'></a>

## GLTFNode\(string, string, Mesh3D, Color, double, string, IEnumerable\<GLTFLineSet\>, IEnumerable\<GLTFPointSet\>\) Constructor

Initializes a new instance of the [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') class with surface geometry, line sets and point sets\.

A node without [mesh3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode.GLTFNode(string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_).mesh3D 'DiGi\.GLTF\.Classes\.GLTFNode\.GLTFNode\(string, string, DiGi\.Geometry\.Spatial\.Classes\.Mesh3D, DiGi\.Core\.Classes\.Color, double, string, System\.Collections\.Generic\.IEnumerable\<DiGi\.GLTF\.Classes\.GLTFLineSet\>, System\.Collections\.Generic\.IEnumerable\<DiGi\.GLTF\.Classes\.GLTFPointSet\>\)\.mesh3D') but with line or point sets is valid.

```csharp
public GLTFNode(string? name, string? reference, DiGi.Geometry.Spatial.Classes.Mesh3D? mesh3D, DiGi.Core.Classes.Color? color, double opacity, string? properties, System.Collections.Generic.IEnumerable<DiGi.GLTF.Classes.GLTFLineSet>? lineSets, System.Collections.Generic.IEnumerable<DiGi.GLTF.Classes.GLTFPointSet>? pointSets);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the node\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique reference identifying the source object of the node\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_).mesh3D'></a>

`mesh3D` [DiGi\.Geometry\.Spatial\.Classes\.Mesh3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.mesh3d 'DiGi\.Geometry\.Spatial\.Classes\.Mesh3D')

The triangulated [Mesh3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode.Mesh3D 'DiGi\.GLTF\.Classes\.GLTFNode\.Mesh3D') surface geometry of the node\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_).color'></a>

`color` [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

The [Color](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode.Color 'DiGi\.GLTF\.Classes\.GLTFNode\.Color') used to render the surface\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_).opacity'></a>

`opacity` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The opacity of the surface where 1 is fully opaque and 0 is fully transparent\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_).properties'></a>

`properties` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON string with the properties of the source object displayed in the properties panel\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_).lineSets'></a>

`lineSets` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet') instances of the node\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(string,string,DiGi.Geometry.Spatial.Classes.Mesh3D,DiGi.Core.Classes.Color,double,string,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLineSet_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFPointSet_).pointSets'></a>

`pointSets` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet') instances of the node\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(System.Text.Json.Nodes.JsonObject)'></a>

## GLTFNode\(JsonObject\) Constructor

Initializes a new instance of the [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') class using the specified [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')\.

```csharp
public GLTFNode(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFNode.GLTFNode(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the data to initialize the node\. This value can be null\.
### Properties

<a name='DiGi.GLTF.Classes.GLTFNode.Color'></a>

## GLTFNode\.Color Property

Gets the [Color](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode.Color 'DiGi\.GLTF\.Classes\.GLTFNode\.Color') used to render the node\.

```csharp
public DiGi.Core.Classes.Color? Color { get; }
```

#### Property Value
[DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

<a name='DiGi.GLTF.Classes.GLTFNode.Color_Direct'></a>

## GLTFNode\.Color\_Direct Property

Gets the [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color') of the node without cloning\.

Performance path for large scene generation: the returned instance must not be mutated.

```csharp
internal DiGi.Core.Classes.Color? Color_Direct { internal get; }
```

#### Property Value
[DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

<a name='DiGi.GLTF.Classes.GLTFNode.LineSets'></a>

## GLTFNode\.LineSets Property

Gets copies of the [GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet') instances of the node\.

```csharp
public System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFLineSet>? LineSets { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GLTF.Classes.GLTFNode.LineSets_Direct'></a>

## GLTFNode\.LineSets\_Direct Property

Gets the [GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet') instances of the node without cloning\.

Performance path for large scene generation: the returned instances must not be mutated.

```csharp
internal System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFLineSet>? LineSets_Direct { internal get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFLineSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLineSet 'DiGi\.GLTF\.Classes\.GLTFLineSet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GLTF.Classes.GLTFNode.Mesh3D'></a>

## GLTFNode\.Mesh3D Property

Gets the triangulated [Mesh3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode.Mesh3D 'DiGi\.GLTF\.Classes\.GLTFNode\.Mesh3D') geometry of the node\.

```csharp
public DiGi.Geometry.Spatial.Classes.Mesh3D? Mesh3D { get; }
```

#### Property Value
[DiGi\.Geometry\.Spatial\.Classes\.Mesh3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.mesh3d 'DiGi\.Geometry\.Spatial\.Classes\.Mesh3D')

<a name='DiGi.GLTF.Classes.GLTFNode.Mesh3D_Direct'></a>

## GLTFNode\.Mesh3D\_Direct Property

Gets the triangulated [DiGi\.Geometry\.Spatial\.Classes\.Mesh3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.mesh3d 'DiGi\.Geometry\.Spatial\.Classes\.Mesh3D') geometry of the node without cloning\.

Performance path for large scene generation: the returned instance must not be mutated.

```csharp
internal DiGi.Geometry.Spatial.Classes.Mesh3D? Mesh3D_Direct { internal get; }
```

#### Property Value
[DiGi\.Geometry\.Spatial\.Classes\.Mesh3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.mesh3d 'DiGi\.Geometry\.Spatial\.Classes\.Mesh3D')

<a name='DiGi.GLTF.Classes.GLTFNode.Name'></a>

## GLTFNode\.Name Property

Gets the display name of the node\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Classes.GLTFNode.Opacity'></a>

## GLTFNode\.Opacity Property

Gets the opacity of the node where 1 is fully opaque and 0 is fully transparent\.

```csharp
public double Opacity { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Classes.GLTFNode.PointSets'></a>

## GLTFNode\.PointSets Property

Gets copies of the [GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet') instances of the node\.

```csharp
public System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFPointSet>? PointSets { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GLTF.Classes.GLTFNode.PointSets_Direct'></a>

## GLTFNode\.PointSets\_Direct Property

Gets the [GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet') instances of the node without cloning\.

Performance path for large scene generation: the returned instances must not be mutated.

```csharp
internal System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFPointSet>? PointSets_Direct { internal get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GLTF.Classes.GLTFNode.Properties'></a>

## GLTFNode\.Properties Property

Gets the JSON string with the properties of the source object displayed in the properties panel\.

```csharp
public string? Properties { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Classes.GLTFNode.Reference'></a>

## GLTFNode\.Reference Property

Gets the unique reference identifying the source object of the node\.

```csharp
public string? Reference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Classes.GLTFNodeConverter_TSerializableObject_'></a>

## GLTFNodeConverter\<TSerializableObject\> Class

Convenience base class for [IGLTFNodeConverter](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFNodeConverter 'DiGi\.GLTF\.Interfaces\.IGLTFNodeConverter') implementations handling a single domain type\.

Derive from this class in the consuming project, implement [Convert\(TSerializableObject, double\)](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNodeConverter_TSerializableObject_.Convert(TSerializableObject,double) 'DiGi\.GLTF\.Classes\.GLTFNodeConverter\<TSerializableObject\>\.Convert\(TSerializableObject, double\)') and register the converter (see [Register\(IGLTFNodeConverter\)](DiGi.GLTF.md#DiGi.GLTF.Modify.Register(DiGi.GLTF.Interfaces.IGLTFNodeConverter) 'DiGi\.GLTF\.Modify\.Register\(DiGi\.GLTF\.Interfaces\.IGLTFNodeConverter\)')).

```csharp
public abstract class GLTFNodeConverter<TSerializableObject> : DiGi.GLTF.Interfaces.IGLTFNodeConverter, DiGi.GLTF.Interfaces.IGLTFObject, DiGi.Core.Interfaces.IObject
    where TSerializableObject : DiGi.Core.Interfaces.ISerializableObject
```
#### Type parameters

<a name='DiGi.GLTF.Classes.GLTFNodeConverter_TSerializableObject_.TSerializableObject'></a>

`TSerializableObject`

The domain type handled by the converter\.

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → GLTFNodeConverter\<TSerializableObject\>

Derived  
↳ [View3DObjectGLTFNodeConverter](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObjectGLTFNodeConverter 'DiGi\.GLTF\.Classes\.View3DObjectGLTFNodeConverter')

Implements [IGLTFNodeConverter](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFNodeConverter 'DiGi\.GLTF\.Interfaces\.IGLTFNodeConverter'), [IGLTFObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFObject 'DiGi\.GLTF\.Interfaces\.IGLTFObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Methods

<a name='DiGi.GLTF.Classes.GLTFNodeConverter_TSerializableObject_.CanConvert(DiGi.Core.Interfaces.ISerializableObject)'></a>

## GLTFNodeConverter\<TSerializableObject\>\.CanConvert\(ISerializableObject\) Method

Determines whether this converter can convert the specified object\.

```csharp
public bool CanConvert(DiGi.Core.Interfaces.ISerializableObject serializableObject);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFNodeConverter_TSerializableObject_.CanConvert(DiGi.Core.Interfaces.ISerializableObject).serializableObject'></a>

`serializableObject` [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')

The domain object to be checked\.

Implements [CanConvert\(ISerializableObject\)](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFNodeConverter.CanConvert(DiGi.Core.Interfaces.ISerializableObject) 'DiGi\.GLTF\.Interfaces\.IGLTFNodeConverter\.CanConvert\(DiGi\.Core\.Interfaces\.ISerializableObject\)')

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True if the object is a [TSerializableObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNodeConverter_TSerializableObject_.TSerializableObject 'DiGi\.GLTF\.Classes\.GLTFNodeConverter\<TSerializableObject\>\.TSerializableObject'); otherwise, false\.

<a name='DiGi.GLTF.Classes.GLTFNodeConverter_TSerializableObject_.Convert(DiGi.Core.Interfaces.ISerializableObject,double)'></a>

## GLTFNodeConverter\<TSerializableObject\>\.Convert\(ISerializableObject, double\) Method

Converts the specified object into [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances holding geometry in world coordinates\.

```csharp
public System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFNode>? Convert(DiGi.Core.Interfaces.ISerializableObject serializableObject, double tolerance);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFNodeConverter_TSerializableObject_.Convert(DiGi.Core.Interfaces.ISerializableObject,double).serializableObject'></a>

`serializableObject` [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')

The domain object to be converted\.

<a name='DiGi.GLTF.Classes.GLTFNodeConverter_TSerializableObject_.Convert(DiGi.Core.Interfaces.ISerializableObject,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during triangulation\.

Implements [Convert\(ISerializableObject, double\)](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFNodeConverter.Convert(DiGi.Core.Interfaces.ISerializableObject,double) 'DiGi\.GLTF\.Interfaces\.IGLTFNodeConverter\.Convert\(DiGi\.Core\.Interfaces\.ISerializableObject, double\)')

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances, or null if the object cannot be converted\.

<a name='DiGi.GLTF.Classes.GLTFNodeConverter_TSerializableObject_.Convert(TSerializableObject,double)'></a>

## GLTFNodeConverter\<TSerializableObject\>\.Convert\(TSerializableObject, double\) Method

Converts the specified [TSerializableObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNodeConverter_TSerializableObject_.TSerializableObject 'DiGi\.GLTF\.Classes\.GLTFNodeConverter\<TSerializableObject\>\.TSerializableObject') into [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances holding geometry in world coordinates\.

```csharp
public abstract System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFNode>? Convert(TSerializableObject serializableObject, double tolerance);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFNodeConverter_TSerializableObject_.Convert(TSerializableObject,double).serializableObject'></a>

`serializableObject` [TSerializableObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNodeConverter_TSerializableObject_.TSerializableObject 'DiGi\.GLTF\.Classes\.GLTFNodeConverter\<TSerializableObject\>\.TSerializableObject')

The domain object to be converted\.

<a name='DiGi.GLTF.Classes.GLTFNodeConverter_TSerializableObject_.Convert(TSerializableObject,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during triangulation\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances, or null if the object cannot be converted\.

<a name='DiGi.GLTF.Classes.GLTFPointSet'></a>

## GLTFPointSet Class

Represents a set of points of a [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') drawn with one colour, opacity and screen\-space size\.

```csharp
public class GLTFPointSet : DiGi.Core.Classes.SerializableObject, DiGi.GLTF.Interfaces.IGLTFSerializableObject, DiGi.GLTF.Interfaces.IGLTFObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → GLTFPointSet

Implements [IGLTFSerializableObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFSerializableObject 'DiGi\.GLTF\.Interfaces\.IGLTFSerializableObject'), [IGLTFObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFObject 'DiGi\.GLTF\.Interfaces\.IGLTFObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GLTF.Classes.GLTFPointSet.GLTFPointSet(bool,System.Collections.Generic.List_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Core.Classes.Color,double,double)'></a>

## GLTFPointSet\(bool, List\<Point3D\>, Color, double, double\) Constructor

Initializes a new instance of the [GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet') class adopting the given instances without cloning\.

Performance path for large scene generation: the caller transfers ownership of [point3Ds](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet.GLTFPointSet(bool,System.Collections.Generic.List_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Core.Classes.Color,double,double).point3Ds 'DiGi\.GLTF\.Classes\.GLTFPointSet\.GLTFPointSet\(bool, System\.Collections\.Generic\.List\<DiGi\.Geometry\.Spatial\.Classes\.Point3D\>, DiGi\.Core\.Classes\.Color, double, double\)\.point3Ds') and [color](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet.GLTFPointSet(bool,System.Collections.Generic.List_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Core.Classes.Color,double,double).color 'DiGi\.GLTF\.Classes\.GLTFPointSet\.GLTFPointSet\(bool, System\.Collections\.Generic\.List\<DiGi\.Geometry\.Spatial\.Classes\.Point3D\>, DiGi\.Core\.Classes\.Color, double, double\)\.color') and must not mutate them afterwards.

```csharp
internal GLTFPointSet(bool adopt, System.Collections.Generic.List<DiGi.Geometry.Spatial.Classes.Point3D>? point3Ds, DiGi.Core.Classes.Color? color, double opacity, double size);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFPointSet.GLTFPointSet(bool,System.Collections.Generic.List_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Core.Classes.Color,double,double).adopt'></a>

`adopt` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Signature discriminator; always pass true\.

<a name='DiGi.GLTF.Classes.GLTFPointSet.GLTFPointSet(bool,System.Collections.Generic.List_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Core.Classes.Color,double,double).point3Ds'></a>

`point3Ds` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') list adopted by the set\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFPointSet.GLTFPointSet(bool,System.Collections.Generic.List_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Core.Classes.Color,double,double).color'></a>

`color` [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

The [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color') adopted by the set\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFPointSet.GLTFPointSet(bool,System.Collections.Generic.List_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Core.Classes.Color,double,double).opacity'></a>

`opacity` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The opacity of the points\.

<a name='DiGi.GLTF.Classes.GLTFPointSet.GLTFPointSet(bool,System.Collections.Generic.List_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Core.Classes.Color,double,double).size'></a>

`size` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The point size in screen pixels\.

<a name='DiGi.GLTF.Classes.GLTFPointSet.GLTFPointSet(DiGi.GLTF.Classes.GLTFPointSet)'></a>

## GLTFPointSet\(GLTFPointSet\) Constructor

Initializes a new instance of the [GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet') class by copying an existing [GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet') instance\.

```csharp
public GLTFPointSet(DiGi.GLTF.Classes.GLTFPointSet? gLTFPointSet);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFPointSet.GLTFPointSet(DiGi.GLTF.Classes.GLTFPointSet).gLTFPointSet'></a>

`gLTFPointSet` [GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet')

The [GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet') instance to copy from\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFPointSet.GLTFPointSet(System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Core.Classes.Color,double,double)'></a>

## GLTFPointSet\(IEnumerable\<Point3D\>, Color, double, double\) Constructor

Initializes a new instance of the [GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet') class\.

```csharp
public GLTFPointSet(System.Collections.Generic.IEnumerable<DiGi.Geometry.Spatial.Classes.Point3D>? point3Ds, DiGi.Core.Classes.Color? color, double opacity, double size);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFPointSet.GLTFPointSet(System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Core.Classes.Color,double,double).point3Ds'></a>

`point3Ds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') instances of the set\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFPointSet.GLTFPointSet(System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Core.Classes.Color,double,double).color'></a>

`color` [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

The [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color') of the points\. If this value is null, the colour of the node is used\.

<a name='DiGi.GLTF.Classes.GLTFPointSet.GLTFPointSet(System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Core.Classes.Color,double,double).opacity'></a>

`opacity` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The opacity of the points where 1 is fully opaque and 0 is fully transparent\.

<a name='DiGi.GLTF.Classes.GLTFPointSet.GLTFPointSet(System.Collections.Generic.IEnumerable_DiGi.Geometry.Spatial.Classes.Point3D_,DiGi.Core.Classes.Color,double,double).size'></a>

`size` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The point size in screen pixels; [System\.Double\.NaN](https://learn.microsoft.com/en-us/dotnet/api/system.double.nan 'System\.Double\.NaN') or a value less than or equal to 0 means the viewer default\.

<a name='DiGi.GLTF.Classes.GLTFPointSet.GLTFPointSet(System.Text.Json.Nodes.JsonObject)'></a>

## GLTFPointSet\(JsonObject\) Constructor

Initializes a new instance of the [GLTFPointSet](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFPointSet 'DiGi\.GLTF\.Classes\.GLTFPointSet') class using the specified [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')\.

```csharp
public GLTFPointSet(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFPointSet.GLTFPointSet(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the data to initialize the set\. This value can be null\.
### Properties

<a name='DiGi.GLTF.Classes.GLTFPointSet.Color'></a>

## GLTFPointSet\.Color Property

Gets the [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color') of the points; null means the colour of the node\.

```csharp
public DiGi.Core.Classes.Color? Color { get; }
```

#### Property Value
[DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

<a name='DiGi.GLTF.Classes.GLTFPointSet.Color_Direct'></a>

## GLTFPointSet\.Color\_Direct Property

Gets the [DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color') of the points without cloning\.

Performance path for large scene generation: the returned instance must not be mutated.

```csharp
internal DiGi.Core.Classes.Color? Color_Direct { internal get; }
```

#### Property Value
[DiGi\.Core\.Classes\.Color](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.color 'DiGi\.Core\.Classes\.Color')

<a name='DiGi.GLTF.Classes.GLTFPointSet.Opacity'></a>

## GLTFPointSet\.Opacity Property

Gets the opacity of the points where 1 is fully opaque and 0 is fully transparent\.

```csharp
public double Opacity { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Classes.GLTFPointSet.Point3Ds'></a>

## GLTFPointSet\.Point3Ds Property

Gets copies of the [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') instances of the set\.

```csharp
public System.Collections.Generic.List<DiGi.Geometry.Spatial.Classes.Point3D>? Point3Ds { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GLTF.Classes.GLTFPointSet.Point3Ds_Direct'></a>

## GLTFPointSet\.Point3Ds\_Direct Property

Gets the [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') instances of the set without cloning\.

Performance path for large scene generation: the returned instances must not be mutated.

```csharp
internal System.Collections.Generic.List<DiGi.Geometry.Spatial.Classes.Point3D>? Point3Ds_Direct { internal get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GLTF.Classes.GLTFPointSet.Size'></a>

## GLTFPointSet\.Size Property

Gets the point size in screen pixels; [System\.Double\.NaN](https://learn.microsoft.com/en-us/dotnet/api/system.double.nan 'System\.Double\.NaN') or a value less than or equal to 0 means the viewer default\.

```csharp
public double Size { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Classes.GLTFScene'></a>

## GLTFScene Class

Represents a renderable scene holding [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') objects, light configuration and camera position\.

All node geometry is expressed in local coordinates around the origin (0, 0, 0). The original world offset removed from the geometry is stored in [ReferencePoint](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene.ReferencePoint 'DiGi\.GLTF\.Classes\.GLTFScene\.ReferencePoint') to avoid floating-point precision issues in WebGL rendering of GIS coordinates.

```csharp
public class GLTFScene : DiGi.Core.Classes.SerializableObject, DiGi.GLTF.Interfaces.IGLTFSerializableObject, DiGi.GLTF.Interfaces.IGLTFObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → GLTFScene

Implements [IGLTFSerializableObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFSerializableObject 'DiGi\.GLTF\.Interfaces\.IGLTFSerializableObject'), [IGLTFObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFObject 'DiGi\.GLTF\.Interfaces\.IGLTFObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GLTF.Classes.GLTFScene.GLTFScene(bool,string,DiGi.Geometry.Spatial.Classes.Point3D,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFNode_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera)'></a>

## GLTFScene\(bool, string, Point3D, List\<GLTFNode\>, List\<GLTFLight\>, GLTFCamera\) Constructor

Initializes a new instance of the [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') class adopting the given instances without cloning\.

Performance path for large scene generation: the caller transfers ownership of all provided instances and must not mutate them afterwards.

```csharp
internal GLTFScene(bool adopt, string? name, DiGi.Geometry.Spatial.Classes.Point3D? referencePoint, System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFNode>? nodes, System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFLight>? lights, DiGi.GLTF.Classes.GLTFCamera? camera);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFScene.GLTFScene(bool,string,DiGi.Geometry.Spatial.Classes.Point3D,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFNode_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera).adopt'></a>

`adopt` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Signature discriminator; always pass true\.

<a name='DiGi.GLTF.Classes.GLTFScene.GLTFScene(bool,string,DiGi.Geometry.Spatial.Classes.Point3D,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFNode_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the scene\.

<a name='DiGi.GLTF.Classes.GLTFScene.GLTFScene(bool,string,DiGi.Geometry.Spatial.Classes.Point3D,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFNode_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera).referencePoint'></a>

`referencePoint` [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')

The [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') world offset adopted by the scene\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFScene.GLTFScene(bool,string,DiGi.Geometry.Spatial.Classes.Point3D,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFNode_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera).nodes'></a>

`nodes` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') list adopted by the scene\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFScene.GLTFScene(bool,string,DiGi.Geometry.Spatial.Classes.Point3D,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFNode_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera).lights'></a>

`lights` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFLight](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight 'DiGi\.GLTF\.Classes\.GLTFLight')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The [GLTFLight](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight 'DiGi\.GLTF\.Classes\.GLTFLight') list adopted by the scene\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFScene.GLTFScene(bool,string,DiGi.Geometry.Spatial.Classes.Point3D,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFNode_,System.Collections.Generic.List_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera).camera'></a>

`camera` [GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera')

The [GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera') adopted by the scene\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFScene.GLTFScene(DiGi.GLTF.Classes.GLTFScene)'></a>

## GLTFScene\(GLTFScene\) Constructor

Initializes a new instance of the [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') class by copying an existing [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') instance\.

```csharp
public GLTFScene(DiGi.GLTF.Classes.GLTFScene? gLTFScene);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFScene.GLTFScene(DiGi.GLTF.Classes.GLTFScene).gLTFScene'></a>

`gLTFScene` [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene')

The [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') instance to copy from\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFScene.GLTFScene(string,DiGi.Geometry.Spatial.Classes.Point3D,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFNode_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera)'></a>

## GLTFScene\(string, Point3D, IEnumerable\<GLTFNode\>, IEnumerable\<GLTFLight\>, GLTFCamera\) Constructor

Initializes a new instance of the [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') class\.

```csharp
public GLTFScene(string? name, DiGi.Geometry.Spatial.Classes.Point3D? referencePoint, System.Collections.Generic.IEnumerable<DiGi.GLTF.Classes.GLTFNode>? nodes, System.Collections.Generic.IEnumerable<DiGi.GLTF.Classes.GLTFLight>? lights, DiGi.GLTF.Classes.GLTFCamera? camera);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFScene.GLTFScene(string,DiGi.Geometry.Spatial.Classes.Point3D,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFNode_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the scene\.

<a name='DiGi.GLTF.Classes.GLTFScene.GLTFScene(string,DiGi.Geometry.Spatial.Classes.Point3D,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFNode_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera).referencePoint'></a>

`referencePoint` [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')

The [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') world offset removed from the node geometry during conversion to local coordinates\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFScene.GLTFScene(string,DiGi.Geometry.Spatial.Classes.Point3D,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFNode_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera).nodes'></a>

`nodes` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') objects to be displayed\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFScene.GLTFScene(string,DiGi.Geometry.Spatial.Classes.Point3D,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFNode_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera).lights'></a>

`lights` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[GLTFLight](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight 'DiGi\.GLTF\.Classes\.GLTFLight')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [GLTFLight](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight 'DiGi\.GLTF\.Classes\.GLTFLight') configuration of the scene\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFScene.GLTFScene(string,DiGi.Geometry.Spatial.Classes.Point3D,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFNode_,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.GLTFLight_,DiGi.GLTF.Classes.GLTFCamera).camera'></a>

`camera` [GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera')

The [GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera') of the scene\. This value can be null\.

<a name='DiGi.GLTF.Classes.GLTFScene.GLTFScene(System.Text.Json.Nodes.JsonObject)'></a>

## GLTFScene\(JsonObject\) Constructor

Initializes a new instance of the [GLTFScene](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFScene 'DiGi\.GLTF\.Classes\.GLTFScene') class using the specified [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')\.

```csharp
public GLTFScene(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GLTF.Classes.GLTFScene.GLTFScene(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the data to initialize the scene\. This value can be null\.
### Properties

<a name='DiGi.GLTF.Classes.GLTFScene.Camera'></a>

## GLTFScene\.Camera Property

Gets the [GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera') of the scene\.

```csharp
public DiGi.GLTF.Classes.GLTFCamera? Camera { get; }
```

#### Property Value
[GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera')

<a name='DiGi.GLTF.Classes.GLTFScene.Lights'></a>

## GLTFScene\.Lights Property

Gets the [GLTFLight](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight 'DiGi\.GLTF\.Classes\.GLTFLight') configuration of the scene\.

```csharp
public System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFLight>? Lights { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFLight](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFLight 'DiGi\.GLTF\.Classes\.GLTFLight')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GLTF.Classes.GLTFScene.Name'></a>

## GLTFScene\.Name Property

Gets the display name of the scene\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Classes.GLTFScene.Nodes'></a>

## GLTFScene\.Nodes Property

Gets the [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') objects to be displayed\.

```csharp
public System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFNode>? Nodes { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GLTF.Classes.GLTFScene.Nodes_Direct'></a>

## GLTFScene\.Nodes\_Direct Property

Gets the [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') list of the scene without cloning\.

Performance path for large scene generation: the returned list and its items must not be mutated.

```csharp
internal System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFNode>? Nodes_Direct { internal get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GLTF.Classes.GLTFScene.ReferencePoint'></a>

## GLTFScene\.ReferencePoint Property

Gets the [DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D') world offset removed from the node geometry during conversion to local coordinates\.

```csharp
public DiGi.Geometry.Spatial.Classes.Point3D? ReferencePoint { get; }
```

#### Property Value
[DiGi\.Geometry\.Spatial\.Classes\.Point3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.point3d 'DiGi\.Geometry\.Spatial\.Classes\.Point3D')

<a name='DiGi.GLTF.Classes.View3D'></a>

## View3D Class

Represents a 3D view document: the camera, lighting and settings of the view, its document coordinate system and work plane, and the [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') instances it holds\.

All coordinates are world DiGi coordinates (Z up). Loading the document restores every setting of the view.

```csharp
public class View3D : DiGi.Core.Classes.SerializableObject, DiGi.GLTF.Interfaces.IGLTFSerializableObject, DiGi.GLTF.Interfaces.IGLTFObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → View3D

Implements [IGLTFSerializableObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFSerializableObject 'DiGi\.GLTF\.Interfaces\.IGLTFSerializableObject'), [IGLTFObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFObject 'DiGi\.GLTF\.Interfaces\.IGLTFObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GLTF.Classes.View3D.View3D(DiGi.GLTF.Classes.View3D)'></a>

## View3D\(View3D\) Constructor

Initializes a new instance of the [View3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3D 'DiGi\.GLTF\.Classes\.View3D') class by copying an existing [View3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3D 'DiGi\.GLTF\.Classes\.View3D') instance\.

```csharp
public View3D(DiGi.GLTF.Classes.View3D? view3D);
```
#### Parameters

<a name='DiGi.GLTF.Classes.View3D.View3D(DiGi.GLTF.Classes.View3D).view3D'></a>

`view3D` [View3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3D 'DiGi\.GLTF\.Classes\.View3D')

The [View3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3D 'DiGi\.GLTF\.Classes\.View3D') instance to copy from\. This value can be null\.

<a name='DiGi.GLTF.Classes.View3D.View3D(string,DiGi.GLTF.Classes.GLTFCamera,DiGi.GLTF.Classes.View3DLighting,DiGi.GLTF.Classes.View3DSettings,DiGi.Geometry.Spatial.Classes.CoordinateSystem3D,DiGi.Geometry.Spatial.Classes.Plane,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_)'></a>

## View3D\(string, GLTFCamera, View3DLighting, View3DSettings, CoordinateSystem3D, Plane, IEnumerable\<View3DObject\>\) Constructor

Initializes a new instance of the [View3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3D 'DiGi\.GLTF\.Classes\.View3D') class\.

```csharp
public View3D(string? name, DiGi.GLTF.Classes.GLTFCamera? camera, DiGi.GLTF.Classes.View3DLighting? lighting, DiGi.GLTF.Classes.View3DSettings? settings, DiGi.Geometry.Spatial.Classes.CoordinateSystem3D? documentCoordinateSystem, DiGi.Geometry.Spatial.Classes.Plane? workPlane, System.Collections.Generic.IEnumerable<DiGi.GLTF.Classes.View3DObject>? objects);
```
#### Parameters

<a name='DiGi.GLTF.Classes.View3D.View3D(string,DiGi.GLTF.Classes.GLTFCamera,DiGi.GLTF.Classes.View3DLighting,DiGi.GLTF.Classes.View3DSettings,DiGi.Geometry.Spatial.Classes.CoordinateSystem3D,DiGi.Geometry.Spatial.Classes.Plane,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the view\. This value can be null\.

<a name='DiGi.GLTF.Classes.View3D.View3D(string,DiGi.GLTF.Classes.GLTFCamera,DiGi.GLTF.Classes.View3DLighting,DiGi.GLTF.Classes.View3DSettings,DiGi.Geometry.Spatial.Classes.CoordinateSystem3D,DiGi.Geometry.Spatial.Classes.Plane,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_).camera'></a>

`camera` [GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera')

The [GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera') of the view; null frames the whole scene on load\.

<a name='DiGi.GLTF.Classes.View3D.View3D(string,DiGi.GLTF.Classes.GLTFCamera,DiGi.GLTF.Classes.View3DLighting,DiGi.GLTF.Classes.View3DSettings,DiGi.Geometry.Spatial.Classes.CoordinateSystem3D,DiGi.Geometry.Spatial.Classes.Plane,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_).lighting'></a>

`lighting` [View3DLighting](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DLighting 'DiGi\.GLTF\.Classes\.View3DLighting')

The [View3DLighting](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DLighting 'DiGi\.GLTF\.Classes\.View3DLighting') of the view; null uses the viewer defaults\.

<a name='DiGi.GLTF.Classes.View3D.View3D(string,DiGi.GLTF.Classes.GLTFCamera,DiGi.GLTF.Classes.View3DLighting,DiGi.GLTF.Classes.View3DSettings,DiGi.Geometry.Spatial.Classes.CoordinateSystem3D,DiGi.Geometry.Spatial.Classes.Plane,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_).settings'></a>

`settings` [View3DSettings](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DSettings 'DiGi\.GLTF\.Classes\.View3DSettings')

The [View3DSettings](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DSettings 'DiGi\.GLTF\.Classes\.View3DSettings') of the view; null uses the viewer defaults\.

<a name='DiGi.GLTF.Classes.View3D.View3D(string,DiGi.GLTF.Classes.GLTFCamera,DiGi.GLTF.Classes.View3DLighting,DiGi.GLTF.Classes.View3DSettings,DiGi.Geometry.Spatial.Classes.CoordinateSystem3D,DiGi.Geometry.Spatial.Classes.Plane,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_).documentCoordinateSystem'></a>

`documentCoordinateSystem` [DiGi\.Geometry\.Spatial\.Classes\.CoordinateSystem3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.coordinatesystem3d 'DiGi\.Geometry\.Spatial\.Classes\.CoordinateSystem3D')

The document [DiGi\.Geometry\.Spatial\.Classes\.CoordinateSystem3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.coordinatesystem3d 'DiGi\.Geometry\.Spatial\.Classes\.CoordinateSystem3D'); null is World XY at the origin\.

<a name='DiGi.GLTF.Classes.View3D.View3D(string,DiGi.GLTF.Classes.GLTFCamera,DiGi.GLTF.Classes.View3DLighting,DiGi.GLTF.Classes.View3DSettings,DiGi.Geometry.Spatial.Classes.CoordinateSystem3D,DiGi.Geometry.Spatial.Classes.Plane,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_).workPlane'></a>

`workPlane` [DiGi\.Geometry\.Spatial\.Classes\.Plane](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.plane 'DiGi\.Geometry\.Spatial\.Classes\.Plane')

The active work [DiGi\.Geometry\.Spatial\.Classes\.Plane](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.plane 'DiGi\.Geometry\.Spatial\.Classes\.Plane'); null is the XY plane of the document coordinate system\.

<a name='DiGi.GLTF.Classes.View3D.View3D(string,DiGi.GLTF.Classes.GLTFCamera,DiGi.GLTF.Classes.View3DLighting,DiGi.GLTF.Classes.View3DSettings,DiGi.Geometry.Spatial.Classes.CoordinateSystem3D,DiGi.Geometry.Spatial.Classes.Plane,System.Collections.Generic.IEnumerable_DiGi.GLTF.Classes.View3DObject_).objects'></a>

`objects` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') instances of the view; null entries are skipped\. This value can be null\.

<a name='DiGi.GLTF.Classes.View3D.View3D(System.Text.Json.Nodes.JsonObject)'></a>

## View3D\(JsonObject\) Constructor

Initializes a new instance of the [View3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3D 'DiGi\.GLTF\.Classes\.View3D') class using the specified [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')\.

```csharp
public View3D(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GLTF.Classes.View3D.View3D(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the data to initialize the view\. This value can be null\.
### Properties

<a name='DiGi.GLTF.Classes.View3D.Camera'></a>

## View3D\.Camera Property

Gets a copy of the [GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera') of the view; null frames the whole scene on load\.

```csharp
public DiGi.GLTF.Classes.GLTFCamera? Camera { get; }
```

#### Property Value
[GLTFCamera](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFCamera 'DiGi\.GLTF\.Classes\.GLTFCamera')

<a name='DiGi.GLTF.Classes.View3D.DocumentCoordinateSystem'></a>

## View3D\.DocumentCoordinateSystem Property

Gets a copy of the document [DiGi\.Geometry\.Spatial\.Classes\.CoordinateSystem3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.coordinatesystem3d 'DiGi\.Geometry\.Spatial\.Classes\.CoordinateSystem3D'); null is World XY at the origin\.

```csharp
public DiGi.Geometry.Spatial.Classes.CoordinateSystem3D? DocumentCoordinateSystem { get; }
```

#### Property Value
[DiGi\.Geometry\.Spatial\.Classes\.CoordinateSystem3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.coordinatesystem3d 'DiGi\.Geometry\.Spatial\.Classes\.CoordinateSystem3D')

<a name='DiGi.GLTF.Classes.View3D.Lighting'></a>

## View3D\.Lighting Property

Gets a copy of the [View3DLighting](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DLighting 'DiGi\.GLTF\.Classes\.View3DLighting') of the view; null uses the viewer defaults\.

```csharp
public DiGi.GLTF.Classes.View3DLighting? Lighting { get; }
```

#### Property Value
[View3DLighting](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DLighting 'DiGi\.GLTF\.Classes\.View3DLighting')

<a name='DiGi.GLTF.Classes.View3D.Name'></a>

## View3D\.Name Property

Gets the display name of the view\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Classes.View3D.Objects'></a>

## View3D\.Objects Property

Gets copies of the [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') instances of the view\.

```csharp
public System.Collections.Generic.List<DiGi.GLTF.Classes.View3DObject>? Objects { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GLTF.Classes.View3D.Settings'></a>

## View3D\.Settings Property

Gets a copy of the [View3DSettings](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DSettings 'DiGi\.GLTF\.Classes\.View3DSettings') of the view; null uses the viewer defaults\.

```csharp
public DiGi.GLTF.Classes.View3DSettings? Settings { get; }
```

#### Property Value
[View3DSettings](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DSettings 'DiGi\.GLTF\.Classes\.View3DSettings')

<a name='DiGi.GLTF.Classes.View3D.WorkPlane'></a>

## View3D\.WorkPlane Property

Gets a copy of the active work [DiGi\.Geometry\.Spatial\.Classes\.Plane](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.plane 'DiGi\.Geometry\.Spatial\.Classes\.Plane'); null is the XY plane of the document coordinate system\.

```csharp
public DiGi.Geometry.Spatial.Classes.Plane? WorkPlane { get; }
```

#### Property Value
[DiGi\.Geometry\.Spatial\.Classes\.Plane](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.plane 'DiGi\.Geometry\.Spatial\.Classes\.Plane')

<a name='DiGi.GLTF.Classes.View3DLighting'></a>

## View3DLighting Class

Represents the lighting of a 3D view, holding the sun and the ambient light and mirroring the web viewer's `sunState`\.

```csharp
public class View3DLighting : DiGi.Core.Classes.SerializableObject, DiGi.GLTF.Interfaces.IGLTFSerializableObject, DiGi.GLTF.Interfaces.IGLTFObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → View3DLighting

Implements [IGLTFSerializableObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFSerializableObject 'DiGi\.GLTF\.Interfaces\.IGLTFSerializableObject'), [IGLTFObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFObject 'DiGi\.GLTF\.Interfaces\.IGLTFObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GLTF.Classes.View3DLighting.View3DLighting(DiGi.GLTF.Classes.View3DLighting)'></a>

## View3DLighting\(View3DLighting\) Constructor

Initializes a new instance of the [View3DLighting](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DLighting 'DiGi\.GLTF\.Classes\.View3DLighting') class by copying an existing [View3DLighting](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DLighting 'DiGi\.GLTF\.Classes\.View3DLighting') instance\.

```csharp
public View3DLighting(DiGi.GLTF.Classes.View3DLighting? view3DLighting);
```
#### Parameters

<a name='DiGi.GLTF.Classes.View3DLighting.View3DLighting(DiGi.GLTF.Classes.View3DLighting).view3DLighting'></a>

`view3DLighting` [View3DLighting](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DLighting 'DiGi\.GLTF\.Classes\.View3DLighting')

The [View3DLighting](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DLighting 'DiGi\.GLTF\.Classes\.View3DLighting') instance to copy from\. This value can be null\.

<a name='DiGi.GLTF.Classes.View3DLighting.View3DLighting(double,double,double,double)'></a>

## View3DLighting\(double, double, double, double\) Constructor

Initializes a new instance of the [View3DLighting](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DLighting 'DiGi\.GLTF\.Classes\.View3DLighting') class\.

```csharp
public View3DLighting(double azimuth, double altitude, double intensity, double ambientIntensity);
```
#### Parameters

<a name='DiGi.GLTF.Classes.View3DLighting.View3DLighting(double,double,double,double).azimuth'></a>

`azimuth` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The sun azimuth in degrees, measured clockwise from north\.

<a name='DiGi.GLTF.Classes.View3DLighting.View3DLighting(double,double,double,double).altitude'></a>

`altitude` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The sun altitude above the horizon in degrees\.

<a name='DiGi.GLTF.Classes.View3DLighting.View3DLighting(double,double,double,double).intensity'></a>

`intensity` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The intensity of the directional sun light\.

<a name='DiGi.GLTF.Classes.View3DLighting.View3DLighting(double,double,double,double).ambientIntensity'></a>

`ambientIntensity` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The intensity of the ambient light\.

<a name='DiGi.GLTF.Classes.View3DLighting.View3DLighting(System.Text.Json.Nodes.JsonObject)'></a>

## View3DLighting\(JsonObject\) Constructor

Initializes a new instance of the [View3DLighting](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DLighting 'DiGi\.GLTF\.Classes\.View3DLighting') class using the specified [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')\.

```csharp
public View3DLighting(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GLTF.Classes.View3DLighting.View3DLighting(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the data to initialize the lighting\. This value can be null\.
### Properties

<a name='DiGi.GLTF.Classes.View3DLighting.Altitude'></a>

## View3DLighting\.Altitude Property

Gets the sun altitude above the horizon in degrees\.

```csharp
public double Altitude { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Classes.View3DLighting.AmbientIntensity'></a>

## View3DLighting\.AmbientIntensity Property

Gets the intensity of the ambient light\.

```csharp
public double AmbientIntensity { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Classes.View3DLighting.Azimuth'></a>

## View3DLighting\.Azimuth Property

Gets the sun azimuth in degrees, measured clockwise from north\.

```csharp
public double Azimuth { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Classes.View3DLighting.Intensity'></a>

## View3DLighting\.Intensity Property

Gets the intensity of the directional sun light\.

```csharp
public double Intensity { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Classes.View3DObject'></a>

## View3DObject Class

Represents one object of a [View3D](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3D 'DiGi\.GLTF\.Classes\.View3D') document: a 3D geometry with its name, layer, appearance and Rhino\-style user text\.

The object is the unit of selection, undo and agent references; its [DiGi\.Core\.Classes\.GuidObject\.Guid](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject.guid 'DiGi\.Core\.Classes\.GuidObject\.Guid') is the reference of the nodes drawn for it.

```csharp
public class View3DObject : DiGi.Core.Classes.GuidObject, DiGi.GLTF.Interfaces.IGLTFSerializableObject, DiGi.GLTF.Interfaces.IGLTFObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.UniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueobject 'DiGi\.Core\.Classes\.UniqueObject') → [DiGi\.Core\.Classes\.GuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject 'DiGi\.Core\.Classes\.GuidObject') → View3DObject

Implements [IGLTFSerializableObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFSerializableObject 'DiGi\.GLTF\.Interfaces\.IGLTFSerializableObject'), [IGLTFObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFObject 'DiGi\.GLTF\.Interfaces\.IGLTFObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GLTF.Classes.View3DObject.View3DObject(DiGi.GLTF.Classes.View3DObject)'></a>

## View3DObject\(View3DObject\) Constructor

Initializes a new instance of the [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') class by copying an existing [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') instance, its [DiGi\.Core\.Classes\.GuidObject\.Guid](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject.guid 'DiGi\.Core\.Classes\.GuidObject\.Guid') included\.

```csharp
public View3DObject(DiGi.GLTF.Classes.View3DObject? view3DObject);
```
#### Parameters

<a name='DiGi.GLTF.Classes.View3DObject.View3DObject(DiGi.GLTF.Classes.View3DObject).view3DObject'></a>

`view3DObject` [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')

The [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') instance to copy from\. This value can be null\.

<a name='DiGi.GLTF.Classes.View3DObject.View3DObject(System.Guid,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,System.Collections.Generic.Dictionary_string,string_)'></a>

## View3DObject\(Guid, IGeometry3D, string, string, IAppearance, Dictionary\<string,string\>\) Constructor

Initializes a new instance of the [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') class\.

```csharp
public View3DObject(System.Guid guid, DiGi.Geometry.Spatial.Interfaces.IGeometry3D? geometry, string? name, string? layer, DiGi.Geometry.Visual.Core.Interfaces.IAppearance? appearance, System.Collections.Generic.Dictionary<string,string>? properties);
```
#### Parameters

<a name='DiGi.GLTF.Classes.View3DObject.View3DObject(System.Guid,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,System.Collections.Generic.Dictionary_string,string_).guid'></a>

`guid` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The unique identifier of the object\.

<a name='DiGi.GLTF.Classes.View3DObject.View3DObject(System.Guid,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,System.Collections.Generic.Dictionary_string,string_).geometry'></a>

`geometry` [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D')

The [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D') of the object in world coordinates\. This value can be null\.

<a name='DiGi.GLTF.Classes.View3DObject.View3DObject(System.Guid,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,System.Collections.Generic.Dictionary_string,string_).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display name of the object\. This value can be null\.

<a name='DiGi.GLTF.Classes.View3DObject.View3DObject(System.Guid,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,System.Collections.Generic.Dictionary_string,string_).layer'></a>

`layer` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the layer the object belongs to\. This value can be null\.

<a name='DiGi.GLTF.Classes.View3DObject.View3DObject(System.Guid,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,System.Collections.Generic.Dictionary_string,string_).appearance'></a>

`appearance` [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.iappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance')

The [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.iappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance') styling the object; null uses the default colours\.

<a name='DiGi.GLTF.Classes.View3DObject.View3DObject(System.Guid,DiGi.Geometry.Spatial.Interfaces.IGeometry3D,string,string,DiGi.Geometry.Visual.Core.Interfaces.IAppearance,System.Collections.Generic.Dictionary_string,string_).properties'></a>

`properties` [System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

The user text of the object as key\-value pairs\. This value can be null\.

<a name='DiGi.GLTF.Classes.View3DObject.View3DObject(System.Text.Json.Nodes.JsonObject)'></a>

## View3DObject\(JsonObject\) Constructor

Initializes a new instance of the [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') class using the specified [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')\.

```csharp
public View3DObject(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GLTF.Classes.View3DObject.View3DObject(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the data to initialize the object\. This value can be null\.
### Properties

<a name='DiGi.GLTF.Classes.View3DObject.Appearance'></a>

## View3DObject\.Appearance Property

Gets a copy of the [DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.iappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance') styling the object; null when the default colours are used\.

```csharp
public DiGi.Geometry.Visual.Core.Interfaces.IAppearance? Appearance { get; }
```

#### Property Value
[DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.visual.core.interfaces.iappearance 'DiGi\.Geometry\.Visual\.Core\.Interfaces\.IAppearance')

<a name='DiGi.GLTF.Classes.View3DObject.Geometry'></a>

## View3DObject\.Geometry Property

Gets a copy of the [DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D') of the object in world coordinates\.

```csharp
public DiGi.Geometry.Spatial.Interfaces.IGeometry3D? Geometry { get; }
```

#### Property Value
[DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.interfaces.igeometry3d 'DiGi\.Geometry\.Spatial\.Interfaces\.IGeometry3D')

<a name='DiGi.GLTF.Classes.View3DObject.Layer'></a>

## View3DObject\.Layer Property

Gets the name of the layer the object belongs to\.

```csharp
public string? Layer { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Classes.View3DObject.Name'></a>

## View3DObject\.Name Property

Gets the display name of the object\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GLTF.Classes.View3DObject.Properties'></a>

## View3DObject\.Properties Property

Gets a copy of the user text of the object as key\-value pairs\.

```csharp
public System.Collections.Generic.Dictionary<string,string>? Properties { get; }
```

#### Property Value
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

<a name='DiGi.GLTF.Classes.View3DObjectGLTFNodeConverter'></a>

## View3DObjectGLTFNodeConverter Class

Converts a [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') into [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances through [GLTFNodes\(this View3DObject, string, string, double\)](DiGi.GLTF.md#DiGi.GLTF.Create.GLTFNodes(thisDiGi.GLTF.Classes.View3DObject,string,string,double) 'DiGi\.GLTF\.Create\.GLTFNodes\(this DiGi\.GLTF\.Classes\.View3DObject, string, string, double\)'): the node reference is the object's [DiGi\.Core\.Classes\.GuidObject\.Guid](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidobject.guid 'DiGi\.Core\.Classes\.GuidObject\.Guid'), its appearance is honoured and a [DiGi\.Geometry\.Spatial\.Classes\.Plane](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.plane 'DiGi\.Geometry\.Spatial\.Classes\.Plane') is drawn as its origin and three axes\.

```csharp
public class View3DObjectGLTFNodeConverter : DiGi.GLTF.Classes.GLTFNodeConverter<DiGi.GLTF.Classes.View3DObject>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.GLTF\.Classes\.GLTFNodeConverter&lt;](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNodeConverter_TSerializableObject_ 'DiGi\.GLTF\.Classes\.GLTFNodeConverter\<TSerializableObject\>')[View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')[&gt;](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNodeConverter_TSerializableObject_ 'DiGi\.GLTF\.Classes\.GLTFNodeConverter\<TSerializableObject\>') → View3DObjectGLTFNodeConverter
### Methods

<a name='DiGi.GLTF.Classes.View3DObjectGLTFNodeConverter.Convert(DiGi.GLTF.Classes.View3DObject,double)'></a>

## View3DObjectGLTFNodeConverter\.Convert\(View3DObject, double\) Method

Converts the specified [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') into [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode') instances holding geometry in world coordinates\.

```csharp
public override System.Collections.Generic.List<DiGi.GLTF.Classes.GLTFNode>? Convert(DiGi.GLTF.Classes.View3DObject serializableObject, double tolerance);
```
#### Parameters

<a name='DiGi.GLTF.Classes.View3DObjectGLTFNodeConverter.Convert(DiGi.GLTF.Classes.View3DObject,double).serializableObject'></a>

`serializableObject` [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject')

The [View3DObject](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DObject 'DiGi\.GLTF\.Classes\.View3DObject') to be converted\.

<a name='DiGi.GLTF.Classes.View3DObjectGLTFNodeConverter.Convert(DiGi.GLTF.Classes.View3DObject,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The distance tolerance used during triangulation\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list with one [GLTFNode](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.GLTFNode 'DiGi\.GLTF\.Classes\.GLTFNode'), or null if the object cannot be drawn\.

<a name='DiGi.GLTF.Classes.View3DSettings'></a>

## View3DSettings Class

Represents the display and edit settings of a 3D view; the first eight members mirror the web viewer's `environmentState` and the last four are edit settings\.

```csharp
public class View3DSettings : DiGi.Core.Classes.SerializableObject, DiGi.GLTF.Interfaces.IGLTFSerializableObject, DiGi.GLTF.Interfaces.IGLTFObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → View3DSettings

Implements [IGLTFSerializableObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFSerializableObject 'DiGi\.GLTF\.Interfaces\.IGLTFSerializableObject'), [IGLTFObject](DiGi.GLTF.Interfaces.md#DiGi.GLTF.Interfaces.IGLTFObject 'DiGi\.GLTF\.Interfaces\.IGLTFObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.GLTF.Classes.View3DSettings.View3DSettings(bool,bool,bool,bool,bool,double,double,bool,bool,double,System.Collections.Generic.List_string_,bool)'></a>

## View3DSettings\(bool, bool, bool, bool, bool, double, double, bool, bool, double, List\<string\>, bool\) Constructor

Initializes a new instance of the [View3DSettings](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DSettings 'DiGi\.GLTF\.Classes\.View3DSettings') class\.

```csharp
public View3DSettings(bool gizmoVisible, bool terrainVisible, bool groundVisible, bool terminalVisible, bool shadowsVisible, double fog, double viewRange, bool unlitColors, bool gridVisible, double gridSpacing, System.Collections.Generic.List<string>? snaps, bool ortho);
```
#### Parameters

<a name='DiGi.GLTF.Classes.View3DSettings.View3DSettings(bool,bool,bool,bool,bool,double,double,bool,bool,double,System.Collections.Generic.List_string_,bool).gizmoVisible'></a>

`gizmoVisible` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether the gizmo is visible\.

<a name='DiGi.GLTF.Classes.View3DSettings.View3DSettings(bool,bool,bool,bool,bool,double,double,bool,bool,double,System.Collections.Generic.List_string_,bool).terrainVisible'></a>

`terrainVisible` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether the terrain is visible\.

<a name='DiGi.GLTF.Classes.View3DSettings.View3DSettings(bool,bool,bool,bool,bool,double,double,bool,bool,double,System.Collections.Generic.List_string_,bool).groundVisible'></a>

`groundVisible` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether the ground is visible\.

<a name='DiGi.GLTF.Classes.View3DSettings.View3DSettings(bool,bool,bool,bool,bool,double,double,bool,bool,double,System.Collections.Generic.List_string_,bool).terminalVisible'></a>

`terminalVisible` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether the status terminal is visible\.

<a name='DiGi.GLTF.Classes.View3DSettings.View3DSettings(bool,bool,bool,bool,bool,double,double,bool,bool,double,System.Collections.Generic.List_string_,bool).shadowsVisible'></a>

`shadowsVisible` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether shadows are visible\.

<a name='DiGi.GLTF.Classes.View3DSettings.View3DSettings(bool,bool,bool,bool,bool,double,double,bool,bool,double,System.Collections.Generic.List_string_,bool).fog'></a>

`fog` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The fog density where 0 is no fog\.

<a name='DiGi.GLTF.Classes.View3DSettings.View3DSettings(bool,bool,bool,bool,bool,double,double,bool,bool,double,System.Collections.Generic.List_string_,bool).viewRange'></a>

`viewRange` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The view range; [System\.Double\.NaN](https://learn.microsoft.com/en-us/dotnet/api/system.double.nan 'System\.Double\.NaN') keeps the range configured by the hosting page\.

<a name='DiGi.GLTF.Classes.View3DSettings.View3DSettings(bool,bool,bool,bool,bool,double,double,bool,bool,double,System.Collections.Generic.List_string_,bool).unlitColors'></a>

`unlitColors` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether flat colours without shading are used\.

<a name='DiGi.GLTF.Classes.View3DSettings.View3DSettings(bool,bool,bool,bool,bool,double,double,bool,bool,double,System.Collections.Generic.List_string_,bool).gridVisible'></a>

`gridVisible` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether the grid on the active work plane is visible\.

<a name='DiGi.GLTF.Classes.View3DSettings.View3DSettings(bool,bool,bool,bool,bool,double,double,bool,bool,double,System.Collections.Generic.List_string_,bool).gridSpacing'></a>

`gridSpacing` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The spacing of the work plane grid in metres\.

<a name='DiGi.GLTF.Classes.View3DSettings.View3DSettings(bool,bool,bool,bool,bool,double,double,bool,bool,double,System.Collections.Generic.List_string_,bool).snaps'></a>

`snaps` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The enabled object snaps such as End, Mid, Vertex and Grid; null enables none\.

<a name='DiGi.GLTF.Classes.View3DSettings.View3DSettings(bool,bool,bool,bool,bool,double,double,bool,bool,double,System.Collections.Generic.List_string_,bool).ortho'></a>

`ortho` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether picked points are constrained to the work plane axes\.

<a name='DiGi.GLTF.Classes.View3DSettings.View3DSettings(DiGi.GLTF.Classes.View3DSettings)'></a>

## View3DSettings\(View3DSettings\) Constructor

Initializes a new instance of the [View3DSettings](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DSettings 'DiGi\.GLTF\.Classes\.View3DSettings') class by copying an existing [View3DSettings](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DSettings 'DiGi\.GLTF\.Classes\.View3DSettings') instance\.

```csharp
public View3DSettings(DiGi.GLTF.Classes.View3DSettings? view3DSettings);
```
#### Parameters

<a name='DiGi.GLTF.Classes.View3DSettings.View3DSettings(DiGi.GLTF.Classes.View3DSettings).view3DSettings'></a>

`view3DSettings` [View3DSettings](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DSettings 'DiGi\.GLTF\.Classes\.View3DSettings')

The [View3DSettings](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DSettings 'DiGi\.GLTF\.Classes\.View3DSettings') instance to copy from\. This value can be null\.

<a name='DiGi.GLTF.Classes.View3DSettings.View3DSettings(System.Text.Json.Nodes.JsonObject)'></a>

## View3DSettings\(JsonObject\) Constructor

Initializes a new instance of the [View3DSettings](DiGi.GLTF.Classes.md#DiGi.GLTF.Classes.View3DSettings 'DiGi\.GLTF\.Classes\.View3DSettings') class using the specified [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')\.

```csharp
public View3DSettings(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.GLTF.Classes.View3DSettings.View3DSettings(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject') containing the data to initialize the settings\. This value can be null\.
### Properties

<a name='DiGi.GLTF.Classes.View3DSettings.Fog'></a>

## View3DSettings\.Fog Property

Gets the fog density where 0 is no fog\.

```csharp
public double Fog { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Classes.View3DSettings.GizmoVisible'></a>

## View3DSettings\.GizmoVisible Property

Gets a value indicating whether the gizmo is visible\.

```csharp
public bool GizmoVisible { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GLTF.Classes.View3DSettings.GridSpacing'></a>

## View3DSettings\.GridSpacing Property

Gets the spacing of the work plane grid in metres\.

```csharp
public double GridSpacing { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GLTF.Classes.View3DSettings.GridVisible'></a>

## View3DSettings\.GridVisible Property

Gets a value indicating whether the grid on the active work plane is visible\.

```csharp
public bool GridVisible { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GLTF.Classes.View3DSettings.GroundVisible'></a>

## View3DSettings\.GroundVisible Property

Gets a value indicating whether the ground is visible\.

```csharp
public bool GroundVisible { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GLTF.Classes.View3DSettings.Ortho'></a>

## View3DSettings\.Ortho Property

Gets a value indicating whether picked points are constrained to the work plane axes\.

```csharp
public bool Ortho { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GLTF.Classes.View3DSettings.ShadowsVisible'></a>

## View3DSettings\.ShadowsVisible Property

Gets a value indicating whether shadows are visible\.

```csharp
public bool ShadowsVisible { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GLTF.Classes.View3DSettings.Snaps'></a>

## View3DSettings\.Snaps Property

Gets the enabled object snaps such as End, Mid, Vertex and Grid, or null if none are enabled\.

```csharp
public System.Collections.Generic.List<string>? Snaps { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GLTF.Classes.View3DSettings.TerminalVisible'></a>

## View3DSettings\.TerminalVisible Property

Gets a value indicating whether the status terminal is visible\.

```csharp
public bool TerminalVisible { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GLTF.Classes.View3DSettings.TerrainVisible'></a>

## View3DSettings\.TerrainVisible Property

Gets a value indicating whether the terrain is visible\.

```csharp
public bool TerrainVisible { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GLTF.Classes.View3DSettings.UnlitColors'></a>

## View3DSettings\.UnlitColors Property

Gets a value indicating whether flat colours without shading are used\.

```csharp
public bool UnlitColors { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GLTF.Classes.View3DSettings.ViewRange'></a>

## View3DSettings\.ViewRange Property

Gets the view range; [System\.Double\.NaN](https://learn.microsoft.com/en-us/dotnet/api/system.double.nan 'System\.Double\.NaN') keeps the range configured by the hosting page\.

```csharp
public double ViewRange { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')