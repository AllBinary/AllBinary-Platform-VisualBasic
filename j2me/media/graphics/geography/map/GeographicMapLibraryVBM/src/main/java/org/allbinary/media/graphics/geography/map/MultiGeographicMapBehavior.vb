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

    Public Class MultiGeographicMapBehavior

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getCellTypeAt(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As GeographicMapCellType()
        Dim size As Integer = geographicMapInterfaceArray.Length
        Dim cellType As GeographicMapCellType = GeographicMapCellType.f_NULL_GEOGRAPHIC_MAP_CELL_TYPE
        If True Then
        Dim index As Integer = size
        Do While (JR.preDec(index)) >= 0
            cellType = geographicMapInterfaceArray(index).getCellTypeAt(geographicMapCellPosition_)
            geographicMapCellTypeArray(index) = cellType
        jcontinue1:
        Loop
        End If
        jbreak1:
        Return geographicMapCellTypeArray
        End Function
    End Class

End Namespace

