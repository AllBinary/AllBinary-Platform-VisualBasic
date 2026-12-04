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

    Public Class RaceTrackDropCellPositionGenerator
        Inherits BaseDropCellPositionGenerator
        Public f_list As BasicArrayList
        Public f_timeDelayHelper As TimeDelayHelper
        Public f_STRAIGHTAWAY As Integer
        Public f_raceTrackGeographicMap As RaceTrackGeographicMapInterface
        Public f_raceTrackGeographicMapCellTypeFactory As GeographicMapCellTypeFactory
        Public f_basicArrayListUtil As BasicArrayListUtil

        Private Sub jfields_RaceTrackDropCellPositionGenerator()
            Me.f_list = New BasicArrayListD()
            Me.f_STRAIGHTAWAY = 4
            Me.f_raceTrackGeographicMap = NullRaceTrackGeographicMap.f_NULL_RACE_TRACK_GEOGRAPHIC_MAP
            Me.f_raceTrackGeographicMapCellTypeFactory = GeographicMapCellTypeFactory.getInstance()
            Me.f_basicArrayListUtil = BasicArrayListUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_RaceTrackDropCellPositionGenerator()
        Me.f_timeDelayHelper = New TimeDelayHelper(10000)
        End Sub
    

        Public Overloads Sub init()
        Me.f_list.clear()
        End Sub
    

        Public Overloads Overrides Function isDropAllowedAt(ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As Boolean
        Dim raceTrackGeographicMapCellType_ As RaceTrackGeographicMapCellType = CType(Me.f_raceTrackGeographicMap.getCellTypeAt(geographicMapCellPosition_), RaceTrackGeographicMapCellType)
        Dim raceTrackGeographicMapCellTypeFactory_ As RaceTrackGeographicMapCellTypeFactory = CType(Me.f_raceTrackGeographicMapCellTypeFactory, RaceTrackGeographicMapCellTypeFactory)
        If (JR.same(raceTrackGeographicMapCellType_, raceTrackGeographicMapCellTypeFactory_.f_HORIZONTAL_STRAIGHT_ROAD_CELL_TYPE)) OrElse (JR.same(raceTrackGeographicMapCellType_, raceTrackGeographicMapCellTypeFactory_.f_VERTICAL_STRAIGHT_ROAD_CELL_TYPE)) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overloads Overrides Sub update(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager, ByVal geographicMapInterface_ As BasicGeographicMap)
        Me.init()
        Dim baseRaceTrackGeographicMap_ As BaseRaceTrackGeographicMap = CType(geographicMapInterface_, BaseRaceTrackGeographicMap)
        Me.f_raceTrackGeographicMap = baseRaceTrackGeographicMap_
        Me.f_raceTrackGeographicMapCellTypeFactory = CType(baseRaceTrackGeographicMap_.getGeographicMapCellTypeFactory(), RaceTrackGeographicMapCellTypeFactory)
        Dim roadGeographicMapCellHistory As GeographicMapCellHistory = RaceTrackRoadsGeographicMapCellHistoryFactory.getInstance()
        Dim trackedList As BasicArrayList = roadGeographicMapCellHistory.getTracked()
        Dim geographicMapCellPosition_ As GeographicMapCellPosition = Nothing
        Dim lastIndex As Integer = trackedList.size() - 1
        Dim total As Integer = 0
        Dim ahead As Integer = 0
        If True Then
        Dim index As Integer = lastIndex
        Do While index > 0
            geographicMapCellPosition_ = CType(trackedList.[get](index), GeographicMapCellPosition)
            total = 0
            ahead = index
            Do While Me.isDropAllowedAt(CType(trackedList.[get](ahead), GeographicMapCellPosition))
                total += 1
                If total > Me.f_STRAIGHTAWAY Then
                    Me.f_list.add(geographicMapCellPosition_)
                    GoTo jbreak2
                End If
                ahead += 1
                If ahead > lastIndex Then
                    GoTo jbreak2
                End If
            jcontinue2:
            Loop
            jbreak2:
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        Dim size As Integer = Me.f_list.size()
        If True Then
        Dim index As Integer = size - 1
        Do While index >= 0
            Me.drop(allBinaryGameLayerManager_, index)
        jcontinue3:
            index -= 1
        Loop
        End If
        jbreak3:
        End Sub
    

        Public Overloads Overrides Sub processTick(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        If Me.f_timeDelayHelper.isTime(GameTickTimeDelayHelperFactory.getInstance().f_startTime) Then
            Dim index As Integer = Me.f_basicArrayListUtil.getRandomIndex(Me.f_list)
            Me.drop(allBinaryLayerManager_, index)
        End If
        End Sub
    

        Public Overridable Overloads Sub drop(ByVal allBinaryLayerManager_ As AllBinaryLayerManager, ByVal index As Integer)
        Throw JR.toThrow(New JException(CommonStrings.getInstance().f_NOT_IMPLEMENTED))
        End Sub
    End Class

End Namespace

