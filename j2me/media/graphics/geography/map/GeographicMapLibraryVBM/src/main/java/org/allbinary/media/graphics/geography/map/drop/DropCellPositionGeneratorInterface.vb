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

    Public Interface DropCellPositionGeneratorInterface
        Overloads Function getName() As String
        Overloads Sub update(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager, ByVal geographicMapInterface_ As BasicGeographicMap)
        Overloads Sub processTick(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Overloads Function isDropAllowedAt(ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As Boolean
    End Interface

End Namespace

