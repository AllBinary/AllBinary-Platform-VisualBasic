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

    Public Interface RTSPlayerLayerInterface
        Inherits GameNotificationHudCompositeInterface, BuildMenuCompositeInterface, PlayerGameInputCompositeInterface, DestroyedEventListenerInterface, TickableInterface, PathFindingLayerInterface
        Overloads Function getCapital() As Capital
        Overloads Function getRTSFormInput() As RTSFormInput
        Overloads Sub add(ByVal sound_ As Sound)
        Overloads Function getPlayerOwnedRTSLayers() As PlayerOwnedRTSLayers
        Overloads Function implmentsArtificialIntelligenceCompositeInterface() As Boolean
    End Interface

End Namespace

