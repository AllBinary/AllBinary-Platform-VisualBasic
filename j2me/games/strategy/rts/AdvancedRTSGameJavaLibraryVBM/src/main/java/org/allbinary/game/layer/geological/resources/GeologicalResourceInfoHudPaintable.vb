' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class GeologicalResourceInfoHudPaintable
        Inherits WaypointInfoHudPaintable
        Public f_keyvalueDrawString As KeyValueDrawCharArray
        Public f_fontHeight As Integer
        Public Const f_RESOURCES As String = "Resources: "

        Private Sub jfields_GeologicalResourceInfoHudPaintable()
            Me.f_fontHeight = 0
        End Sub
    

        Public Sub New()
            Me.jfields_GeologicalResourceInfoHudPaintable()
        Me.f_keyvalueDrawString = New KeyValueDrawCharArray(GeologicalResourceInfoHudPaintable.f_RESOURCES, Me.f_textX)
        End Sub
    

        Public Overloads Overrides Sub updateMeasurement(ByVal graphics_ As Graphics)
        MyBase.updateMeasurement(graphics_)
        Dim font_ As Font = graphics_.getFont()
        Me.f_fontHeight = (2 * font_.getHeight())
        End Sub
    

        Public Overloads Overrides Sub updateSelectionInfo()
        MyBase.updateSelectionInfo()
        Dim rtsLayer_ As RTSLayer = CType(Me.f_rtsLayerP, RTSLayer)
        Dim list As BasicArrayList = rtsLayer_.f_geographicMapCellPositionAreaBase.getOccupyingGeographicMapCellPositionList()
        Dim total As Integer = 0
        If True Then
        Dim index As Integer = list.size()
        Do While (JR.preDec(index)) >= 0
            Dim geographicMapCellPosition_ As GeologicalGeographicMapCellPosition = CType(list.[get](index), GeologicalGeographicMapCellPosition)
            total = total + geographicMapCellPosition_.getGeologicalResource().getTotal()
        jcontinue1:
        Loop
        End If
        jbreak1:
        Me.f_keyvalueDrawString.update(Me.getPrimitiveLongUtil().getCharArray(total), Me.getPrimitiveLongUtil().getCurrentTotalDigits())
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        MyBase.paint(graphics_)
        Me.f_keyvalueDrawString.paint(graphics_, (Me.f_y + Me.f_fontHeight))
        End Sub
    End Class

End Namespace

