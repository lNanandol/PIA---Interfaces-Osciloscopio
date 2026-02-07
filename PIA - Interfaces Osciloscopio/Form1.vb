Imports System.Threading
Imports System.Windows.Forms.DataVisualization.Charting

Public Class Form1
    Dim rt As Double
    Dim valor
    Dim i = False
    Dim canal As String = ""
    Dim tipografica As String = "seno"
    Dim run As Boolean = True

    Private Sub COMToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles COMToolStripMenuItem.Click
        Dim puerto As String
        Dim baudrate As String
        Try
            If SerialPort1.IsOpen = True Then
                SerialPort1.Close()
            End If
            Dim listaPuertos = New List(Of String)
            If My.Computer.Ports.SerialPortNames.Count > 0 Then
                For Each sp As String In My.Computer.Ports.SerialPortNames
                    listaPuertos.Add(sp)
                Next
            Else
                mensajeError("No hay puertos disponibles")
                Return
            End If
            If listaPuertos.Count > 0 Then
                puerto = InputBox("Número del puerto serial", "Serial", listaPuertos.ElementAt(0))
                baudrate = Val(InputBox("Número de BaudRate", "BaudRate", "9600"))
                If puerto IsNot "" Then
                    SerialPort1.PortName = puerto
                    SerialPort1.BaudRate = Val(baudrate)
                    If SerialPort1.IsOpen Then
                        SerialPort1.Close()
                    End If
                    SerialPort1.Open()
                End If
            Else
            End If
        Catch ex As Exception
            Console.Write(ex.ToString)
        End Try
    End Sub

    Private Sub SalirToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalirToolStripMenuItem.Click
        End
    End Sub

    Private Function mensajeError(mensaje As String)
        MessageBox.Show(mensaje)
    End Function

#Region "Codigo del Timer"
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Stop()
        rt = rt + 1
        If SerialPort1.IsOpen Then
            If canal IsNot "" Then
                Select Case canal
                    Case "canal1"
                        SerialPort1.Write(canal)
                    Case "canal2"
                        SerialPort1.Write(canal)
                    Case "canal3"
                        SerialPort1.Write(canal)
                    Case "canal4"
                        SerialPort1.Write(canal)
                End Select
            End If
            Dim i = SerialPort1.ReadLine
            If i IsNot "" Then
                Chart1.Series(0).Points.AddXY(rt, i)
                If Chart1.Series(0).Points.Count = 20 Then
                    Chart1.Series(0).Points.Clear()
                End If
                Select Case canal
                    Case "canal1"
                        For Each Point As DataPoint In
Chart1.Series("Potenciometro").Points
                            Point.Color = Color.Red
                        Next
                    Case "canal2"
                        For Each Point As DataPoint In
Chart1.Series("Potenciometro").Points
                            Point.Color = Color.Blue
                        Next
                    Case "canal3"
                        For Each Point As DataPoint In
Chart1.Series("Potenciometro").Points
                            Point.Color = Color.Orange
                        Next
                    Case "canal4"
                        For Each Point As DataPoint In
Chart1.Series("Potenciometro").Points
                            Point.Color = Color.Green
                        Next
                End Select
            End If
        End If
        Timer1.Start()
    End Sub
#End Region

#Region "Tipo de Señales"
    Private Sub RadioButton5_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton5.CheckedChanged
        If RadioButton5.Checked Then
            tipografica = "seno"
            If RadioButton1.Checked Then
                RadioButton1_CheckedChanged(sender, e)
            ElseIf RadioButton2.Checked Then
                RadioButton2_CheckedChanged(sender, e)
            ElseIf RadioButton3.Checked Then
                RadioButton3_CheckedChanged(sender, e)
            ElseIf RadioButton4.Checked Then
                RadioButton4_CheckedChanged(sender, e)
            End If
        End If
    End Sub

    Private Sub RadioButton6_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton6.CheckedChanged
        If RadioButton6.Checked Then
            tipografica = "triangular"
            If RadioButton1.Checked Then
                RadioButton1_CheckedChanged(sender, e)
            ElseIf RadioButton2.Checked Then
                RadioButton2_CheckedChanged(sender, e)
            ElseIf RadioButton3.Checked Then
                RadioButton3_CheckedChanged(sender, e)
            ElseIf RadioButton4.Checked Then
                RadioButton4_CheckedChanged(sender, e)
            End If
        End If
    End Sub

    Private Sub RadioButton7_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton7.CheckedChanged
        If RadioButton7.Checked Then
            tipografica = "cuadrada"
            If RadioButton1.Checked Then
                RadioButton1_CheckedChanged(sender, e)
            ElseIf RadioButton2.Checked Then
                RadioButton2_CheckedChanged(sender, e)
            ElseIf RadioButton3.Checked Then
                RadioButton3_CheckedChanged(sender, e)
            ElseIf RadioButton4.Checked Then
                RadioButton4_CheckedChanged(sender, e)
            End If
        End If
    End Sub
