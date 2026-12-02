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
