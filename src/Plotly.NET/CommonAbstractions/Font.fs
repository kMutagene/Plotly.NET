namespace Plotly.NET

open System.Runtime.InteropServices

open DynamicObj

/// Font type inherits from dynamic object
type Font() =
    inherit DynamicObj()

    let validateNumericWeight parameterName weight =
        if weight < 1 || weight > 1000 then
            invalidArg parameterName "Numeric font weights must be between 1 and 1000, inclusive."

        weight

    /// Sets a single font weight, replacing any per-point weights, and returns this font.
    member this.WithWeight(weight: StyleParam.FontWeight) =
        this |> DynObj.withProperty "weight" (StyleParam.FontWeight.toString weight)

    /// Sets ordered weights in a font context that supports per-point values, and returns this font.
    member this.WithWeights(weights: seq<StyleParam.FontWeight>) =
        this |> DynObj.withProperty "weight" (weights |> Seq.map StyleParam.FontWeight.toString |> Seq.toArray)

    /// Sets an explicit Chart Studio weightsrc reference where supported. Does not fetch data.
    member this.WithWeightSource(source: string) =
        this |> DynObj.withProperty "weightsrc" source

    /// Sets an integer font weight from 1 to 1000 where numeric weights are supported, and returns this font.
    member this.WithNumericWeight(weight: int) =
        let value = validateNumericWeight (nameof weight) weight
        this |> DynObj.withProperty "weight" value

    /// Sets ordered integer weights where both numeric and per-point weights are supported.
    /// Every weight is validated before replacing the previous weight.
    member this.WithNumericWeights(weights: seq<int>) =
        let values = weights |> Seq.map (validateNumericWeight (nameof weights)) |> Seq.toArray
        this |> DynObj.withProperty "weight" values

    /// Sets ordered mixed named and integer weights where both numeric and per-point weights are supported.
    /// Every numeric weight is validated before replacing the previous weight.
    member this.WithWeightValues(weights: seq<StyleParam.FontWeightValue>) =
        let values =
            weights
            |> Seq.map (function
                | StyleParam.FontWeightValue.Named value -> box (StyleParam.FontWeight.toString value)
                | StyleParam.FontWeightValue.Numeric weight -> box (validateNumericWeight (nameof weights) weight))
            |> Seq.toArray

        this |> DynObj.withProperty "weight" values

    /// Sets a single font style, replacing any per-point values, and returns this font.
    member this.WithStyle(style: StyleParam.FontStyle) =
        this |> DynObj.withProperty "style" (StyleParam.FontStyle.toString style)

    /// Sets ordered styles in a font context that supports per-point values, and returns this font.
    member this.WithStyles(values: seq<StyleParam.FontStyle>) =
        this |> DynObj.withProperty "style" (values |> Seq.map StyleParam.FontStyle.toString |> Seq.toArray)

    /// Sets an explicit Chart Studio stylesrc reference where supported. Does not fetch data.
    member this.WithStyleSource(source: string) =
        this |> DynObj.withProperty "stylesrc" source

    /// Sets a single font variant, replacing any per-point values, and returns this font.
    /// Use only Normal or SmallCaps in scatter3d, scattergl and scatterpolargl text fonts; not supported in Mapbox text fonts.
    member this.WithVariant(variant: StyleParam.FontVariant) =
        this |> DynObj.withProperty "variant" (StyleParam.FontVariant.toString variant)

    /// Sets ordered variants in a font context that supports per-point values, and returns this font.
    /// The same trace-specific restrictions as WithVariant apply.
    member this.WithVariants(values: seq<StyleParam.FontVariant>) =
        this |> DynObj.withProperty "variant" (values |> Seq.map StyleParam.FontVariant.toString |> Seq.toArray)

    /// Sets an explicit Chart Studio variantsrc reference where supported. Does not fetch data.
    member this.WithVariantSource(source: string) =
        this |> DynObj.withProperty "variantsrc" source

    /// Sets one family per point where supported (for example, scatter3d text), replacing the scalar family.
    member this.WithFamilies(families: seq<StyleParam.FontFamily>) =
        this |> DynObj.withProperty "family" (families |> Seq.map StyleParam.FontFamily.toString |> Seq.toArray)

    /// Sets an explicit Chart Studio familysrc reference where supported. Does not fetch data.
    member this.WithFamilySource(source: string) =
        this |> DynObj.withProperty "familysrc" source

    /// Set custom CSS or contrasting automatic text shadows on supported SVG fonts. Returns this font.
    member this.WithShadow(value: string) =
        this |> DynObj.withProperty "shadow" (value)

    /// Sets one value per point where supported, replacing any scalar value.
    member this.WithShadows(values: seq<string>) =
        this |> DynObj.withProperty "shadow" (Seq.toArray values)

    /// Sets an explicit Chart Studio shadowsrc reference where supported. Does not fetch data.
    member this.WithShadowSource(source: string) =
        this |> DynObj.withProperty "shadowsrc" source

    /// Underline, overline or strike through supported SVG text, individually or together. Returns this font.
    member this.WithLinePosition(value: StyleParam.FontLinePosition) =
        this |> DynObj.withProperty "lineposition" (StyleParam.FontLinePosition.toWireString value)

    /// Sets one value per point where supported, replacing any scalar value.
    member this.WithLinePositions(values: seq<StyleParam.FontLinePosition>) =
        this |> DynObj.withProperty "lineposition" (values |> Seq.map StyleParam.FontLinePosition.toWireString |> Seq.toArray)

    /// Sets an explicit Chart Studio linepositionsrc reference where supported. Does not fetch data.
    member this.WithLinePositionSource(source: string) =
        this |> DynObj.withProperty "linepositionsrc" source

    /// Set CSS text case without changing the original SVG label strings. Returns this font.
    member this.WithTextCase(value: StyleParam.FontTextCase) =
        this |> DynObj.withProperty "textcase" (StyleParam.FontTextCase.toWireString value)

    /// Sets one value per point where supported, replacing any scalar value.
    member this.WithTextCases(values: seq<StyleParam.FontTextCase>) =
        this |> DynObj.withProperty "textcase" (values |> Seq.map StyleParam.FontTextCase.toWireString |> Seq.toArray)

    /// Sets an explicit Chart Studio textcasesrc reference where supported. Does not fetch data.
    member this.WithTextCaseSource(source: string) =
        this |> DynObj.withProperty "textcasesrc" source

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
