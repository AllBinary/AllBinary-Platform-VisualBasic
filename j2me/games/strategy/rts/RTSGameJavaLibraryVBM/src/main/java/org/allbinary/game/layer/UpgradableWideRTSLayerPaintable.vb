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

    Public Class UpgradableWideRTSLayerPaintable
        Inherits RTSLayerCompositePaintable
        Public f_cost As String

        Private Sub jfields_UpgradableWideRTSLayerPaintable()
            Me.f_cost = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    

        Public Sub New(ByVal upgradableRTSLayerHudPaintable_ As UpgradableRTSLayerHudPaintable)
            MyBase.New(upgradableRTSLayerHudPaintable_)
            Me.jfields_UpgradableWideRTSLayerPaintable()
        
        End Sub
    

        Public Overloads Overrides Sub update(ByVal rtsLayer_ As RTSLayer)
        MyBase.update(rtsLayer_)
        Me.setCost(JR.toString(New StringMaker().append(Me.getUpgradeCost()).append(CommonSeps.getInstance().f_SPACE).append(Me.getDownGradeCost())))
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        graphics_.drawString(Me.getCost(), Me.f_upgradableRTSLayerHudPaintable.f_textX, Me.f_upgradableRTSLayerHudPaintable.f_costY, 0)
        End Sub
    

        Public Overridable Overloads Sub setCost(ByVal cost As String)
        Me.f_cost = cost
        End Sub
    

        Public Overridable Overloads Function getCost() As String
        Return Me.f_cost
        End Function
    End Class

End Namespace

