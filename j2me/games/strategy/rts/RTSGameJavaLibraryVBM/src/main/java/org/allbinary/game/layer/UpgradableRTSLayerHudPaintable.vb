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

    Public Class UpgradableRTSLayerHudPaintable
        Inherits SelectionHudPaintable
        Public f_PERCENT As String
        Public f_rtsLayer As CollidableDestroyableDamageableLayer
        Public f_costY As Integer
        Public f_costY1 As Integer
        Public f_percentCompleteX2 As Integer
        Public f_rtsLayerCompositePaintableLateInit As RTSLayerCompositePaintable
        Public f_charHeight As Integer
        Public f_charWidth As Integer
        Public f_percentComplete As Integer
        Public f_percentCompleteX As Integer
        Public f_percentCompleteArray As Char()
        Public f_currentTotalDigits As Integer
        Public Shared f_instance As UpgradableRTSLayerHudPaintable

        Shared Sub New()
            UpgradableRTSLayerHudPaintable.f_instance = New UpgradableRTSLayerHudPaintable()
        End Sub

        Private Sub jfields_UpgradableRTSLayerHudPaintable()
            Me.f_PERCENT = "%"
            Me.f_rtsLayer = CollidableDestroyableDamageableLayer.getNullInstance()
            Me.f_percentCompleteArray = CharArrayFactory.getInstance().getZeroCharArray()
        End Sub
    

        Public Shared Overloads Function getInstance() As UpgradableRTSLayerHudPaintable
        Return UpgradableRTSLayerHudPaintable.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_UpgradableRTSLayerHudPaintable()
        End Sub
    

        Public Overloads Overrides Sub updateMeasurement(ByVal graphics As Graphics)
        MyBase.updateMeasurement(graphics)
        Dim font As Font = graphics.getFont()
        Me.f_charHeight = font.getHeight()
        Me.f_charWidth = MyFontProcessor.defaultCharWidth(font)
        End Sub
    

        Public Overloads Overrides Sub update()
        MyBase.update()
        Dim commonButtons As CommonButtons = CommonButtons.getInstance()
        Me.f_costY = (Me.f_y + commonButtons.f_STANDARD_BUTTON_SIZE)
        Me.f_costY1 = ((Me.f_y + commonButtons.f_STANDARD_BUTTON_SIZE) - Me.f_charHeight)
        Me.f_percentCompleteX2 = (Me.f_imageX + commonButtons.f_STANDARD_BUTTON_SIZE) - Me.f_charWidth
        Dim displayInfoSingleton As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        If displayInfoSingleton.getLastWidth() > 320 Then
            Me.f_rtsLayerCompositePaintableLateInit = New UpgradableWideRTSLayerPaintable(Me)
        Else
            Me.f_rtsLayerCompositePaintableLateInit = New RTSLayerCompositePaintable(Me)
        End If
        End Sub
    

        Public Overloads Overrides Sub updateSelectionInfo()
        Dim rtsLayer As RTSLayer = CType(Me.getRtsLayer(), RTSLayer)
        Me.f_rtsLayerCompositePaintableLateInit.update(rtsLayer)
        Me.setAnimationInterface(rtsLayer.getVerticleBuildAnimationInterface())
        Me.setName(rtsLayer.getName())
        End Sub
    

        Public Overloads Overrides Sub updateInfo()
        Dim rtsLayer As RTSLayer = CType(Me.getRtsLayer(), RTSLayer)
        Me.f_percentComplete = rtsLayer.getPercentComplete()
        If Me.f_percentComplete < 10 Then
            Me.f_percentCompleteX = 32
        ElseIf Me.f_percentComplete < 100 Then
            Me.f_percentCompleteX = 24
        Else
            Me.f_percentCompleteX = 16
        End If
        Me.f_percentCompleteArray = Me.getPrimitiveLongUtil().getCharArray(Me.f_percentComplete)
        Me.f_currentTotalDigits = Me.getPrimitiveLongUtil().getCurrentTotalDigits()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics As Graphics)
        MyBase.paint(graphics)
        Me.f_rtsLayerCompositePaintableLateInit.paint(graphics)
        graphics.drawChars(Me.f_percentCompleteArray, 0, Me.f_currentTotalDigits, Me.f_imageX + Me.f_percentCompleteX, Me.f_costY, 0)
        graphics.drawString(Me.f_PERCENT, Me.f_percentCompleteX2, Me.f_costY, 0)
        Me.getAnimationInterface().paintXY(graphics, Me.f_imageX, Me.f_y)
        End Sub
    

        Public Overridable Overloads Sub setRtsLayer(ByVal rtsLayer As RTSLayer)
        Me.f_rtsLayer = rtsLayer
        End Sub
    

        Public Overridable Overloads Function getRtsLayer() As CollidableDestroyableDamageableLayer
        Return Me.f_rtsLayer
        End Function
    End Class

End Namespace

