' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2003 AllBinary 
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

    Public Class RTSLayerCompositePaintable
        Inherits Paintable
        Public f_upgradeCost As String
        Public f_downGradeCost As String
        Public f_UPGRADE As String
        Public f_DOWNGRADE As String
        Public f_upgradableRTSLayerHudPaintable As UpgradableRTSLayerHudPaintable

        Private Sub jfields_RTSLayerCompositePaintable()
            Me.f_upgradeCost = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_downGradeCost = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_UPGRADE = "Up: $"
            Me.f_DOWNGRADE = "Down: $-"
        End Sub
    

        Public Sub New(ByVal upgradableRTSLayerHudPaintable_ As UpgradableRTSLayerHudPaintable)
            Me.jfields_RTSLayerCompositePaintable()
        Me.f_upgradableRTSLayerHudPaintable = upgradableRTSLayerHudPaintable_
        End Sub
    

        Public Overridable Overloads Sub update(ByVal rtsLayer_ As RTSLayer)
        If rtsLayer_.isUpgradeable() Then
            Me.setUpgradeCost(JR.toString(New StringMaker().append(Me.f_UPGRADE).appendint(CInt(rtsLayer_.getUpgradeCost()))))
        Else
            Me.setUpgradeCost(StringUtil.getInstance().f_EMPTY_STRING)
        End If
        If rtsLayer_.isDowngradeable() Then
            Me.setDownGradeCost(JR.toString(New StringMaker().append(Me.f_DOWNGRADE).appendint(rtsLayer_.getDowngradeCost())))
        Else
            Me.setDownGradeCost(StringUtil.getInstance().f_EMPTY_STRING)
        End If
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        graphics_.drawString(Me.getDownGradeCost(), Me.f_upgradableRTSLayerHudPaintable.f_textX, Me.f_upgradableRTSLayerHudPaintable.f_costY1, 0)
        graphics_.drawString(Me.getUpgradeCost(), Me.f_upgradableRTSLayerHudPaintable.f_textX, Me.f_upgradableRTSLayerHudPaintable.f_costY, 0)
        End Sub
    

        Public Overridable Overloads Sub setUpgradeCost(ByVal upgradeCost As String)
        Me.f_upgradeCost = upgradeCost
        End Sub
    

        Public Overridable Overloads Function getUpgradeCost() As String
        Return Me.f_upgradeCost
        End Function
    

        Public Overridable Overloads Sub setDownGradeCost(ByVal downGradeCost As String)
        Me.f_downGradeCost = downGradeCost
        End Sub
    

        Public Overridable Overloads Function getDownGradeCost() As String
        Return Me.f_downGradeCost
        End Function
    End Class

End Namespace

