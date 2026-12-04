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

    Public Class BasicPlatormGeographicMapCellTypeFactory
        Inherits GeographicMapCellTypeFactory
        Public f_enumerationUtil As EnumerationUtil
        Public f_BLOCK_CELL_TYPE As BasicPlatormGeographicMapCellType
        Public f_JUMP_THRU_CELL_TYPE As BasicPlatormGeographicMapCellType
        Public f_LADDER_CELL_TYPE As BasicPlatormGeographicMapCellType
        Public f_maxTileId As Integer

        Private Sub jfields_BasicPlatormGeographicMapCellTypeFactory()
            Me.f_enumerationUtil = EnumerationUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal tileTypeToTileIdsMap As ABHashtable, ByVal maxTileId As Integer)
            Me.jfields_BasicPlatormGeographicMapCellTypeFactory()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Me.f_logUtil.putF(commonStrings_.f_START, Me, commonStrings_.f_INIT)
        Me.f_maxTileId = maxTileId
        JR.ignore(New GeographicMapCellType(0, 0))
        Dim BLOCK_CELL_TYPE As BasicPlatormGeographicMapCellType = BasicPlatormGeographicMapCellType.createType(1)
        Dim JUMP_THRU_CELL_TYPE As BasicPlatormGeographicMapCellType = BLOCK_CELL_TYPE
        Dim LADDER_CELL_TYPE As BasicPlatormGeographicMapCellType = BLOCK_CELL_TYPE
        Dim PLATFORM As String = "Platform"
        Dim JUMP_TRHU As String = "JumpThru"
        Dim LADDER As String = "Ladder"
        Dim enumeration_ As Enumeration = tileTypeToTileIdsMap.keys()
        Dim idsWithTypeList As BasicArrayList = Nothing
        Dim key As String = Nothing
        Dim basicPlatormGeographicMapCellType_ As BasicPlatormGeographicMapCellType = Nothing
        Do While Me.f_enumerationUtil.hasMoreElements(enumeration_)
            key = CType(Me.f_enumerationUtil.nextElement(enumeration_), String)
            Me.f_logUtil.putF(key, Me, commonStrings_.f_INIT)
            idsWithTypeList = CType(tileTypeToTileIdsMap.[get](key), BasicArrayList)
            basicPlatormGeographicMapCellType_ = New BasicPlatormGeographicMapCellType(idsWithTypeList)
            If JString.equals(key, PLATFORM) Then
                BLOCK_CELL_TYPE = basicPlatormGeographicMapCellType_
            End If
            If JString.equals(key, JUMP_TRHU) Then
                JUMP_THRU_CELL_TYPE = basicPlatormGeographicMapCellType_
            End If
            If JString.equals(key, LADDER) Then
                LADDER_CELL_TYPE = basicPlatormGeographicMapCellType_
            End If
        jcontinue1:
        Loop
        jbreak1:
        Me.f_BLOCK_CELL_TYPE = BLOCK_CELL_TYPE
        Me.f_JUMP_THRU_CELL_TYPE = JUMP_THRU_CELL_TYPE
        Me.f_LADDER_CELL_TYPE = LADDER_CELL_TYPE
        JR.ignore(New GeographicMapCellType(Me.f_maxTileId - 1, 0))
        JR.ignore(New GeographicMapCellType(Me.f_maxTileId - 2, 0))
        End Sub
    

        Public Overloads Overrides Function getStartType() As Integer
        Return Me.f_maxTileId - 1
        End Function
    

        Public Overloads Overrides Function getEndType() As Integer
        Return Me.f_maxTileId - 2
        End Function
    

        Public Overloads Overrides Function getEmptyType() As Integer
        Return 0
        End Function
    

        Public Overloads Overrides Function isPath(ByVal cellType As GeographicMapCellType) As Boolean
        If cellType.[getType]() = 0 Then
            Return True
        End If
        Return False
        End Function
    End Class

End Namespace

