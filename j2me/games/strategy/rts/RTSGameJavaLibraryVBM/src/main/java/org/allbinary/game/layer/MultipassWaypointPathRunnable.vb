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

    Public Class MultipassWaypointPathRunnable
        Inherits WaypointPathRunnableBase
        Public f_logUtil As LogUtil
        Public f_basicArrayListUtil As BasicArrayListUtil
        Public f_multipassState As MultipassState
        Public f_done As Boolean
        Public f_list As BasicArrayList
        Public f_pathFindingInfo As Object
        Public f_FIRST_RUNNABLE As Runnable
        Public f_SECOND_RUNNABLE As Runnable
        Public f_END_RUNNABLE As Runnable
        Public f_ALREADY_ENDED_RUNNABLE As Runnable
        Public f_currentPassRunnable As Runnable

        Private Sub jfields_MultipassWaypointPathRunnable()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicArrayListUtil = BasicArrayListUtil.getInstance()
            Me.f_multipassState = New MultipassState()
            Me.f_done = False
            Me.f_list = Me.f_basicArrayListUtil.getImmutableInstance()
            Me.f_pathFindingInfo = NullUtil.getInstance().f_NULL_OBJECT
            Me.f_FIRST_RUNNABLE = New FirstRunnable(Me)
            Me.f_SECOND_RUNNABLE = New SecondRunnable(Me)
            Me.f_END_RUNNABLE = New EndRunnable(Me)
            Me.f_ALREADY_ENDED_RUNNABLE = New MultipassWaypointPathRunnable_jAnon1(Me)
            Me.f_currentPassRunnable = Me.f_FIRST_RUNNABLE
        End Sub
    

        Public Sub New()
            Me.jfields_MultipassWaypointPathRunnable()
        End Sub
    

        Public Overloads Overrides Sub setRunning(ByVal isRunning As Boolean)
        Me.f_runningP = isRunning
        If Me.f_runningP Then
            Me.reset()
            Me.f_done = False
        End If
        End Sub
    

        Public Overloads Overrides Sub run()
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Try
            Me.f_currentPassRunnable.run()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            logUtil_.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_RUN, e)
            Me.setRunning(False)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub reset2()
        Me.f_multipassState.f_step = 0
        Me.f_multipassState.f_iteration = 0
        Me.f_multipassState.f_iteration2 = 0
        Me.f_pathFindingInfo = NullUtil.getInstance().f_NULL_OBJECT
        End Sub
    

        Public Overloads Sub finish()
        Me.reset2()
        Me.f_currentPassRunnable = Me.f_ALREADY_ENDED_RUNNABLE
        Me.f_done = True
        End Sub
    

        Public Overloads Overrides Function isDone() As Boolean
        Return Me.f_done
        End Function
    

        Public Overloads Overrides Sub reset()
        Me.reset2()
        Me.f_currentPassRunnable = Me.f_FIRST_RUNNABLE
        Me.f_done = False
        End Sub
    

        Public Overloads Sub processFirstRunnable()
        Try
            Me.f_pathFindingLayer.getWaypointRunnableLogHelper().start(Me.f_pathFindingLayer)
            Me.reset2()
            Dim geographicMapCellPosition_ As GeographicMapCellPosition = Me.f_pathFindingLayer.getCurrentGeographicMapCellPosition()
            If geographicMapCellPosition_ Is Nothing Then
                Throw JR.toThrow(New JException("Should never be running here"))
            End If
            Me.f_pathFindingInfo = Me.f_targetPathFindingLayer.getWaypointBehavior().getWaypoint().getPathFindingInfo(geographicMapCellPosition_)
            Dim localPathFindingInfo As PathFindingInfo = CType(Me.f_pathFindingInfo, PathFindingInfo)
            Me.f_list = Me.f_targetPathFindingLayer.getWaypointBehavior().getWaypoint().getPathsList(geographicMapCellPosition_, localPathFindingInfo, Me.f_multipassState)
            If Not JR.same(Me.f_list, Me.f_basicArrayListUtil.getImmutableInstance()) Then
                Me.f_END_RUNNABLE.run()
            Else
                Me.f_currentPassRunnable = Me.f_SECOND_RUNNABLE
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_RUN, e)
            Me.setRunning(False)
            Me.finish()
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub processSecondRunnable()
        Try
            Dim geographicMapCellPosition_ As GeographicMapCellPosition = Me.f_pathFindingLayer.getCurrentGeographicMapCellPosition()
            Dim localPathFindingInfo As PathFindingInfo = CType(Me.f_pathFindingInfo, PathFindingInfo)
            Me.f_list = Me.f_targetPathFindingLayer.getWaypointBehavior().getWaypoint().getPathsList(geographicMapCellPosition_, localPathFindingInfo, Me.f_multipassState)
            If Not JR.same(Me.f_list, Me.f_basicArrayListUtil.getImmutableInstance()) Then
                Me.f_END_RUNNABLE.run()
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_RUN, e)
            Me.setRunning(False)
            Me.finish()
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub processEndRunnable()
        Try
            Dim waypointBehavior As WaypointBehaviorBase = Me.f_pathFindingLayer.getWaypointBehavior()
            waypointBehavior.setWaypointPathsList(Me.f_list)
            Me.f_pathFindingLayer.getWaypointRunnableLogHelper().[end](Me.f_pathFindingLayer)
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_RUN, e)
            Me.setRunning(False)
            Else
                Throw
            End If
        End Try
        Me.finish()
        End Sub
    End Class

    Public Class FirstRunnable
        Inherits ARunnable
        Public f_multipassWaypointPathRunnable As MultipassWaypointPathRunnable
        

        Public Sub New(ByVal multipassWaypointPathRunnable_ As MultipassWaypointPathRunnable)
            Me.f_multipassWaypointPathRunnable = multipassWaypointPathRunnable_
        End Sub
        

        Public Overloads Overrides Sub run()
            Me.f_multipassWaypointPathRunnable.processFirstRunnable()
        End Sub
    End Class

    Public Class SecondRunnable
        Inherits ARunnable
        Public f_multipassWaypointPathRunnable As MultipassWaypointPathRunnable
        

        Public Sub New(ByVal multipassWaypointPathRunnable_ As MultipassWaypointPathRunnable)
            Me.f_multipassWaypointPathRunnable = multipassWaypointPathRunnable_
        End Sub
        

        Public Overloads Overrides Sub run()
            Me.f_multipassWaypointPathRunnable.processSecondRunnable()
        End Sub
    End Class

    Public Class EndRunnable
        Inherits ARunnable
        Public f_multipassWaypointPathRunnable As MultipassWaypointPathRunnable
        

        Public Sub New(ByVal multipassWaypointPathRunnable_ As MultipassWaypointPathRunnable)
            Me.f_multipassWaypointPathRunnable = multipassWaypointPathRunnable_
        End Sub
        

        Public Overloads Overrides Sub run()
            Me.f_multipassWaypointPathRunnable.processEndRunnable()
        End Sub
    End Class

    Public Class MultipassWaypointPathRunnable_jAnon1
        Inherits ARunnable
        Public jouter As MultipassWaypointPathRunnable

        Public Sub New(ByVal jouter As MultipassWaypointPathRunnable)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Overrides Sub run()
            Throw JR.toThrow(New JRuntimeException())
        End Sub
    End Class

End Namespace

