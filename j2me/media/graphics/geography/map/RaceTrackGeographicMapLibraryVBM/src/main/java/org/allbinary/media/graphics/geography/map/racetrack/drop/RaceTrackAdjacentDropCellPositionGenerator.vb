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
        Dim baseRaceTrackGeographicMap_ As BaseRaceTrackGeographicMap = CType(Me.f_raceTrackGeographicMap, BaseRaceTrackGeographicMap)
        Dim raceTrackGeographicMapCellTypeFactory_ As RaceTrackGeographicMapCellTypeFactory = CType(baseRaceTrackGeographicMap_.getGeographicMapCellTypeFactory(), RaceTrackGeographicMapCellTypeFactory)
        Dim geographicMapCellPosition_ As GeographicMapCellPosition = Nothing
        Dim raceTrackGeographicMapCellType_ As RaceTrackGeographicMapCellType = Nothing
        If True Then
        Dim index As Integer = Me.f_surroundingCellPositions.Length
        Do While (JR.preDec(index)) >= 0
            geographicMapCellPosition_ = Me.f_surroundingCellPositions(index)
            raceTrackGeographicMapCellType_ = CType(Me.f_raceTrackGeographicMap.getCellTypeAt(geographicMapCellPosition_), RaceTrackGeographicMapCellType)
            If Not (raceTrackGeographicMapCellTypeFactory_.isPath(raceTrackGeographicMapCellType_)) Then
                nonRoadGeographicMapCellPosition = geographicMapCellPosition_
                GoTo jbreak1
            End If
        jcontinue1:
        Loop
        End If
        jbreak1:
        Return nonRoadGeographicMapCellPosition
        End Function
    

        Public Overloads Overrides Sub update(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager, ByVal geographicMapInterface_ As BasicGeographicMap)
        Me.f_hashtable.put(AllBinaryGameLayerManager.f_ID, allBinaryGameLayerManager_)
        MyBase.update(allBinaryGameLayerManager_, geographicMapInterface_)
        End Sub
    

        Public Overloads Overrides Sub drop(ByVal allBinaryLayerManager_ As AllBinaryLayerManager, ByVal index As Integer)
        Dim geographicMapCellPosition_ As GeographicMapCellPosition = CType(Me.f_list.[get](index), GeographicMapCellPosition)
        Dim randomGeographicMapCellPosition As GeographicMapCellPosition = Me.getFirstNonRoadAdjacentCellPosition(geographicMapCellPosition_.getColumn(), geographicMapCellPosition_.getRow())
        If randomGeographicMapCellPosition Is Nothing Then
            Return
        End If
        Dim dropCellPositionHistory_ As DropCellPositionHistory = DropCellPositionHistory.getInstance()
        If Not (dropCellPositionHistory_.isCellPositionWithDrop(geographicMapCellPosition_)) Then
            Dim direction_ As Direction = Me.f_geographicMapDirectionUtil.getDirectionFromCellPositionToAdjacentCellPosition(randomGeographicMapCellPosition, geographicMapCellPosition_)
            Dim objectCanBeNull As Object = Me.f_hashtable.[get](Me.f_groupCommonFactory.f_ID)
            If objectCanBeNull IsNot Nothing Then
            Else
                Me.f_hashtable.put(Me.f_groupCommonFactory.f_ID, BasicGroupFactory.getInstance().f_NONE_ARRAY)
            End If
            Me.f_hashtable.put(DirectionFactory.getInstance().f_NAME, direction_)
            Dim point As GPoint = randomGeographicMapCellPosition.getPoint()
            Dim x As Integer = point.getX()
            Dim y As Integer = point.getY()
            Dim z As Integer = point.getZ()
            Dim layerInterface_ As AllBinaryLayer = RaceTrackAdjacentDropLayerFactory.getInstance().getRandomInstance().getNextInstance(Me.f_hashtable, x, y, z)
            Dim baseRaceTrackGeographicMap_ As BaseRaceTrackGeographicMap = CType(Me.f_raceTrackGeographicMap, BaseRaceTrackGeographicMap)
            Dim list As BasicArrayList = Me.f_layerCoveringCellPositionsUtil.getAll(baseRaceTrackGeographicMap_, randomGeographicMapCellPosition, layerInterface_, New BasicArrayListD())
            If dropCellPositionHistory_.anyCellPositionWithDrop(list) Then
                Return
            End If
            Dim geographicMapCellType_ As GeographicMapCellType = Nothing
            If True Then
            Dim index2 As Integer = list.size()
            Do While (JR.preDec(index2)) >= 0
                geographicMapCellType_ = Me.f_raceTrackGeographicMap.getCellTypeAt(CType(list.[get](index2), GeographicMapCellPosition))
                If Me.f_raceTrackGeographicMapCellTypeFactory.isPath(geographicMapCellType_) Then
                    Return
                End If
            jcontinue2:
            Loop
            End If
            jbreak2:
            dropCellPositionHistory_.addAll(list, layerInterface_)
            allBinaryLayerManager_.append(layerInterface_)
        End If
        End Sub
    End Class

End Namespace

