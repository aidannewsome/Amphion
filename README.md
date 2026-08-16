# Amphion

My personal tools for Rhino, published on the [package manager](https://www.rhino3d.com/features/package-manager/) as `Amphion`.

## Tools

- `GeoRef` georeferences a picture: select a picture that has a world file (`.tfw`) beside it, and it moves and scales to its true coordinates.

## Develop

Rhino 8, cross-platform (.NET 7). Building also produces the Yak package:

```sh
dotnet build -c Release
```

Debugging: open the folder in VS Code and press F5. It builds, launches Rhino 8, and attaches the debugger. The first time, drag the built `.rhp` from `bin/Debug/net7.0/` into Rhino to install it; after that it loads on every start.

## Try it

`examples/zurich.jpg` + `zurich.tfw` are a sample aerial in Swiss LV95 coordinates. In Rhino: `_Picture`, place `zurich.jpg` anywhere at any size, run `GeoRef`, and it lands at its real coordinates (around 2 683 400, 1 247 000).

## Release

Bump `<Version>` in `Amphion.csproj`, then:

```sh
dotnet build -c Release
"/Applications/Rhino 8.app/Contents/Resources/bin/yak" push bin/Release/net7.0/Amphion-*.yak
```
