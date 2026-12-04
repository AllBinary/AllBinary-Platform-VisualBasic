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

    Public Class WaypointPathRunnable
        Inherits WaypointPathRunnableBase
        Public f_logUtil As LogUtil

        Private Sub jfields_WaypointPathRunnable()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_WaypointPathRunnable()
        End Sub
    

        Public Overloads Overrides Sub run()
        Try
            Me.f_pathFindingLayer.getWaypointRunnableLogHelper().start(Me.f_pathFindingLayer)
            Dim waypointBehavior As WaypointBehaviorBase = Me.f_pathFindingLayer.getWaypointBehavior()
            Dim geographicMapCellPosition_ As GeographicMapCellPosition = Me.f_pathFindingLayer.getCurrentGeographicMapCellPosition()
            If geographicMapCellPosition_ Is Nothing Then
                Throw JR.toThrow(New JException("Should never be running here"))
            End If
            waypointBehavior.setWaypointPathsList(Me.f_targetPathFindingLayer.getWaypointBehavior().getWaypoint().getPathsListRunnable(geographicMapCellPosition_))
            Me.f_pathFindingLayer.getWaypointRunnableLogHelper().[end](Me.f_pathFindingLayer)
            Thread.sleep((CLng(15)) + (Me.f_priorityP * 2))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_RUN, e)
            Me.setRunning(False)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Function isDone() As Boolean
        Return True
        End Function
    End Class

End Namespace

