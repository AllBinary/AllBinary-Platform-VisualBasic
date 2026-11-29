' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class UnitWaypointStrings
        Public f_PATHING As String
        Public f_WANDERING As String
        Public f_THINKING As String
        Public f_THINKING_ABOUT_TARGET As String
        Public f_TARGET As String
        Public f_KILL As String
        Public f_STOP As String
        Public f_WAYPOINT_DESTROYED_SHORT As String
        Public f_WAYPOINT_DESTROYED As String
        Public f_ALL_VISITED_SHORT As String
        Public f_ALL_VISITED As String
        Public f_ALREADY_THERE_SHORT As String
        Public f_ALREADY_THERE As String
        Public f_NEXT_PATH_NODE As String
        Public f__ALL_VISITED_SHORT As String
        Public f__ALREADY_THERE_SHORT As String
        Public f_VISITED_MOST_OF_THE_PATH As String
        Public f_RETURNING_AS_WAYPOINT_PATH_LIST As String
        Public Shared f_instance As UnitWaypointStrings

        Shared Sub New()
            UnitWaypointStrings.f_instance = New UnitWaypointStrings()
        End Sub

        Public Sub New()
            Me.jfields_UnitWaypointStrings()
        End Sub

        Private Sub jfields_UnitWaypointStrings()
            Me.f_PATHING = "Pathing"
            Me.f_WANDERING = "Order?"
            Me.f_THINKING = "Thinking"
            Me.f_THINKING_ABOUT_TARGET = "Hmmm"
            Me.f_TARGET = "Target"
            Me.f_KILL = "Kill!"
            Me.f_STOP = "Stop"
            Me.f_WAYPOINT_DESTROYED_SHORT = "Uh Oh"
            Me.f_WAYPOINT_DESTROYED = "Waypoint Destroyed"
            Me.f_ALL_VISITED_SHORT = "Arrived"
            Me.f_ALL_VISITED = "All Visited"
            Me.f_ALREADY_THERE_SHORT = "Again?"
            Me.f_ALREADY_THERE = "Already There"
            Me.f_NEXT_PATH_NODE = JR.str(CommonLabels.getInstance().f_NEXT) & " Path Node"
            Me.f__ALL_VISITED_SHORT = " Arrived"
            Me.f__ALREADY_THERE_SHORT = " Again?"
            Me.f_VISITED_MOST_OF_THE_PATH = " visited most of the path"
            Me.f_RETURNING_AS_WAYPOINT_PATH_LIST = " returning as waypointPathsList was runningWaypointPathList"
        End Sub
    

        Public Shared Overloads Function getInstance() As UnitWaypointStrings
        Return UnitWaypointStrings.f_instance
        End Function
    End Class

End Namespace

