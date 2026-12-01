namespace Plotly.NET.TraceObjects

open Plotly.NET
open DynamicObj
open System.Runtime.InteropServices

/// A gradient for the filled area of a Cartesian SVG scatter trace.
type FillGradient() =
    inherit DynamicObj()

    /// <summary>Creates a scatter fill gradient with the supplied settings.</summary>
    /// <param name="Type">Direction of the gradient. Plotly.js defaults to <c>none</c>.</param>
    /// <param name="ColorScale">Named scale or normalized stops defining the gradient colors.</param>
    /// <param name="Start">Start in axis units. Defaults to the trace minimum; ignored for radial gradients.</param>
    /// <param name="Stop">End in axis units. Defaults to the trace maximum; ignored for radial gradients.</param>
    static member init
        (
            [<Optional; DefaultParameterValue(null)>] ?Type: StyleParam.GradientType,
            [<Optional; DefaultParameterValue(null)>] ?ColorScale: StyleParam.Colorscale,
            [<Optional; DefaultParameterValue(null)>] ?Start: float,
            [<Optional; DefaultParameterValue(null)>] ?Stop: float
        ) =
        FillGradient() |> FillGradient.style(?Type = Type, ?ColorScale = ColorScale, ?Start = Start, ?Stop = Stop)

    /// <summary>Applies only the supplied settings to an existing scatter fill gradient.</summary>
    /// <param name="Type">Direction of the gradient.</param>
    /// <param name="ColorScale">Named scale or normalized stops defining the gradient colors.</param>
    /// <param name="Start">Start in axis units, ignored for radial gradients.</param>
    /// <param name="Stop">End in axis units, ignored for radial gradients.</param>
    static member style
        (
            [<Optional; DefaultParameterValue(null)>] ?Type: StyleParam.GradientType,
            [<Optional; DefaultParameterValue(null)>] ?ColorScale: StyleParam.Colorscale,
            [<Optional; DefaultParameterValue(null)>] ?Start: float,
            [<Optional; DefaultParameterValue(null)>] ?Stop: float
        ) =
        fun (gradient: FillGradient) ->
            gradient
            |> DynObj.withOptionalPropertyBy "type" Type StyleParam.GradientType.convert
            |> DynObj.withOptionalPropertyBy "colorscale" ColorScale StyleParam.Colorscale.convert
            |> DynObj.withOptionalProperty "start" Start
            |> DynObj.withOptionalProperty "stop" Stop
