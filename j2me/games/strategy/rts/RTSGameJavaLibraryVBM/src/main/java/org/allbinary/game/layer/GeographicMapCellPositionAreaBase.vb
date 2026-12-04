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

    Public Class GeographicMapCellPositionAreaBase
        Implements GeographicMapCellPositionAreaInterface
        Public Shared f_NULL_GEOGRPAHIC_MAP_POSITION_AREA_BASE As GeographicMapCellPositionAreaBase

        Shared Sub New()
            GeographicMapCellPositionAreaBase.f_NULL_GEOGRPAHIC_MAP_POSITION_AREA_BASE = New GeographicMapCellPositionAreaBase()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getNextSurroundingGeographicMapCellPosition() As GeographicMapCellPosition
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getOccupyingGeographicMapCellPositionList() As BasicArrayList
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getSurroundingGeographicMapCellPositionList() As BasicArrayList
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub update(ByVal geographicMapInterface_ As BasicGeographicMap)
        Throw JR.toThrow(New JRuntimeException())
        End Sub

        Private Function jimpl_GeographicMapCellPositionAreaInterface_getNextSurroundingGeographicMapCellPosition_1() As GeographicMapCellPosition Implements GeographicMapCellPositionAreaInterface.getNextSurroundingGeographicMapCellPosition
            Return Me.getNextSurroundingGeographicMapCellPosition()
        End Function

        Private Function jimpl_GeographicMapCellPositionAreaInterface_getOccupyingGeographicMapCellPositionList_2() As BasicArrayList Implements GeographicMapCellPositionAreaInterface.getOccupyingGeographicMapCellPositionList
            Return Me.getOccupyingGeographicMapCellPositionList()
        End Function

        Private Function jimpl_GeographicMapCellPositionAreaInterface_getSurroundingGeographicMapCellPositionList_3() As BasicArrayList Implements GeographicMapCellPositionAreaInterface.getSurroundingGeographicMapCellPositionList
            Return Me.getSurroundingGeographicMapCellPositionList()
        End Function

        Private Sub jimpl_GeographicMapCellPositionAreaInterface_update_4(ByVal jp0 As BasicGeographicMap) Implements GeographicMapCellPositionAreaInterface.update
            Me.update(jp0)
        End Sub
    End Class

End Namespace

