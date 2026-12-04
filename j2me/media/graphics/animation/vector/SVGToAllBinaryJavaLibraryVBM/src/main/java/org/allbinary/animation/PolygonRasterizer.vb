' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class PolygonRasterizer
        Public Shared f_instance As PolygonRasterizer

        Shared Sub New()
            PolygonRasterizer.f_instance = New PolygonRasterizer()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As PolygonRasterizer
        Return PolygonRasterizer.f_instance
        End Function
    

        Public Overridable Overloads Function getPixelBuffer(ByVal svgPath As String, ByVal pathX As Integer(), ByVal pathY As Integer(), ByVal pixelBuffer As Integer(), ByVal width As Integer, ByVal height As Integer) As Integer()
        Dim pointCount As Integer = PathParser.parsePath(svgPath, pathX, pathY, pathX.Length)
        If True Then
        Dim i As Integer = 0
        Do While i < pixelBuffer.Length
            pixelBuffer(i) = &HFFFFFFFF
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        PolygonRasterizer.getInstance().fillPolygon(pathX, pathY, pointCount, pixelBuffer, width, height, &HFFFF00FF)
        Return pixelBuffer
        End Function
    

        Public Overridable Overloads Sub fillPolygon(ByVal polyX As Integer(), ByVal polyY As Integer(), ByVal numPoints As Integer, ByVal buffer As Integer(), ByVal width As Integer, ByVal height As Integer, ByVal colorRGB As Integer)
        If numPoints < 3 Then
        Return
        End If
        Dim fixedPoint_ As FixedPoint = FixedPoint.getInstance()
        Dim x As Integer() = New Integer((numPoints) - 1) {}
        Dim y As Integer() = New Integer((numPoints) - 1) {}
        Dim minY As Integer = height
        Dim maxY As Integer = 0
        If True Then
        Dim i As Integer = 0
        Do While i < numPoints
            x(i) = fixedPoint_.toInt(polyX(i))
            y(i) = fixedPoint_.toInt(polyY(i))
            If y(i) < minY Then
            minY = y(i)
            End If
            If y(i) > maxY Then
            maxY = y(i)
            End If
        jcontinue2:
            i += 1
        Loop
        End If
        jbreak2:
        If minY < 0 Then
        minY = 0
        End If
        If maxY >= height Then
        maxY = height - 1
        End If
        Dim scanlineX As Integer() = New Integer((numPoints) - 1) {}
        If True Then
        Dim scanY As Integer = minY
        Do While scanY <= maxY
            Dim intersectCount As Integer = 0
            If True Then
            Dim i As Integer = 0
            Do While i < numPoints
                Dim [next] As Integer = (i + 1) Mod numPoints
                Dim x1 As Integer = x(i)
                Dim y1 As Integer = y(i)
                Dim x2 As Integer = x([next])
                Dim y2 As Integer = y([next])
                If ((y1 < scanY) AndAlso (y2 >= scanY)) OrElse ((y2 < scanY) AndAlso (y1 >= scanY)) Then
                    If y2 <> y1 Then
                        Dim interX As Integer = x1 + (((scanY - y1) * (x2 - x1)) \ (y2 - y1))
                        scanlineX(JR.postInc(intersectCount)) = interX
                    End If
                End If
            jcontinue4:
                i += 1
            Loop
            End If
            jbreak4:
            If True Then
            Dim i As Integer = 0
            Do While i < (intersectCount - 1)
                If True Then
                Dim j As Integer = i + 1
                Do While j < intersectCount
                    If scanlineX(i) > scanlineX(j) Then
                        Dim temp As Integer = scanlineX(i)
                        scanlineX(i) = scanlineX(j)
                        scanlineX(j) = temp
                    End If
                jcontinue6:
                    j += 1
                Loop
                End If
                jbreak6:
            jcontinue5:
                i += 1
            Loop
            End If
            jbreak5:
            If True Then
            Dim i As Integer = 0
            Do While i < intersectCount
                If (i + 1) >= intersectCount Then
                GoTo jbreak7
                End If
                Dim startX As Integer = scanlineX(i)
                Dim endX As Integer = scanlineX(i + 1)
                If startX < 0 Then
                startX = 0
                End If
                If endX >= width Then
                endX = width - 1
                End If
                Dim rowOffset As Integer = scanY * width
                If True Then
                Dim pixelX As Integer = startX
                Do While pixelX <= endX
                    buffer(rowOffset + pixelX) = colorRGB
                jcontinue8:
                    pixelX += 1
                Loop
                End If
                jbreak8:
            jcontinue7:
                i = i + 2
            Loop
            End If
            jbreak7:
        jcontinue3:
            scanY += 1
        Loop
        End If
        jbreak3:
        End Sub
    

        Public Overridable Overloads Sub main(ByVal args As String())
        Dim width As Integer = 100
        Dim height As Integer = 100
        Dim pathX As Integer() = New Integer((200) - 1) {}
        Dim pathY As Integer() = New Integer((200) - 1) {}
        Dim pixelBuffer As Integer() = New Integer((width * height) - 1) {}
        Dim svgPath As String = "M 32.139812,81.554575 14.450128,74.294372 V 50.000034 25.705697 l 17.73231,-7.268329 C 41.935209,14.439788 49.953112,11.168898 50,11.168723 c 0.04689,-1.74e-4 8.064791,3.270238 17.817562,7.267583 l 17.73231,7.267899 V 50 74.295795 l -17.73231,7.2679 c -9.752771,3.997344 -17.789855,7.264116 -17.860188,7.259492 -0.07033,-0.0046 -8.088235,-3.275499 -17.817562,-7.268612 z"
        PolygonRasterizer.getInstance().getPixelBuffer(svgPath, pathX, pathY, pixelBuffer, width, height)
        End Sub
    End Class

End Namespace

