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

    Public Class RTSLayerHudPaintable
        Inherits SelectionHudPaintable
        Implements UpdateMyFontInterface
        Public f_weaponProperties As String()
        Public f_rtsLayer As CollidableDestroyableDamageableLayer
        Public f_costY As Integer
        Public f_costY1 As Integer
        Public f_fontHeight As Integer
        Public Shared f_instance As RTSLayerHudPaintable

        Shared Sub New()
            RTSLayerHudPaintable.f_instance = New RTSLayerHudPaintable()
        End Sub

        Private Sub jfields_RTSLayerHudPaintable()
            Me.f_weaponProperties = StringUtil.getInstance().getArrayInstance()
            Me.f_rtsLayer = CollidableDestroyableDamageableLayer.getNullInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As RTSLayerHudPaintable
        Return RTSLayerHudPaintable.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_RTSLayerHudPaintable()
        End Sub
    

        Public Overloads Overrides Sub updateMeasurement(ByVal graphics_ As Graphics)
        MyBase.updateMeasurement(graphics_)
        Dim font_ As Font = graphics_.getFont()
        Me.f_fontHeight = font_.getHeight()
        Me.f_costY1 = (Me.f_y + ((Me.f_weaponProperties.Length + 1) * Me.f_fontHeight))
        If Not (AndroidUtil.isAndroid()) Then
            Me.f_costY = Me.f_costY1
        Else
            Me.f_costY = (Me.f_y + ((Me.f_weaponProperties.Length + 2) * Me.f_fontHeight))
        End If
        End Sub
    

        Public Overloads Overrides Sub updateSelectionInfo()
        Me.setName(Me.getRtsLayer().getName())
        Dim partInterface_ As BasicWeaponPart = CType(Me.getRtsLayer().getPartInterfaceArray()(0), BasicWeaponPart)
        Me.f_weaponProperties = partInterface_.getWeaponProperties().toStringArray()
        Me.f_myFontProcessor = Me.f_updateMyFontProcessor
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        MyBase.paint(graphics_)
        Dim size As Integer = Me.f_weaponProperties.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            graphics_.drawString(Me.f_weaponProperties(index), Me.f_textX, Me.f_y + ((index + 1) * Me.f_fontHeight), 0)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub setRtsLayer(ByVal rtsLayer_ As RTSLayer)
        Me.f_rtsLayer = rtsLayer_
        End Sub
    

        Public Overloads Function getRtsLayer() As CollidableDestroyableDamageableLayer
        Return Me.f_rtsLayer
        End Function

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

