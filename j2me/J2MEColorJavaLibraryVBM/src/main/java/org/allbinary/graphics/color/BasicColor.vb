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

    Public Class BasicColor
        Public f_name As String
        Public f_value As Integer
        Public f_redComponent As Single
        Public f_greenComponent As Single
        Public f_blueComponent As Single
        Public f_alphaComponent As Single
        Public f_red As Short
        Public f_green As Short
        Public f_blue As Short
        Public f_alpha As Short
    

        Public Sub New(ByVal alphaValue As Integer, ByVal value As Integer, ByVal name As String)
        Me.f_name = name
        Dim tempValue As Integer = 0
        Dim basicColorUtil_ As BasicColorUtil = BasicColorUtil.getInstance()
        If basicColorUtil_.f_isAlpha Then
            If basicColorUtil_.f_ffOpaque Then
                tempValue = alphaValue Or value
            Else
                tempValue = &H00000000 Or value
            End If
        Else
            tempValue = value
        End If
        Dim alphaInt As Integer = ((tempValue >> 24) And 255)
        Me.f_alpha = CShort(alphaInt)
        Me.f_alphaComponent = (CSng(alphaInt)) / 255
        Dim redInt As Integer = ((tempValue >> 16) And 255)
        Me.f_red = CShort(redInt)
        Me.f_redComponent = (CSng(redInt)) / 255
        Dim greenInt As Integer = ((tempValue >> 8) And 255)
        Me.f_green = CShort(greenInt)
        Me.f_greenComponent = (CSng(greenInt)) / 255
        Dim blueInt As Integer = ((tempValue) And 255)
        Me.f_blue = CShort(blueInt)
        Me.f_blueComponent = (CSng(blueInt)) / 255
        Me.f_value = tempValue
        End Sub
    

        Public Overridable Overloads Function intValue() As Integer
        Return Me.f_value
        End Function
    

        Public Overridable Overloads Function toInt() As Integer
        Return Me.f_value
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("BasicColor: ")
        stringBuffer.append("Alpha: ")
        stringBuffer.appendshort(Me.f_alpha)
        stringBuffer.append(" Red: ")
        stringBuffer.appendshort(Me.f_red)
        stringBuffer.append(" Green: ")
        stringBuffer.appendshort(Me.f_green)
        stringBuffer.append(" Blue: ")
        stringBuffer.appendshort(Me.f_blue)
        stringBuffer.append(" Value: ")
        stringBuffer.appendint(Me.f_value)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function getRedComponent() As Single
        Return Me.f_redComponent
        End Function
    

        Public Overridable Overloads Function getGreenComponent() As Single
        Return Me.f_greenComponent
        End Function
    

        Public Overridable Overloads Function getBlueComponent() As Single
        Return Me.f_blueComponent
        End Function
    

        Public Overridable Overloads Function getAlphaComponent() As Single
        Return Me.f_alphaComponent
        End Function
    End Class

End Namespace

