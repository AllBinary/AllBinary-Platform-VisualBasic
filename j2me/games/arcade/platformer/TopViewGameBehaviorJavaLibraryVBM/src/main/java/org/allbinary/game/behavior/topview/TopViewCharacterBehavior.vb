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

    Public Class TopViewCharacterBehavior

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub terrainEvent(ByVal layer_ As AllBinaryLayer, ByVal direction_ As Direction, ByVal x As Integer, ByVal y As Integer, ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellPosition_ As GeographicMapCellPosition)
        End Sub
    

        Public Overridable Overloads Sub terrainMove(ByVal layer_ As AllBinaryLayer, ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal x As Integer, ByVal y As Integer)
        End Sub
    

        Public Overridable Overloads Function hasSolidBlock(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType()) As Boolean
        Dim size As Integer = geographicMapInterfaceArray.Length
        Dim basicTopViewGeographicMapCellTypeFactory_ As BasicTopViewGeographicMapCellTypeFactory = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            basicTopViewGeographicMapCellTypeFactory_ = CType(geographicMapInterfaceArray(index).getGeographicMapCellTypeFactory(), BasicTopViewGeographicMapCellTypeFactory)
            If basicTopViewGeographicMapCellTypeFactory_.f_BLOCK_CELL_TYPE.isType(geographicMapCellTypeArray(index)) Then
                Return True
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return False
        End Function
    End Class

End Namespace

