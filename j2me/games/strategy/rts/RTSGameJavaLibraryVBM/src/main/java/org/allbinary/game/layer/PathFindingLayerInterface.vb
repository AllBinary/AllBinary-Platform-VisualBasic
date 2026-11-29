' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Interface PathFindingLayerInterface
        Inherits WaypointLayerInterface, GameKeyEventSourceInterface, GroupInterfaceCompositeInterface, DestroyableInterface
        Overloads Function getEndGeographicMapCellPositionList() As BasicArrayList
        Overloads Function shouldHandleStartSameAsEnd() As Boolean
        Overloads Function getGeographicMapCellPositionArea() As GeographicMapCellPositionAreaBase
        Overloads Function getHudPaintable() As SelectionHudPaintable
        Overloads Sub handleCost(ByVal ownerLayer As PathFindingLayerInterface)
        Overloads Function getParentLayer() As PathFindingLayerInterface
        Overloads Function getRTSLayer2LogHelper() As RTSLayer2LogHelper
        Overloads Sub setTarget(ByVal targetGameLayer As PathFindingLayerInterface)
    End Interface

End Namespace

