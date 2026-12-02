module PlotlyJS_2_34_ShapeShift_TestCharts

open Plotly.NET
open Plotly.NET.LayoutObjects
open Plotly.NET.TraceObjects

let reversed shifted =
    let diagonal = Shape.init(ShapeType = StyleParam.ShapeType.Line, X0 = "A", X1 = "C", Y0 = 4.5, Y1 = 3.,
                              Label = ShapeLabel.init(TextTemplate = "slope: %{slope:.1f}"))
    let control = Shape.init(ShapeType = StyleParam.ShapeType.Line, X0 = 0.05, X1 = 0.25, Y0 = 1., Y1 = 2., Xref = "paper",
                             Label = ShapeLabel.init(Text = "paper and linear"))
    if shifted then
        diagonal.WithX0Shift(0.5).WithX1Shift(-0.5) |> ignore
        control.WithX0Shift(0.5).WithX1Shift(-0.5).WithY0Shift(-0.5).WithY1Shift(0.5) |> ignore
    let x = [ "A"; "B"; "C"; "D" ]
    Chart.combine [Chart.Column([1.;2.;2.5;4.], x, UseDefaults = false); Chart.Line(x,[3.;2.;1.5;1.],UseDefaults = false)]
    |> Chart.withXAxis (LinearAxis.init(AxisType = StyleParam.AxisType.Category, AutoRange = StyleParam.AutoRange.Reversed))
    |> Chart.withYAxis (LinearAxis.init(Range = StyleParam.Range.MinMax(0,5)))
    |> Chart.withShapes [diagonal;control]
    |> Chart.withSize(600.,470.)

let nested shifted =
    let keys = [ [ "A"; "A"; "B"; "B" ]; [ "C"; "D"; "C"; "D" ] ] |> Seq.map Seq.ofList
    let box =
        Shape.init(ShapeType = StyleParam.ShapeType.Rectangle, Xref = "paper", X0 = 0.05, X1 = 0.25,
                   Label = ShapeLabel.init(Text = "around A,D"))
            .WithYMultiCategoryBounds(["A";"D"], ["A";"D"])
    let line =
        Shape.init(ShapeType = StyleParam.ShapeType.Line, Xref = "paper", X0 = 0.3, X1 = 0.8,
                   Label = ShapeLabel.init(Text = "A,D to B,D"))
            .WithYMultiCategoryBounds(["A";"D"], ["B";"D"])
    if shifted then
        box.WithY0Shift(-0.5).WithY1Shift(0.5) |> ignore
        line.WithY0Shift(-0.5).WithY1Shift(0.25) |> ignore
    Chart.combine [Chart.Bar([1;2;3;4],MultiKeys=keys,UseDefaults=false);Chart.Bar([4;3;2;1],MultiKeys=keys,UseDefaults=false)]
    |> Chart.withShapes [box;line]
    |> Chart.withSize(600.,430.)
