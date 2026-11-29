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

    Public Class RaceTrackAdjacentDropCellPositionGenerator
        Inherits RaceTrackDropCellPositionGenerator
        Public f_layerCoveringCellPositionsUtil As LayerCoveringCellPositionsUtil
        Public f_groupCommonFactory As GroupCommonFactory
        Public f_surroundingCellPositions As GeographicMapCellPosition()
        Public f_hashtable As ABHashtable
        Public f_geographicMapDirectionUtil As GeographicMapDirectionUtil
        Public Shared f_SINGLETON As RaceTrackAdjacentDropCellPositionGenerator

        Shared Sub New()
            RaceTrackAdjacentDropCellPositionGenerator.f_SINGLETON = New RaceTrackAdjacentDropCellPositionGenerator()
        End Sub

        Private Sub jfields_RaceTrackAdjacentDropCellPositionGenerator()
            Me.f_layerCoveringCellPositionsUtil = LayerCoveringCellPositionsUtil.getInstance()
            Me.f_groupCommonFactory = GroupCommonFactory.getInstance()
            Me.f_surroundingCellPositions = New GeographicMapCellPosition((4) - 1) {}
            Me.f_hashtable = StdUtil.getInstance().createHashtable()
            Me.f_geographicMapDirectionUtil = GeographicMapDirectionUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As DropCellPositionGeneratorInterface
        Return RaceTrackAdjacentDropCellPositionGenerator.f_SINGLETON
        End Function
    

        Public Sub New()
            Me.jfields_RaceTrackAdjacentDropCellPositionGenerator()
        End Sub
    

        Public Overloads Function getFirstNonRoadAdjacentCellPosition(ByVal column As Integer, ByVal row As Integer) As GeographicMapCellPosition
        Dim nonRoadGeographicMapCellPosition As GeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
        Dim geographicMapCellPositionFactory As BasicGeographicMapCellPositionFactory = Me.f_raceTrackGeographicMap.getGeographicMapCellPositionFactory()
        Me.f_surroundingCellPositions(0) = geographicMapCellPositionFactory.getAt(column, row - 1)
        Me.f_surroundingCellPositions(1) = geographicMapCellPositionFactory.getAt(column, row + 1)
        Me.f_surroundingCellPositions(2) = geographicMapCellPositionFactory.getAt(column - 1, row)
        Me.f_surroundingCellPositions(3) = geographicMapCellPositionFactory.getAt(column + 1, row)
        Dim baseRaceTrackGeographicMap As BaseRaceTrackGeographicMap = CType(Me.f_raceTrackGeographicMap, BaseRaceTrackGeographicMap)
        Dim raceTrackGeographicMapCellTypeFactory As RaceTrackGeographicMapCellTypeFactory = CType(baseRaceTrackGeographicMap.getGeographicMapCellTypeFactory(), RaceTrackGeographicMapCellTypeFactory)
        Dim geographicMapCellPosition As GeographicMapCellPosition = Nothing
        Dim raceTrackGeographicMapCellType As RaceTrackGeographicMapCellType = Nothing
        If True Then
        Dim index As Integer = Me.f_surroundingCellPositions.Length
        Do While (JR.preDec(index)) >= 0
            geographicMapCellPosition = Me.f_surroundingCellPositions(index)
            raceTrackGeographicMapCellType = CType(Me.f_raceTrackGeographicMap.getCellTypeAt(geographicMapCellPosition), RaceTrackGeographicMapCellType)
            If Not (raceTrackGeographicMapCellTypeFactory.isPath(raceTrackGeographicMapCellType)) Then
                nonRoadGeographicMapCellPosition = geographicMapCellPosition
                GoTo jbreak1
            End If
        jcontinue1:
        Loop
        End If
        jbreak1:
        Return nonRoadGeographicMapCellPosition
        End Function
    

        Public Overloads Overrides Sub update(ByVal allBinaryGameLayerManager As AllBinaryGameLayerManager, ByVal geographicMapInterface As BasicGeographicMap)
        Me.f_hashtable.put(AllBinaryGameLayerManager.f_ID, allBinaryGameLayerManager)
        MyBase.update(allBinaryGameLayerManager, geographicMapInterface)
        End Sub
    

        Public Overloads Overrides Sub drop(ByVal allBinaryLayerManager As AllBinaryLayerManager, ByVal index As Integer)
        Dim geographicMapCellPosition As GeographicMapCellPosition = CType(Me.f_list.[get](index), GeographicMapCellPosition)
        Dim randomGeographicMapCellPosition As GeographicMapCellPosition = Me.getFirstNonRoadAdjacentCellPosition(geographicMapCellPosition.getColumn(), geographicMapCellPosition.getRow())
        If randomGeographicMapCellPosition Is Nothing Then
            Return
        End If
        Dim dropCellPositionHistory As DropCellPositionHistory = DropCellPositionHistory.getInstance()
        If Not (dropCellPositionHistory.isCellPositionWithDrop(geographicMapCellPosition)) Then
            Dim direction As Direction = Me.f_geographicMapDirectionUtil.getDirectionFromCellPositionToAdjacentCellPosition(randomGeographicMapCellPosition, geographicMapCellPosition)
            Dim objectCanBeNull As Object = Me.f_hashtable.[get](Me.f_groupCommonFactory.f_ID)
            If objectCanBeNull IsNot Nothing Then
            Else
                Me.f_hashtable.put(Me.f_groupCommonFactory.f_ID, BasicGroupFactory.getInstance().f_NONE_ARRAY)
            End If
            Me.f_hashtable.put(DirectionFactory.getInstance().f_NAME, direction)
            Dim point As GPoint = randomGeographicMapCellPosition.getPoint()
            Dim x As Integer = point.getX()
            Dim y As Integer = point.getY()
            Dim z As Integer = point.getZ()
            Dim layerInterface As AllBinaryLayer = RaceTrackAdjacentDropLayerFactory.getInstance().getRandomInstance().getNextInstance(Me.f_hashtable, x, y, z)
            Dim baseRaceTrackGeographicMap As BaseRaceTrackGeographicMap = CType(Me.f_raceTrackGeographicMap, BaseRaceTrackGeographicMap)
            Dim list As BasicArrayList = Me.f_layerCoveringCellPositionsUtil.getAll(baseRaceTrackGeographicMap, randomGeographicMapCellPosition, layerInterface, New BasicArrayListD())
            If dropCellPositionHistory.anyCellPositionWithDrop(list) Then
                Return
            End If
            Dim geographicMapCellType As GeographicMapCellType = Nothing
            If True Then
            Dim index2 As Integer = list.size()
            Do While (JR.preDec(index2)) >= 0
                geographicMapCellType = Me.f_raceTrackGeographicMap.getCellTypeAt(CType(list.[get](index2), GeographicMapCellPosition))
                If Me.f_raceTrackGeographicMapCellTypeFactory.isPath(geographicMapCellType) Then
                    Return
                End If
            jcontinue2:
            Loop
            End If
            jbreak2:
            dropCellPositionHistory.addAll(list, layerInterface)
            allBinaryLayerManager.append(layerInterface)
        End If
        End Sub
    End Class

End Namespace

