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

    Public Class DrawVerticalStringUtil
        Public f_EMPTY_STRING As String
        Public f_anchor As Integer
        Public f_charHeight As Integer
        Public f_offsetY As Integer
        Public f_offsetXArray As Integer()
        Public Shared f_instance As DrawVerticalStringUtil

        Shared Sub New()
            DrawVerticalStringUtil.f_instance = New DrawVerticalStringUtil()
        End Sub

        Public Sub New()
            Me.jfields_DrawVerticalStringUtil()
        End Sub

        Private Sub jfields_DrawVerticalStringUtil()
            Me.f_EMPTY_STRING = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_anchor = Anchor.f_TOP_LEFT
            Me.f_offsetXArray = NullUtil.getInstance().f_NULL_INT_ARRAY
        End Sub
    

        Public Shared Overloads Function getInstance() As DrawVerticalStringUtil
        Return DrawVerticalStringUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics, ByVal string_ As String)
        Dim openGLFeatureUtil_ As OpenGLFeatureUtil = OpenGLFeatureUtil.getInstance()
        Dim font_ As Font = graphics_.getFont()
        Me.f_charHeight = font_.getHeight()
        Me.f_offsetY = 0
        If J2MEUtil.isHTML() Then
            Me.f_charHeight = Me.f_charHeight + 1
        ElseIf openGLFeatureUtil_.isAnyThreed() Then
            Me.f_charHeight = Me.f_charHeight + 2
            If AndroidUtil.isAndroid() Then
            Else
                Me.f_offsetY = 2 + ((Me.f_charHeight * 2) \ 3)
            End If
        End If
        Dim size As Integer = JString.length(string_)
        Dim aChar As Char = ChrW(0)
        Dim offsetXArray As Integer() = New Integer((size) - 1) {}
        If True Then
        Dim index As Integer = size - 1
        Do While index >= 0
            aChar = JString.charAt(string_, index)
            If openGLFeatureUtil_.isAnyThreed() Then
                offsetXArray(index) = font_.charWidth(aChar) \ 2
            End If
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        Me.f_offsetXArray = offsetXArray
        End Sub
    

        Public Overridable Overloads Sub paintVerticle(ByVal graphics_ As Graphics, ByVal string_ As String, ByVal x As Integer, ByVal y As Integer, ByVal anchor_ As Integer)
        Dim size As Integer = JString.length(string_)
        Dim aChar As Char = ChrW(0)
        If True Then
        Dim index As Integer = size - 1
        Do While index >= 0
            aChar = JString.charAt(string_, index)
            graphics_.drawChar(aChar, x + Me.f_offsetXArray(index), (y + (Me.f_charHeight * index)) + Me.f_offsetY, anchor_)
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overridable Overloads Sub drawCenterString(ByVal graphics_ As Graphics, ByVal string_ As String, ByVal offset As Integer, ByVal length As Integer, ByVal x As Integer, ByVal y As Integer)
        Dim width As Integer = (graphics_.getFont().substringWidth(string_, offset, length) >> 1)
        Try
            graphics_.drawSubstring(string_, offset, length, x - width, y, Me.f_anchor)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            PreLogUtil.put(JR.toString(New StringMaker().append("Exception: stringLength: ").appendint(JString.length(string_)).append(" offset: ").appendint(offset).append(" currentLength: ").appendint(length)), Me, "drawCenterString")
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub drawCenterStrings(ByVal graphics_ As Graphics, ByVal stringArray As String(), ByVal maxWidth As Integer, ByVal x As Integer, ByVal y As Integer)
        Dim extraLines As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < stringArray.Length
            Dim string_ As String = stringArray(index)
            If Not JR.sameString(string_, Me.f_EMPTY_STRING) Then
                Dim width As Integer = graphics_.getFont().stringWidth(string_)
                Dim minTotalLines As Integer = 1
                If width > maxWidth Then
                    minTotalLines = (width \ maxWidth) + 1
                End If
                Dim linePortion As Integer = JString.length(string_) \ minTotalLines
                Dim offset As Integer = 0
                Dim currentLength As Integer = linePortion
                Dim size As Integer = JString.length(string_)
                Do While offset < size
                    If (offset + currentLength) > size Then
                        currentLength = size - offset
                    End If
                    If (offset + currentLength) <> size Then
                        Do While (currentLength > 0) AndAlso (JString.charAt(stringArray(index), offset + currentLength) <> " "c)
                            currentLength -= 1
                        jcontinue5:
                        Loop
                        jbreak5:
                        If currentLength <= 4 Then
                            currentLength = linePortion
                        End If
                    End If
                    Me.drawCenterString(graphics_, string_, offset, currentLength, x, y + ((index + (JR.postInc(extraLines))) * Me.f_charHeight))
                    offset = offset + currentLength
                    currentLength = linePortion
                jcontinue4:
                Loop
                jbreak4:
                extraLines -= 1
            End If
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        End Sub
    End Class

End Namespace

