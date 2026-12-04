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

    Public Class SimpleGeographicMapCellPositionFactory
        Implements GeographicMapCellPositionFactoryInterface
        Public Shared f_NULL_GEOGRAPHIC_MAP_CELL_POSITION As GeographicMapCellPosition

        Shared Sub New()
            SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION = New GeographicMapCellPosition(-1, -1, -1, -1, -1, -1)
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal i_column As Integer, ByVal i_row As Integer, ByVal columns As Integer, ByVal rows As Integer, ByVal width As Integer, ByVal height As Integer) As GeographicMapCellPosition
        Return New GeographicMapCellPosition(i_column, i_row, columns, rows, width, height)
        End Function

        Private Function jimpl_GeographicMapCellPositionFactoryInterface_getInstance_1(ByVal jp0 As BasicGeographicMap, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer) As GeographicMapCellPosition Implements GeographicMapCellPositionFactoryInterface.getInstance
            Return Me.getInstance(jp0, jp1, jp2, jp3, jp4, jp5, jp6)
        End Function
    End Class

End Namespace

