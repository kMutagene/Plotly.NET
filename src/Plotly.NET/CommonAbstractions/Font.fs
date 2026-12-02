namespace Plotly.NET

open System.Runtime.InteropServices

open DynamicObj

/// Font type inherits from dynamic object
type Font() =
    inherit DynamicObj()

    /// Sets a single font weight, replacing any per-point weights, and returns this font.
    member this.WithWeight(weight: StyleParam.FontWeight) =
        this |> DynObj.withProperty "weight" (StyleParam.FontWeight.toString weight)

    /// Sets ordered weights in a font context that supports per-point values, and returns this font.
    member this.WithWeights(weights: seq<StyleParam.FontWeight>) =
        this |> DynObj.withProperty "weight" (weights |> Seq.map StyleParam.FontWeight.toString |> Seq.toArray)

    /// Sets an explicit Chart Studio weightsrc reference where supported. Does not fetch data.
    member this.WithWeightSource(source: string) =
        this |> DynObj.withProperty "weightsrc" source

    /// Sets a single font style, replacing any per-point values, and returns this font.
    member this.WithStyle(style: StyleParam.FontStyle) =
        this |> DynObj.withProperty "style" (StyleParam.FontStyle.toString style)

    /// Sets ordered styles in a font context that supports per-point values, and returns this font.
    member this.WithStyles(values: seq<StyleParam.FontStyle>) =
        this |> DynObj.withProperty "style" (values |> Seq.map StyleParam.FontStyle.toString |> Seq.toArray)

    /// Sets an explicit Chart Studio stylesrc reference where supported. Does not fetch data.
    member this.WithStyleSource(source: string) =
        this |> DynObj.withProperty "stylesrc" source

    /// Init Font()
    static member init
        (
            ?Family: StyleParam.FontFamily,
            ?Size: float,
            ?Color: Color
        ) =
        Font() |> Font.style (?Family = Family, ?Size = Size, ?Color = Color)


    // Applies the styles to Font()
    static member style
        (
            ?Family: StyleParam.FontFamily,
            ?Size: float,
            ?Color: Color
        ) =
        (fun (font: Font) ->
            font
            |> DynObj.withOptionalPropertyBy "family" Family StyleParam.FontFamily.toString
            |> DynObj.withOptionalProperty "size" Size
            |> DynObj.withOptionalProperty "color" Color
        )
