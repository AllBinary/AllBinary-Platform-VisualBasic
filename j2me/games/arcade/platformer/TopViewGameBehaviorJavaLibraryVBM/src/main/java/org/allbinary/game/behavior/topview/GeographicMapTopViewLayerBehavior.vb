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

    Public Class GeographicMapTopViewLayerBehavior
        Inherits TopViewGameLayerBehavior
    

        Public Sub New(ByVal maxGravityActionIndex As Integer)
            MyBase.New(maxGravityActionIndex)
        
        End Sub
    

        Public Overridable Overloads Function getGeographicMapCellPositionIfNotSolidBlockOrOffMapLocation(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal velocityProperties_ As VelocityProperties, ByVal layer_ As AllBinaryLayer, ByVal x As Integer, ByVal y As Integer) As GeographicMapCellPosition
        Return SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
        End Function
    

        Public Overridable Overloads Function getGeographicMapCellPositionIfNotSolidBlockOrOffMap(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal geographicMapCellPosition_ As GeographicMapCellPosition, ByVal velocityProperties_ As VelocityProperties, ByVal layer_ As AllBinaryLayer) As GeographicMapCellPosition
        Return SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
        End Function
    

        Public Overridable Overloads Function getGeographicMapCellPositionFromListIfNotSolidBlockOrOffMap(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal geographicMapCellPositionList As BasicArrayList, ByVal velocityProperties_ As VelocityProperties, ByVal layer_ As AllBinaryLayer) As GeographicMapCellPosition
        Return SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
        End Function
    

        Public Overridable Overloads Sub gravity(ByVal velocityProperties_ As VelocityProperties, ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal geographicMapCellPosition_ As GeographicMapCellPosition)
        End Sub
    

        Public Overridable Overloads Sub left(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal velocityProperties_ As VelocityProperties, ByVal layer_ As AllBinaryLayer)
        End Sub
    

        Public Overridable Overloads Function move(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal velocityProperties_ As VelocityProperties, ByVal layer_ As AllBinaryLayer, ByVal x As Integer, ByVal y As Integer) As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub moveAndLand(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal geographicMapCellPosition_ As GeographicMapCellPosition, ByVal velocityProperties_ As VelocityProperties, ByVal layer_ As AllBinaryLayer, ByVal x As Integer, ByVal y As Integer)
        End Sub
    

        Public Overridable Overloads Sub right(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal velocityProperties_ As VelocityProperties, ByVal layer_ As AllBinaryLayer)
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
    

        Public Overridable Overloads Function isOffMap(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType()) As Boolean
        Dim size As Integer = geographicMapInterfaceArray.Length
        Dim basicTopViewGeographicMapCellTypeFactory_ As BasicTopViewGeographicMapCellTypeFactory = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            basicTopViewGeographicMapCellTypeFactory_ = CType(geographicMapInterfaceArray(index).getGeographicMapCellTypeFactory(), BasicTopViewGeographicMapCellTypeFactory)
            If basicTopViewGeographicMapCellTypeFactory_.f_OFF_MAP_CELL_TYPE.isType(geographicMapCellTypeArray(index)) Then
                Return True
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return False
        End Function
    End Class

End Namespace

