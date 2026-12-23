# NativeAOT: `string !=` in an expression tree silently compares references

`c => c.Name != "ada"` as an `Expression<Func<...>>` returns `True` for a `Name` of `"ada"` built at run time, when the app is published with NativeAOT. Nothing throws, and no warning points at the lambda.

Same cause as [dotnet/runtime#69745](https://github.com/dotnet/runtime/issues/69745). Needs .NET SDK 11.0.100 ([global.json](global.json)). All code is in [Program.cs](Program.cs).

## Bug: NativeAOT

```sh
dotnet publish -p:PublishAot=true -o out/bug && ./out/bug/repro
```

```text
.NET 11.0.0
expression: Method = null, result = True
queryable:  ada,bob
```

The publish warnings (IL2026, IL3050) are for `AsQueryable`, used by the `queryable` line only.

## Control: CoreCLR

```sh
dotnet run -c Release
```

```text
.NET 11.0.0
expression: Method = Boolean op_Inequality(System.String, System.String), result = False
queryable:  bob
```

## Workaround: NativeAOT with `DynamicDependency`

```sh
dotnet publish -p:PublishAot=true -p:Workaround=true -o out/workaround && ./out/workaround/repro
```

It adds `[DynamicDependency("op_Inequality", typeof(string))]`, and the output matches the control.

The [workflow](.github/workflows/repro.yml) runs all three on Linux and Windows. It is green only when the bug shows the wrong result and the other two are right.
