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

    Public Class PathFindingNodeCostInfoFactoryBase
        Implements PathFindingNodeCostInfoFactoryBaseInterface
        Public Shared f_NULL_PATH_FINDING_NODE_COST_INFO_FACTORY_BASE As PathFindingNodeCostInfoFactoryBase

        Shared Sub New()
            PathFindingNodeCostInfoFactoryBase.f_NULL_PATH_FINDING_NODE_COST_INFO_FACTORY_BASE = New PathFindingNodeCostInfoFactoryBase()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub create(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal comingFromGeographicMapCellPosition As GeographicMapCellPosition, ByVal geographicMapCellPosition_ As GeographicMapCellPosition, ByVal costFromStart As Long, ByVal costToEnd As Long)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function getTotalCost(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal comingFromGeographicMapCellPosition As GeographicMapCellPosition, ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As Long
        Throw JR.toThrow(New JRuntimeException())
        End Function

        Private Sub jimpl_PathFindingNodeCostInfoFactoryBaseInterface_create_1(ByVal jp0 As BasicGeographicMap, ByVal jp1 As GeographicMapCellPosition, ByVal jp2 As GeographicMapCellPosition, ByVal jp3 As Long, ByVal jp4 As Long) Implements PathFindingNodeCostInfoFactoryBaseInterface.create
            Me.create(jp0, jp1, jp2, jp3, jp4)
        End Sub

        Private Function jimpl_PathFindingNodeCostInfoFactoryBaseInterface_getTotalCost_2(ByVal jp0 As BasicGeographicMap, ByVal jp1 As GeographicMapCellPosition, ByVal jp2 As GeographicMapCellPosition) As Long Implements PathFindingNodeCostInfoFactoryBaseInterface.getTotalCost
            Return Me.getTotalCost(jp0, jp1, jp2)
        End Function
    End Class

End Namespace

