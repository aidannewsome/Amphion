# Amphion

My personal tools for Rhino, published on the [package manager](https://www.rhino3d.com/features/package-manager/) as `Amphion`.

## Tools

- `GeoRef` georeferences a picture: select a picture that has a world file (`.tfw`) beside it, and it moves and scales to its true coordinates.

## Try it

`examples/` holds a sample aerial of Zürich with its world file, the pair `GeoRef` works on:

```
examples/
  zurich.jpg    the picture
  zurich.tfw    six numbers describing where its pixels live in the world:

  1.0           one pixel is 1 metre wide
  0.0           no rotation
  0.0           no rotation
  -1.0          one pixel is 1 metre tall; negative because rows run south
  2683400.5     world X of the top-left pixel centre (Swiss LV95)
  1247511.5     world Y of the top-left pixel centre
```

A picture in Rhino stays linked to its image file on disk. `GeoRef` follows that link and reads the world file sitting next to it, so the pair just has to live in the same folder:

```
_Picture             place examples/zurich.jpg anywhere, at any size
GeoRef               select the picture first or after typing it, either works
```

The picture moves and scales to its true place: bottom-left corner at (2 683 400, 1 247 000), exactly 512 m x 512 m, one metre per pixel. Any linked picture with a `.tfw` beside its file works the same way; GIS software writes these world files when exporting imagery.
