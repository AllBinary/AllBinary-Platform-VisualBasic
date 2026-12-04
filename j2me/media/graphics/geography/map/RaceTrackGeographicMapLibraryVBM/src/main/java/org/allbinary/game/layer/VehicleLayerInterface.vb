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

    Public Interface VehicleLayerInterface
        Inherits LayerInterface, VehiclePropertiesCompositeInterface
        Overloads Function getGameKeyEventList() As BasicArrayList
        Overloads Function getSpeedBasicDecimal() As BasicDecimal
        Overloads Function isReadyForExplosion() As Boolean
        Overloads Function getRotationAnimationInterface() As RotationAnimation
        Overloads Sub setRotationAnimationInterface(ByVal animationInterface_ As RotationAnimation)
        Overloads Function isDestroyed() As Boolean
        Overloads Function isFinish() As Boolean
        Overloads Function getFinalPosition() As Integer
        Overloads Sub handleFinish()
        Overloads Function getGeographicMapCellPositionTracking() As GeographicMapCellPositionTracking
        Overloads Function getGeographicMapCellHistoryArray() As GeographicMapCellHistory()
        Overloads Sub setGeographicMapCellHistoryArray(ByVal geographicMapCellHistory_ As GeographicMapCellHistory())
    End Interface

End Namespace

