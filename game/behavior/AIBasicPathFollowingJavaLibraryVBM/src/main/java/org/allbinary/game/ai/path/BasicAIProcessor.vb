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

    Public Class BasicAIProcessor
        Public f_name As String
        Public f_geographicMapCellHistory As GeographicMapCellHistory
        Public f_geographicMapCellPositionBasicArrayList As BasicArrayList
        Public f_geographicMapCellPathHistoryInfo As GeographicMapCellPathHistoryInfo
        Public f_basicAI As BasicDirectionAIHelper
        Public f_geographicMapDirectionUtil As GeographicMapDirectionUtil

        Private Sub jfields_BasicAIProcessor()
            Me.f_geographicMapDirectionUtil = GeographicMapDirectionUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal name As String, ByVal geographicMapCellHistory_ As GeographicMapCellHistory, ByVal geographicMapCellPathHistoryInfo_ As GeographicMapCellPathHistoryInfo, ByVal chosenPathList As BasicArrayList, ByVal angleInfo_ As AngleInfo, ByVal seed As Integer)
            Me.jfields_BasicAIProcessor()
        Me.f_name = name
        Me.f_geographicMapCellHistory = geographicMapCellHistory_
        Me.f_geographicMapCellPositionBasicArrayList = chosenPathList
        Me.f_geographicMapCellPathHistoryInfo = geographicMapCellPathHistoryInfo_
        Me.setName(name)
        Me.setNewPath(geographicMapCellHistory_, chosenPathList)
        Me.f_basicAI = New BasicDirectionAIHelper(Me.getName(), angleInfo_)
        End Sub
    

        Public Overloads Sub setNewPath(ByVal geographicMapCellHistory_ As GeographicMapCellHistory, ByVal chosenPathList As BasicArrayList)
        Me.setGeographicMapCellHistory(geographicMapCellHistory_)
        Me.f_geographicMapCellPositionBasicArrayList = chosenPathList
        Me.init()
        End Sub
    

        Public Overridable Overloads Sub init()
        Me.f_geographicMapCellPathHistoryInfo = New GeographicMapCellPathHistoryInfo()
        Me.f_geographicMapCellPathHistoryInfo.setPreviousOnPathGeographicMapCellPosition(CType(Me.f_geographicMapCellPositionBasicArrayList.[get](Me.f_geographicMapCellPositionBasicArrayList.size() - 1), GeographicMapCellPosition))
        Me.f_geographicMapCellPathHistoryInfo.setNextOnPathGeographicMapCellPosition(CType(Me.f_geographicMapCellPositionBasicArrayList.[get](Me.f_geographicMapCellPositionBasicArrayList.size() - 1), GeographicMapCellPosition))
        Me.update()
        End Sub
    

        Public Overloads Function goTowardNextChosenOnPathPosition(ByVal currentGeographicMapCellPosition As GeographicMapCellPosition) As Integer
        Dim keyDirection As Integer = -1
        Dim goToGeographicMapCellPosition As GeographicMapCellPosition = Me.f_geographicMapCellPathHistoryInfo.getNextChosenOnPathGeographicMapCellPosition()
        Dim geographicMapDirectionData As Direction = Me.f_geographicMapDirectionUtil.getDirectionFromCellPositionToAdjacentCellPosition(currentGeographicMapCellPosition, goToGeographicMapCellPosition)
        If JR.same(geographicMapDirectionData, DirectionFactory.getInstance().f_NOT_BORDERED_WITH) Then
            geographicMapDirectionData = Me.f_geographicMapDirectionUtil.getDirectionFromCellPositionToCellPosition(currentGeographicMapCellPosition, goToGeographicMapCellPosition)
        End If
        keyDirection = Me.f_basicAI.getAIKeyPressedFromDirection(geographicMapDirectionData)
        Return keyDirection
        End Function
    

        Public Overloads Sub update()
        Me.f_geographicMapCellPathHistoryInfo.setNextUnvisitedOnPathGeographicMapCellPosition(Me.getGeographicMapCellHistory().getFirstUnvisited())
        Me.f_geographicMapCellPathHistoryInfo.setNextChosenOnPathGeographicMapCellPosition(Me.f_geographicMapCellPathHistoryInfo.getNextUnvisitedOnPathGeographicMapCellPosition())
        End Sub
    

        Public Overridable Overloads Function processAI(ByVal myManager As AllBinaryLayerManager, ByVal currentGeographicMapCellPosition As GeographicMapCellPosition) As Integer
        Dim keyDirection As Integer = -1
        If Me.f_geographicMapCellPositionBasicArrayList.contains(currentGeographicMapCellPosition) Then
            Me.update()
            keyDirection = Me.goTowardNextChosenOnPathPosition(currentGeographicMapCellPosition)
            Me.f_geographicMapCellPathHistoryInfo.setPreviousOnPathGeographicMapCellPosition(currentGeographicMapCellPosition)
        Else
            keyDirection = Me.goTowardNextChosenOnPathPosition(currentGeographicMapCellPosition)
        End If
        Return keyDirection
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overridable Overloads Function getGeographicMapCellPathHistoryInfo() As GeographicMapCellPathHistoryInfo
        Return Me.f_geographicMapCellPathHistoryInfo
        End Function
    

        Public Overridable Overloads Sub setGeographicMapCellPathHistoryInfo(ByVal geographicMapCellPathHistoryInfo_ As GeographicMapCellPathHistoryInfo)
        Me.f_geographicMapCellPathHistoryInfo = geographicMapCellPathHistoryInfo_
        End Sub
    

        Public Overridable Overloads Function getGeographicMapCellHistory() As GeographicMapCellHistory
        Return Me.f_geographicMapCellHistory
        End Function
    

        Public Overridable Overloads Sub setGeographicMapCellHistory(ByVal geographicMapCellHistory_ As GeographicMapCellHistory)
        Me.f_geographicMapCellHistory = geographicMapCellHistory_
        End Sub
    End Class

End Namespace

