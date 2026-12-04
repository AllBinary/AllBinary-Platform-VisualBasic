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

    Public Class CachingGeographicMapCellPositionFactory
        Inherits BasicGeographicMapCellPositionFactory
    

        Public Sub New(ByVal geographicMapInterface_ As BasicGeographicMap)
            MyBase.New(geographicMapInterface_)
        
        End Sub
    

        Public Overloads Overrides Function createInstance(ByVal i_column As Integer, ByVal i_row As Integer, ByVal width As Integer, ByVal height As Integer) As GeographicMapCellPosition
        Dim hashtable_ As ABHashtable = GeographicMapCellPositionFactory.getHashtable()
        Dim cellPositionKey As String = CellPosition.toStringColRow(i_column, i_row)
        Dim cellPositionCanBeNull As Object = hashtable_.[get](cellPositionKey)
        If cellPositionCanBeNull Is Nothing Then
            cellPositionCanBeNull = Me.f_geographicMapCellPositionFactoryInterface.getInstance(Me.f_geographicMapInterface, i_column, i_row, Me.getColumns(), Me.getRows(), width, height)
            Me.f_geographicMapCellPositionArray(i_row)(i_column) = CType(cellPositionCanBeNull, GeographicMapCellPosition)
            hashtable_.put(cellPositionKey, cellPositionCanBeNull)
        End If
        Return CType(cellPositionCanBeNull, GeographicMapCellPosition)
        End Function
    End Class

End Namespace

