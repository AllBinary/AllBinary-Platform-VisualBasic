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

    Public Class SelectableTextItem
        Inherits ABTextItem
    

        Public Sub New(ByVal label As String, ByVal layout_ As Integer, ByVal altText As String, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(label, layout_, altText, backgroundBasicColor, foregroundBasicColor)
        
        End Sub
    

        Public Overloads Overrides Function isFocusable() As Boolean
        Return True
        End Function
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_myFontProcessor.process(graphics_)
        Dim stringComponent As ABStringComponent = Me.getLabelStringComponent()
        If stringComponent IsNot Nothing Then
            graphics_.setColor(stringComponent.getForegroundBasicColor().intValue())
        End If
        graphics_.drawString(Me.getLabel(), x + 2, y, 0)
        End Sub
    End Class

End Namespace

