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

    Public Interface PathFindingNodeCostInfoFactoryBaseInterface
        Overloads Sub create(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal comingFromGeographicMapCellPosition As GeographicMapCellPosition, ByVal geographicMapCellPosition_ As GeographicMapCellPosition, ByVal costFromStart As Long, ByVal costToEnd As Long)
        Overloads Function getTotalCost(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal comingFromGeographicMapCellPosition As GeographicMapCellPosition, ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As Long
    End Interface

End Namespace

