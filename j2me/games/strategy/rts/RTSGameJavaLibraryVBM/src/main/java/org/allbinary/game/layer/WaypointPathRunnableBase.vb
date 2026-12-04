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

    Public Class WaypointPathRunnableBase
        Implements RunnableInterface, PriorityRunnable
        Public f_layerDistanceUtil As LayerDistanceUtil
        Public f_pathFindingLayer As PathFindingLayerInterface
        Public f_targetPathFindingLayer As PathFindingLayerInterface
        Public f_priorityP As Integer
        Public f_runningP As Boolean

        Public Sub New()
            Me.jfields_WaypointPathRunnableBase()
        End Sub

        Private Sub jfields_WaypointPathRunnableBase()
            Me.f_layerDistanceUtil = LayerDistanceUtil.getInstance()
            Me.f_pathFindingLayer = NullPathFindingLayer.f_NULL_PATH_FINDING_LAYER
            Me.f_targetPathFindingLayer = NullPathFindingLayer.f_NULL_PATH_FINDING_LAYER
            Me.f_priorityP = JInteger.f_MAX_VALUE
        End Sub
    

        Public Overridable Overloads Function isRunning() As Boolean
        Return Me.f_runningP
        End Function
    

        Public Overridable Overloads Sub setRunning(ByVal isRunning As Boolean)
        Me.f_runningP = isRunning
        End Sub
    

        Public Overridable Overloads Sub setThread(ByVal thread_ As Thread)
        End Sub
    

        Public Overridable Overloads Sub setTargetLayer(ByVal waypointLayer As PathFindingLayerInterface)
        Me.f_targetPathFindingLayer = waypointLayer
        Me.setPriority()
        End Sub
    

        Public Overridable Overloads Sub setPriority()
        Dim pathFindingLayer As AllBinaryLayer = CType(Me.f_pathFindingLayer, AllBinaryLayer)
        Dim targetLayer As AllBinaryLayer = CType(Me.f_targetPathFindingLayer, AllBinaryLayer)
        If targetLayer IsNot Nothing Then
            Dim distance As Integer = Me.f_layerDistanceUtil.getDistance(targetLayer, pathFindingLayer)
            Dim distanceCategory As Integer = distance \ 70
            Me.f_priorityP = distanceCategory
        End If
        End Sub
    

        Public Overridable Overloads Function getTargetLayer() As PathFindingLayerInterface
        Return Me.f_targetPathFindingLayer
        End Function
    

        Public Overridable Overloads Sub setUnitLayer(ByVal unitLayer As PathFindingLayerInterface)
        Me.f_pathFindingLayer = unitLayer
        End Sub
    

        Public Overridable Overloads Function getPriority() As Integer
        Return Me.f_priorityP
        End Function
    

        Public Overridable Overloads Function isDone() As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Sub run()
        End Sub
    

        Public Overridable Overloads Sub reset()
        End Sub

        Private Function jimpl_RunnableInterface_isRunning_1() As Boolean Implements RunnableInterface.isRunning
            Return Me.isRunning()
        End Function

        Private Sub jimpl_RunnableInterface_setRunning_2(ByVal jp0 As Boolean) Implements RunnableInterface.setRunning
            Me.setRunning(jp0)
        End Sub

        Private Sub jimpl_RunnableInterface_setThread_3(ByVal jp0 As Thread) Implements RunnableInterface.setThread
            Me.setThread(jp0)
        End Sub

        Private Function jimpl_PriorityRunnable_getPriority_1() As Integer Implements PriorityRunnable.getPriority
            Return Me.getPriority()
        End Function

        Private Function jimpl_PriorityRunnable_isDone_2() As Boolean Implements PriorityRunnable.isDone
            Return Me.isDone()
        End Function

        Private Sub jimpl_PriorityRunnable_reset_3() Implements PriorityRunnable.reset
            Me.reset()
        End Sub

        Private Sub jimpl_Runnable_run_1() Implements Runnable.run
            Me.run()
        End Sub
    End Class

End Namespace

