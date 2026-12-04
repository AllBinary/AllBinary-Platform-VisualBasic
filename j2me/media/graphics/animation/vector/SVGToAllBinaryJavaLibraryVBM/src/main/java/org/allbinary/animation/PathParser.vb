' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class PathParser

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function tokenize(ByVal d As String) As String()
        Dim tokens As BasicArrayList = New BasicArrayListD()
        Dim sb As StringBuffer = New StringBuffer()
        If True Then
        Dim i As Integer = 0
        Do While i < JString.length(d)
            Dim c As Char = JString.charAt(d, i)
            If ((((c = " "c) OrElse (c = ","c)) OrElse (c = ChrW(9))) OrElse (c = ChrW(10))) OrElse (c = ChrW(13)) Then
                If sb.length() > 0 Then
                    tokens.add(JR.toString(sb))
                    sb.setLength(0)
                End If
            ElseIf (((((((((c = "M"c) OrElse (c = "m"c)) OrElse (c = "L"c)) OrElse (c = "l"c)) OrElse (c = "V"c)) OrElse (c = "v"c)) OrElse (c = "C"c)) OrElse (c = "c"c)) OrElse (c = "Z"c)) OrElse (c = "z"c) Then
                If sb.length() > 0 Then
                    tokens.add(JR.toString(sb))
                    sb.setLength(0)
                End If
                tokens.add(JString.valueOf(c))
            Else
                sb.append(c)
            End If
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        If sb.length() > 0 Then
        tokens.add(JR.toString(sb))
        End If
        Dim res As String() = New String((tokens.size()) - 1) {}
        tokens.toArrayType(res)
        Return res
        End Function
    

        Public Shared Overloads Function parsePath(ByVal d As String, ByVal outX As Integer(), ByVal outY As Integer(), ByVal maxPoints As Integer) As Integer
        Dim tokens As String() = PathParser.tokenize(d)
        Dim count As Integer() = New Integer() {0}
        Dim fixedPoint_ As FixedPoint = FixedPoint.getInstance()
        Dim curX As Integer = 0
        Dim curY As Integer = 0
        Dim startX As Integer = 0
        Dim startY As Integer = 0
        Dim idx As Integer = 0
        Do While idx < tokens.Length
            Dim tok As String = tokens(JR.postInc(idx))
            Dim cmd As Char = JString.charAt(tok, 0)
            If (cmd = "M"c) OrElse (cmd = "m"c) Then
                Dim x As Integer = fixedPoint_.toFixed(JDouble.parseDouble(tokens(JR.postInc(idx))))
                Dim y As Integer = fixedPoint_.toFixed(JDouble.parseDouble(tokens(JR.postInc(idx))))
                If cmd = "m"c Then
                    x = x + curX
                    y = y + curY
                End If
                curX = x
                curY = y
                startX = x
                startY = y
                outX(count(0)) = curX
                outY(count(0)) = curY
                count(0) += 1
            ElseIf (cmd = "L"c) OrElse (cmd = "l"c) Then
                Dim x As Integer = fixedPoint_.toFixed(JDouble.parseDouble(tokens(JR.postInc(idx))))
                Dim y As Integer = fixedPoint_.toFixed(JDouble.parseDouble(tokens(JR.postInc(idx))))
                If cmd = "l"c Then
                    x = x + curX
                    y = y + curY
                End If
                curX = x
                curY = y
                outX(count(0)) = curX
                outY(count(0)) = curY
                count(0) += 1
            ElseIf (cmd = "V"c) OrElse (cmd = "v"c) Then
                Dim y As Integer = fixedPoint_.toFixed(JDouble.parseDouble(tokens(JR.postInc(idx))))
                If cmd = "v"c Then
                    y = y + curY
                End If
                curY = y
                outX(count(0)) = curX
                outY(count(0)) = curY
                count(0) += 1
            ElseIf (cmd = "C"c) OrElse (cmd = "c"c) Then
                Dim x1 As Integer = fixedPoint_.toFixed(JDouble.parseDouble(tokens(JR.postInc(idx))))
                Dim y1 As Integer = fixedPoint_.toFixed(JDouble.parseDouble(tokens(JR.postInc(idx))))
                Dim x2 As Integer = fixedPoint_.toFixed(JDouble.parseDouble(tokens(JR.postInc(idx))))
                Dim y2 As Integer = fixedPoint_.toFixed(JDouble.parseDouble(tokens(JR.postInc(idx))))
                Dim x3 As Integer = fixedPoint_.toFixed(JDouble.parseDouble(tokens(JR.postInc(idx))))
                Dim y3 As Integer = fixedPoint_.toFixed(JDouble.parseDouble(tokens(JR.postInc(idx))))
                If cmd = "c"c Then
                    x1 = x1 + curX
                    y1 = y1 + curY
                    x2 = x2 + curX
                    y2 = y2 + curY
                    x3 = x3 + curX
                    y3 = y3 + curY
                End If
                PGUtil.getInstance().flattenCubicBezier(curX, curY, x1, y1, x2, y2, x3, y3, outX, outY, count, maxPoints)
                curX = x3
                curY = y3
            ElseIf (cmd = "Z"c) OrElse (cmd = "z"c) Then
                curX = startX
                curY = startY
                outX(count(0)) = curX
                outY(count(0)) = curY
                count(0) += 1
            End If
            Do While (idx < tokens.Length) AndAlso (Not (PathParser.isCommand(tokens(idx))))
                If (((cmd = "M"c) OrElse (cmd = "m"c)) OrElse (cmd = "L"c)) OrElse (cmd = "l"c) Then
                    Dim x As Integer = fixedPoint_.toFixed(JDouble.parseDouble(tokens(JR.postInc(idx))))
                    Dim y As Integer = fixedPoint_.toFixed(JDouble.parseDouble(tokens(JR.postInc(idx))))
                    If (cmd = "m"c) OrElse (cmd = "l"c) Then
                        x = x + curX
                        y = y + curY
                    End If
                    curX = x
                    curY = y
                    outX(count(0)) = curX
                    outY(count(0)) = curY
                    count(0) += 1
                ElseIf (cmd = "V"c) OrElse (cmd = "v"c) Then
                    Dim y As Integer = fixedPoint_.toFixed(JDouble.parseDouble(tokens(JR.postInc(idx))))
                    If cmd = "v"c Then
                        y = y + curY
                    End If
                    curY = y
                    outX(count(0)) = curX
                    outY(count(0)) = curY
                    count(0) += 1
                End If
            jcontinue3:
            Loop
            jbreak3:
        jcontinue2:
        Loop
        jbreak2:
        Return count(0)
        End Function
    

        Public Shared Overloads Function isCommand(ByVal tok As String) As Boolean
        Dim c As Char = JString.charAt(tok, 0)
        Return JString.indexOf("MmLlVvCcZz", c) >= 0
        End Function
    End Class

End Namespace

