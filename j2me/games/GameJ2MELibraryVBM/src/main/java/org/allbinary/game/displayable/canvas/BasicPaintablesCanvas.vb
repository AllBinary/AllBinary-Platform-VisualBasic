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

    Public Class BasicPaintablesCanvas
        Inherits GameCommandCanvas
        Public f_paintableArray As Paintable()
        Public f_colorFillPaintable As ColorFillBasePaintable
    

        Public Sub New(ByVal cmdListener As CommandListener, ByVal name As String, ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager, ByVal paintableArray As Paintable())
            MyBase.New(cmdListener, name, allBinaryGameLayerManager_.getBackgroundBasicColor(), allBinaryGameLayerManager_.getForegroundBasicColor())
        
        Me.f_paintableArray = paintableArray
        Me.f_colorFillPaintable = ColorFillPaintableFactory.getInstance().getInstance(allBinaryGameLayerManager_.getBackgroundBasicColor(), False)
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_colorFillPaintable.paint(graphics_)
        graphics_.setColor(Me.f_foregroundColor)
        If True Then
        Dim index As Integer = Me.f_paintableArray.Length - 1
        Do While index >= 0
            Me.f_paintableArray(index).paint(graphics_)
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        MyBase.paint(graphics_)
        End Sub
    End Class

End Namespace