#End Region

#Region "Botones de control"
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        If run Then
            Timer1.Stop()
            run = False
        Else
            Timer1.Start()
            run = True
        End If
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If RadioButton1.Checked Then
            RadioButton1_CheckedChanged(sender, e)
        ElseIf RadioButton2.Checked Then
            RadioButton2_CheckedChanged(sender, e)
        ElseIf RadioButton3.Checked Then
            RadioButton3_CheckedChanged(sender, e)
        ElseIf RadioButton4.Checked Then
            RadioButton4_CheckedChanged(sender, e)
        End If
        rt = 0
    End Sub
#End Region

#Region "Cambio de canales"
    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If SerialPort1.IsOpen Then
            Timer1.Start()
            Timer1.Enabled = True
            Chart1.Series(0).Points.AddXY(0, 0)
            Chart1.Series(0).Points(i).Color = Color.Blue
            Select Case tipografica
                Case "seno"
                    Chart1.Series(0).ChartType = SeriesChartType.Line.Spline
                Case "triangular"
                    Chart1.Series(0).ChartType = SeriesChartType.Line.Line
                Case "cuadrada"
                    Chart1.Series(0).ChartType = SeriesChartType.Line.StepLine
            End Select
            Chart1.Series(0).Points.Clear()
            canal = "canal1"
        Else
            Timer1.Stop()
        End If
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        If SerialPort1.IsOpen Then
            Timer1.Start()
            Timer1.Enabled = True
            Chart1.Series(0).Points.AddXY(0, 0)
            Chart1.Series(0).Points(i).Color = Color.Red
            Select Case tipografica
                Case "seno"
                    Chart1.Series(0).ChartType = SeriesChartType.Line.Spline
                Case "triangular"
                    Chart1.Series(0).ChartType = SeriesChartType.Line.Line
                Case "cuadrada"
                    Chart1.Series(0).ChartType = SeriesChartType.Line.StepLine
            End Select
            Chart1.Series(0).Points.Clear()
            canal = "canal2"
        Else
            Timer1.Stop()
        End If
    End Sub

    Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton3.CheckedChanged
        If SerialPort1.IsOpen Then
            Timer1.Start()
            Timer1.Enabled = True
            Chart1.Series(0).Points.AddXY(0, 0)
            Chart1.Series(0).Points(i).Color = Color.Green
            Select Case tipografica
                Case "seno"
                    Chart1.Series(0).ChartType = SeriesChartType.Line.Spline
                Case "triangular"
                    Chart1.Series(0).ChartType = SeriesChartType.Line.Line
                Case "cuadrada"
                    Chart1.Series(0).ChartType = SeriesChartType.Line.StepLine
            End Select
            Chart1.Series(0).Points.Clear()
            canal = "canal3"
        Else
            Timer1.Stop()
        End If
    End Sub

    Private Sub RadioButton4_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton4.CheckedChanged
        If SerialPort1.IsOpen Then
            Timer1.Start()
            Timer1.Enabled = True
            Chart1.Series(0).Points.AddXY(0, 0)
            Chart1.Series(0).Points(i).Color = Color.Green
            Select Case tipografica
                Case "seno"
                    Chart1.Series(0).ChartType = SeriesChartType.Line.Spline
                Case "triangular"
                    Chart1.Series(0).ChartType = SeriesChartType.Line.Line
                Case "cuadrada"
                    Chart1.Series(0).ChartType = SeriesChartType.Line.StepLine
            End Select
            Chart1.Series(0).Points.Clear()
            canal = "canal4"
        Else
            Timer1.Stop()
        End If
    End Sub
#End Region
End Class