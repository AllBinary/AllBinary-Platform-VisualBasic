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

    Public Interface AdvancedRTSPlayerLayerInterface
        Inherits RTSPlayerLayerInterface
        Overloads Function getAdvancedPlayerOwnedRTSLayers() As AdvancedPlayerOwnedRTSLayers
        Overloads Function isLocalPlayer() As Boolean
        Overloads Function getGameType() As GameType
        Overloads Function getDecalBasicColor() As BasicColor
    End Interface

End Namespace

