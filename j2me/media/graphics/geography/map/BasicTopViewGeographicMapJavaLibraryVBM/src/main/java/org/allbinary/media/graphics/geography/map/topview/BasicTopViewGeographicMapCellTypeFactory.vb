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

    Public Class BasicTopViewGeographicMapCellTypeFactory
        Inherits GeographicMapCellTypeFactory
        Public f_BLOCK_CELL_TYPE As BasicTopViewGeographicMapCellType
        Public f_OFF_MAP_CELL_TYPE As BasicTopViewGeographicMapCellType
        Public f_FLOOR_CELL_TYPE As BasicTopViewGeographicMapCellType
        Public f_DOOR_CELL_TYPE As BasicTopViewGeographicMapCellType
        Public f_STAIRS_UP_CELL_TYPE As BasicTopViewGeographicMapCellType
        Public f_STAIRS_DOWN_CELL_TYPE As BasicTopViewGeographicMapCellType
        Public f_OTHER_CELL_TYPE As BasicTopViewGeographicMapCellType
        Public f_maxTileId As Integer
    

        Public Sub New(ByVal tileTypeToTileIdsMap As ABHashtable, ByVal maxTileId As Integer)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Me.f_logUtil.putF(commonStrings_.f_START, Me, commonStrings_.f_CONSTRUCTOR)
        Me.f_maxTileId = maxTileId
        Dim basicTopViewGeographicMapStrings_ As BasicTopViewGeographicMapStrings = BasicTopViewGeographicMapStrings.getInstance()
        Dim geographicMapCellTypeFactory_ As GeographicMapCellTypeFactory = GeographicMapCellTypeFactory.getInstance()
        Dim geographicMapCellTypeArray As GeographicMapCellType() = geographicMapCellTypeFactory_.getGeographicMapCellTypeArray()
        Dim type As Integer = 0
        If geographicMapCellTypeArray(type) Is Nothing Then
            JR.ignore(New RaceTrackGeographicMapCellType(CommonStrings.getInstance().f_UNKNOWN, type, 999, 0))
        Else
        End If
        Dim BLOCK_CELL_TYPE As BasicTopViewGeographicMapCellType = BasicTopViewGeographicMapCellType.createType(basicTopViewGeographicMapStrings_.f_DEFAULT, 1, 1)
        Dim OFF_MAP_CELL_TYPE As BasicTopViewGeographicMapCellType = BLOCK_CELL_TYPE
        Dim FLOOR_CELL_TYPE As BasicTopViewGeographicMapCellType = BLOCK_CELL_TYPE
        Dim DOOR_CELL_TYPE As BasicTopViewGeographicMapCellType = BLOCK_CELL_TYPE
        Dim STAIRS_UP_CELL_TYPE As BasicTopViewGeographicMapCellType = BLOCK_CELL_TYPE
        Dim STAIRS_DOWN_CELL_TYPE As BasicTopViewGeographicMapCellType = BLOCK_CELL_TYPE
        Dim OTHER_CELL_TYPE As BasicTopViewGeographicMapCellType = BLOCK_CELL_TYPE
        Dim keyArray As Object() = HashtableUtil.getInstance().getKeysAsArray(tileTypeToTileIdsMap)
        Dim size As Integer = keyArray.Length
        Dim idsWithTypeList As BasicArrayList = Nothing
        Dim key As String = Nothing
        Dim basicPlatormGeographicMapCellType As BasicTopViewGeographicMapCellType = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            key = CType(keyArray(index), String)
            idsWithTypeList = CType(tileTypeToTileIdsMap.[get](key), BasicArrayList)
            If JString.equals(key, basicTopViewGeographicMapStrings_.f_WALL) Then
                basicPlatormGeographicMapCellType = New BasicTopViewGeographicMapCellType(basicTopViewGeographicMapStrings_.f_WALL, idsWithTypeList, 1000)
                BLOCK_CELL_TYPE = basicPlatormGeographicMapCellType
            ElseIf JString.equals(key, basicTopViewGeographicMapStrings_.f_OFF_MAP) Then
                basicPlatormGeographicMapCellType = New BasicTopViewGeographicMapCellType(basicTopViewGeographicMapStrings_.f_OFF_MAP, idsWithTypeList, 1001)
                OFF_MAP_CELL_TYPE = basicPlatormGeographicMapCellType
            ElseIf JString.equals(key, basicTopViewGeographicMapStrings_.f_FLOOR) Then
                basicPlatormGeographicMapCellType = New BasicTopViewGeographicMapCellType(basicTopViewGeographicMapStrings_.f_FLOOR, idsWithTypeList, 1)
                FLOOR_CELL_TYPE = basicPlatormGeographicMapCellType
            ElseIf JString.equals(key, basicTopViewGeographicMapStrings_.f_DOOR) Then
                basicPlatormGeographicMapCellType = New BasicTopViewGeographicMapCellType(basicTopViewGeographicMapStrings_.f_DOOR, idsWithTypeList, 1)
                DOOR_CELL_TYPE = basicPlatormGeographicMapCellType
            ElseIf JString.equals(key, basicTopViewGeographicMapStrings_.f_STAIRS_UP) Then
                basicPlatormGeographicMapCellType = New BasicTopViewGeographicMapCellType(basicTopViewGeographicMapStrings_.f_STAIRS_UP, idsWithTypeList, 1)
                STAIRS_UP_CELL_TYPE = basicPlatormGeographicMapCellType
            ElseIf JString.equals(key, basicTopViewGeographicMapStrings_.f_STAIRS_DOWN) Then
                basicPlatormGeographicMapCellType = New BasicTopViewGeographicMapCellType(basicTopViewGeographicMapStrings_.f_STAIRS_DOWN, idsWithTypeList, 1)
                STAIRS_DOWN_CELL_TYPE = basicPlatormGeographicMapCellType
            ElseIf JString.equals(key, basicTopViewGeographicMapStrings_.f_OTHER) Then
                basicPlatormGeographicMapCellType = New BasicTopViewGeographicMapCellType(basicTopViewGeographicMapStrings_.f_OTHER, idsWithTypeList, 1)
                OTHER_CELL_TYPE = basicPlatormGeographicMapCellType
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_BLOCK_CELL_TYPE = BLOCK_CELL_TYPE
        Me.f_OFF_MAP_CELL_TYPE = OFF_MAP_CELL_TYPE
        Me.f_FLOOR_CELL_TYPE = FLOOR_CELL_TYPE
        Me.f_DOOR_CELL_TYPE = DOOR_CELL_TYPE
        Me.f_STAIRS_UP_CELL_TYPE = STAIRS_UP_CELL_TYPE
        Me.f_STAIRS_DOWN_CELL_TYPE = STAIRS_DOWN_CELL_TYPE
        Me.f_OTHER_CELL_TYPE = OTHER_CELL_TYPE
        type = Me.f_maxTileId - 1
        If geographicMapCellTypeArray(type) Is Nothing Then
            JR.ignore(New RaceTrackGeographicMapCellType(commonStrings_.f_START, type, 1, 0))
        Else
        End If
        type = Me.f_maxTileId - 2
        If geographicMapCellTypeArray(type) Is Nothing Then
            JR.ignore(New RaceTrackGeographicMapCellType(commonStrings_.f_START, type, 1, 0))
        Else
        End If
        End Sub
    

        Public Overloads Overrides Function getStartType() As Integer
        Return Me.f_maxTileId - 1
        End Function
    

        Public Overloads Overrides Function getEndType() As Integer
        Return Me.f_maxTileId - 2
        End Function
    

        Public Overloads Overrides Function getEmptyType() As Integer
        Return Me.f_FLOOR_CELL_TYPE.getTypes()(0)
        End Function
    

        Public Overloads Overrides Function isPath(ByVal cellType As GeographicMapCellType) As Boolean
        If Me.f_FLOOR_CELL_TYPE.isType(cellType) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append("key: WALL/BLOCK_CELL_TYPE: ").append(JR.toString(Me.f_BLOCK_CELL_TYPE)).append("key: FLOOR_CELL_TYPE: ").append(JR.toString(Me.f_FLOOR_CELL_TYPE)).append("key: OTHER_CELL_TYPE: ").append(JR.toString(Me.f_OTHER_CELL_TYPE)).append("key: OFF_MAP_CELL_TYPE: ").append(JR.toString(Me.f_OFF_MAP_CELL_TYPE)).append("key: DOOR_CELL_TYPE: ").append(JR.toString(Me.f_DOOR_CELL_TYPE)).append("key: STAIRS_DOWN_CELL_TYPE: ").append(JR.toString(Me.f_STAIRS_DOWN_CELL_TYPE)).append("key: STAIRS_UP_CELL_TYPE: ").append(JR.toString(Me.f_STAIRS_UP_CELL_TYPE)))
        End Function
    End Class

End Namespace

