' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2003 AllBinary 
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

    Public Class PathAnimation
        Inherits Animation
        Public f_logUtil As LogUtil
        Public f_linePathAnimation As LinePathAnimation
        Public f_pathFindingLayer As PathFindingLayerInterface
        Public f_allBinaryGameLayerManagerP As AllBinaryGameLayerManager
        Public f_startColor As BasicColor
        Public f_middleColor As BasicColor
        Public f_endColor As BasicColor

        Private Sub jfields_PathAnimation()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_allBinaryGameLayerManagerP = AllBinaryGameLayerManager.getNullInstance()
            Me.f_startColor = BasicColorFactory.getInstance().f_RED
            Me.f_middleColor = BasicColorFactory.getInstance().f_BLUE
            Me.f_endColor = BasicColorFactory.getInstance().f_GREEN
        End Sub
    

        Public Sub New(ByVal pathFindingLayer As PathFindingLayerInterface, ByVal linePathAnimation_ As LinePathAnimation)
            Me.jfields_PathAnimation()
        Me.f_pathFindingLayer = pathFindingLayer
        Me.f_linePathAnimation = linePathAnimation_
        End Sub
    

        Public Overridable Overloads Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager)
        Me.f_allBinaryGameLayerManagerP = allBinaryGameLayerManager_
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Try
            Dim waypointBehaviorBase_ As WaypointBehaviorBase = Me.f_pathFindingLayer.getWaypointBehavior()
            If waypointBehaviorBase_ IsNot Nothing Then
                Dim geographicMapCellHistory_ As GeographicMapCellHistory = waypointBehaviorBase_.getCurrentGeographicMapCellHistory()
                Dim list As BasicArrayList = geographicMapCellHistory_.getTracked()
                Dim size As Integer = list.size()
                If size > 0 Then
                    Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(Me.f_allBinaryGameLayerManagerP, GeographicMapCompositeInterface)
                    Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
                    Dim tiledLayer As AllBinaryTiledLayer = geographicMapInterface_.getAllBinaryTiledLayer()
                    Dim geographicMapCellPosition_ As GeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
                    Dim nextPoint As GPoint = Nothing
                    Dim point As GPoint = Nothing
                    Dim start As Integer = size - 2
                    If True Then
                    Dim index As Integer = 0
                    Do While index < (size - 1)
                        If index = start Then
                            Me.setBasicColorP(Me.f_startColor)
                            Me.f_basicSetColorUtil.setBasicColorP3(graphics_, Me.getBasicColorP(), Me.getColor())
                        ElseIf geographicMapCellHistory_.isVisited(geographicMapCellPosition_) Then
                            Me.setBasicColorP(Me.f_endColor)
                            Me.f_basicSetColorUtil.setBasicColorP3(graphics_, Me.getBasicColorP(), Me.getColor())
                        Else
                            Me.setBasicColorP(Me.f_middleColor)
                            Me.f_basicSetColorUtil.setBasicColorP3(graphics_, Me.getBasicColorP(), Me.getColor())
                        End If
                        geographicMapCellPosition_ = CType(list.[get](index), GeographicMapCellPosition)
                        point = geographicMapCellPosition_.getMidPoint()
                        geographicMapCellPosition_ = CType(list.[get](index + 1), GeographicMapCellPosition)
                        nextPoint = geographicMapCellPosition_.getMidPoint()
                        Me.f_linePathAnimation.paint(graphics_, point, nextPoint, tiledLayer)
                    jcontinue1:
                        index += 1
                    Loop
                    End If
                    jbreak1:
                End If
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.putF("Cleared Target", Me, CanvasStrings.getInstance().f_PAINT)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

