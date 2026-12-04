' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class NullVehicleLayer
        Implements VehicleLayerInterface
        Public Shared f_NULL_VEHICLE_LAYER As NullVehicleLayer

        Shared Sub New()
            NullVehicleLayer.f_NULL_VEHICLE_LAYER = New NullVehicleLayer()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getGroupInterface() As Group()
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub setPosition(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function getHeight() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getWidth() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getHalfHeight() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getHalfWidth() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getXP() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getYP() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getZP() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getX2() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getY2() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getZ2() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function isVisible() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub moveDXYZ(ByVal dx As Integer, ByVal dy As Integer, ByVal dz As Integer)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub setVisible(ByVal visible As Boolean)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function implmentsTickableInterface() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function implmentsCollidableInterface() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function implmentsGameInputInterface() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function implmentsArtificialIntelligenceCompositeInterface() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function [getType]() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getVehicleProperties() As VehicleProperties
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getGameKeyEventList() As BasicArrayList
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getSpeedBasicDecimal() As BasicDecimal
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function isReadyForExplosion() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getRotationAnimationInterface() As RotationAnimation
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub setRotationAnimationInterface(ByVal animationInterface_ As RotationAnimation)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function isDestroyed() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function isFinish() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getFinalPosition() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub handleFinish()
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function getGeographicMapCellPositionTracking() As GeographicMapCellPositionTracking
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getGeographicMapCellHistoryArray() As GeographicMapCellHistory()
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub setGeographicMapCellHistoryArray(ByVal geographicMapCellHistory_ As GeographicMapCellHistory())
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Sub paintThreed(ByVal graphics_ As Graphics)
        End Sub

        Private Function jimpl_VehicleLayerInterface_getGameKeyEventList_1() As BasicArrayList Implements VehicleLayerInterface.getGameKeyEventList
            Return Me.getGameKeyEventList()
        End Function

        Private Function jimpl_VehicleLayerInterface_getSpeedBasicDecimal_2() As BasicDecimal Implements VehicleLayerInterface.getSpeedBasicDecimal
            Return Me.getSpeedBasicDecimal()
        End Function

        Private Function jimpl_VehicleLayerInterface_isReadyForExplosion_3() As Boolean Implements VehicleLayerInterface.isReadyForExplosion
            Return Me.isReadyForExplosion()
        End Function

        Private Function jimpl_VehicleLayerInterface_getRotationAnimationInterface_4() As RotationAnimation Implements VehicleLayerInterface.getRotationAnimationInterface
            Return Me.getRotationAnimationInterface()
        End Function

        Private Sub jimpl_VehicleLayerInterface_setRotationAnimationInterface_5(ByVal jp0 As RotationAnimation) Implements VehicleLayerInterface.setRotationAnimationInterface
            Me.setRotationAnimationInterface(jp0)
        End Sub

        Private Function jimpl_VehicleLayerInterface_isDestroyed_6() As Boolean Implements VehicleLayerInterface.isDestroyed
            Return Me.isDestroyed()
        End Function

        Private Function jimpl_VehicleLayerInterface_isFinish_7() As Boolean Implements VehicleLayerInterface.isFinish
            Return Me.isFinish()
        End Function

        Private Function jimpl_VehicleLayerInterface_getFinalPosition_8() As Integer Implements VehicleLayerInterface.getFinalPosition
            Return Me.getFinalPosition()
        End Function

        Private Sub jimpl_VehicleLayerInterface_handleFinish_9() Implements VehicleLayerInterface.handleFinish
            Me.handleFinish()
        End Sub

        Private Function jimpl_VehicleLayerInterface_getGeographicMapCellPositionTracking_10() As GeographicMapCellPositionTracking Implements VehicleLayerInterface.getGeographicMapCellPositionTracking
            Return Me.getGeographicMapCellPositionTracking()
        End Function

        Private Function jimpl_VehicleLayerInterface_getGeographicMapCellHistoryArray_11() As GeographicMapCellHistory() Implements VehicleLayerInterface.getGeographicMapCellHistoryArray
            Return Me.getGeographicMapCellHistoryArray()
        End Function

        Private Sub jimpl_VehicleLayerInterface_setGeographicMapCellHistoryArray_12(ByVal jp0 As GeographicMapCellHistory()) Implements VehicleLayerInterface.setGeographicMapCellHistoryArray
            Me.setGeographicMapCellHistoryArray(jp0)
        End Sub

        Private Function jimpl_LayerInterface_getHeight_1() As Integer Implements LayerInterface.getHeight
            Return Me.getHeight()
        End Function

        Private Function jimpl_LayerInterface_getWidth_2() As Integer Implements LayerInterface.getWidth
            Return Me.getWidth()
        End Function

        Private Function jimpl_LayerInterface_getHalfHeight_3() As Integer Implements LayerInterface.getHalfHeight
            Return Me.getHalfHeight()
        End Function

        Private Function jimpl_LayerInterface_getHalfWidth_4() As Integer Implements LayerInterface.getHalfWidth
            Return Me.getHalfWidth()
        End Function

        Private Function jimpl_LayerInterface_getXP_5() As Integer Implements LayerInterface.getXP
            Return Me.getXP()
        End Function

        Private Function jimpl_LayerInterface_getYP_6() As Integer Implements LayerInterface.getYP
            Return Me.getYP()
        End Function

        Private Function jimpl_LayerInterface_getZP_7() As Integer Implements LayerInterface.getZP
            Return Me.getZP()
        End Function

        Private Function jimpl_LayerInterface_getX2_8() As Integer Implements LayerInterface.getX2
            Return Me.getX2()
        End Function

        Private Function jimpl_LayerInterface_getY2_9() As Integer Implements LayerInterface.getY2
            Return Me.getY2()
        End Function

        Private Function jimpl_LayerInterface_getZ2_10() As Integer Implements LayerInterface.getZ2
            Return Me.getZ2()
        End Function

        Private Function jimpl_LayerInterface_isVisible_11() As Boolean Implements LayerInterface.isVisible
            Return Me.isVisible()
        End Function

        Private Sub jimpl_LayerInterface_moveDXYZ_12(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements LayerInterface.moveDXYZ
            Me.moveDXYZ(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_LayerInterface_setVisible_13(ByVal jp0 As Boolean) Implements LayerInterface.setVisible
            Me.setVisible(jp0)
        End Sub

        Private Function jimpl_LayerInterface_implmentsTickableInterface_14() As Boolean Implements LayerInterface.implmentsTickableInterface
            Return Me.implmentsTickableInterface()
        End Function

        Private Function jimpl_LayerInterface_implmentsCollidableInterface_15() As Boolean Implements LayerInterface.implmentsCollidableInterface
            Return Me.implmentsCollidableInterface()
        End Function

        Private Function jimpl_LayerInterface_implmentsGameInputInterface_16() As Boolean Implements LayerInterface.implmentsGameInputInterface
            Return Me.implmentsGameInputInterface()
        End Function

        Private Function jimpl_LayerInterface_implmentsArtificialIntelligenceCompositeInterface_17() As Boolean Implements LayerInterface.implmentsArtificialIntelligenceCompositeInterface
            Return Me.implmentsArtificialIntelligenceCompositeInterface()
        End Function

        Private Function jimpl_LayerInterface_getType_18() As Integer Implements LayerInterface.[getType]
            Return Me.[getType]()
        End Function

        Private Function jimpl_VehiclePropertiesCompositeInterface_getVehicleProperties_1() As VehicleProperties Implements VehiclePropertiesCompositeInterface.getVehicleProperties
            Return Me.getVehicleProperties()
        End Function

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function

        Private Sub jimpl_PaintableInterface_paint_1(ByVal jp0 As Graphics) Implements PaintableInterface.paint
            Me.paint(jp0)
        End Sub

        Private Sub jimpl_PaintableInterface_paintThreed_2(ByVal jp0 As Graphics) Implements PaintableInterface.paintThreed
            Me.paintThreed(jp0)
        End Sub

        Private Function jimpl_GroupInterfaceCompositeInterface_getGroupInterface_1() As Group() Implements GroupInterfaceCompositeInterface.getGroupInterface
            Return Me.getGroupInterface()
        End Function

        Private Sub jimpl_PositionInterface_setPosition_1(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements PositionInterface.setPosition
            Me.setPosition(jp0, jp1, jp2)
        End Sub
    End Class

End Namespace

