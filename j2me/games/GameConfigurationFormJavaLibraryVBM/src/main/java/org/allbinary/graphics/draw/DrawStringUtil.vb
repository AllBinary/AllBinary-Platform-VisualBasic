' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class DrawStringUtil
        Public f_EMPTY_STRING As String
        Public f_anchor As Integer
        Public Shared f_instance As DrawStringUtil

        Shared Sub New()
            DrawStringUtil.f_instance = New DrawStringUtil()
        End Sub

        Public Sub New()
            Me.jfields_DrawStringUtil()
        End Sub

        Private Sub jfields_DrawStringUtil()
            Me.f_EMPTY_STRING = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Shared Overloads Function getInstance() As DrawStringUtil
        Return DrawStringUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub drawCenterString(ByVal graphics As Graphics, ByVal [string] As String, ByVal offset As Integer, ByVal length As Integer, ByVal x As Integer, ByVal y As Integer)
        Dim width As Integer = (graphics.getFont().substringWidth([string], offset, length) >> 1)
        Try
            graphics.drawSubstring([string], offset, length, x - width, y, Me.f_anchor)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            PreLogUtil.put(JR.toString(New StringMaker().append("Exception: stringLength: ").appendint(JString.length([string])).append(" offset: ").appendint(offset).append(" currentLength: ").appendint(length)), Me, "drawCenterString")
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub drawCenterStrings(ByVal graphics As Graphics, ByVal stringArray As String(), ByVal maxWidth As Integer, ByVal charHeight As Integer, ByVal x As Integer, ByVal y As Integer)
        Dim extraLines As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < stringArray.Length
            Dim [string] As String = stringArray(index)
            If Not JR.sameString([string], Me.f_EMPTY_STRING) Then
                Dim width As Integer = graphics.getFont().stringWidth([string])
                Dim minTotalLines As Integer = 1
                If width > maxWidth Then
                    minTotalLines = (width \ maxWidth) + 1
                End If
                Dim linePortion As Integer = JString.length([string]) \ minTotalLines
                Dim offset As Integer = 0
                Dim currentLength As Integer = linePortion
                Dim size As Integer = JString.length([string])
                Do While offset < size
                    If (offset + currentLength) > size Then
                        currentLength = size - offset
                    End If
                    If (offset + currentLength) <> size Then
                        Do While (currentLength > 0) AndAlso (JString.charAt(stringArray(index), offset + currentLength) <> " "c)
                            currentLength -= 1
                        jcontinue3:
                        Loop
                        jbreak3:
                        If currentLength <= 4 Then
                            currentLength = linePortion
                        End If
                    End If
                    Me.drawCenterString(graphics, [string], offset, currentLength, x, y + ((index + (JR.postInc(extraLines))) * charHeight))
                    offset = offset + currentLength
                    currentLength = linePortion
                jcontinue2:
                Loop
                jbreak2:
                extraLines -= 1
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

