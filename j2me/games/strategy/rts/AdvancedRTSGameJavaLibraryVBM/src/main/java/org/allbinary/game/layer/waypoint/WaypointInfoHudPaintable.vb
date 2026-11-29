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

    Public Class WaypointInfoHudPaintable
        Inherits SelectionHudPaintable
        Public f_keyvalueDrawString As KeyValueDrawString
        Public f_rtsLayerP As PathFindingLayerInterface
        Public f_textLine2Y As Integer

        Private Sub jfields_WaypointInfoHudPaintable()
            Me.f_rtsLayerP = NullPathFindingLayer.f_NULL_PATH_FINDING_LAYER
        End Sub
    

        Public Sub New()
            Me.jfields_WaypointInfoHudPaintable()
        Me.f_keyvalueDrawString = New KeyValueDrawString("Owner: ", Me.f_textX)
        End Sub
    

        Public Overloads Overrides Sub updateMeasurement(ByVal graphics As Graphics)
        MyBase.updateMeasurement(graphics)
        Dim font As Font = graphics.getFont()
        Me.f_textLine2Y = (Me.f_y + font.getHeight())
        End Sub
    

        Public Overloads Overrides Sub updateSelectionInfo()
        Dim rtsLayer As RTSLayer = CType(Me.f_rtsLayerP, RTSLayer)
        Me.setName(rtsLayer.getName())
        Me.setAnimationInterface(rtsLayer.getVerticleBuildAnimationInterface())
        Me.f_keyvalueDrawString.update(rtsLayer.getParentLayer().getName())
        End Sub
    

        Public Overridable Overloads Sub setRtsLayer(ByVal rtsLayer As RTSLayer)
        Me.f_rtsLayerP = rtsLayer
        End Sub
    

        Public Overridable Overloads Function getRtsLayer() As PathFindingLayerInterface
        Return Me.f_rtsLayerP
        End Function
    

        Public Overloads Overrides Sub paint(ByVal graphics As Graphics)
        MyBase.paint(graphics)
        Me.f_keyvalueDrawString.paint(graphics, Me.f_textLine2Y)
        Me.getAnimationInterface().paintXY(graphics, Me.f_imageX, Me.f_y)
        End Sub
    End Class

End Namespace

