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

    Public Class RTSGameStrings
        Public f_DRAG_TO_SPOT As String
        Public f_NOT_YOURS As String
        Public f_NEW_UNIT As String
        Public f_NEW_WAYPOINT As String
        Public f_BUILDING As String
        Public f_UPGRADE As String
        Public f_DOWNGRADE As String
        Public f_NO_MONEY As String
        Public f_SPOT_TAKEN As String
        Public f_BUILDING_COLLISION As String
        Public f_STRUCTURE_TO_CLOSE As String
        Public f_MAP_EDGE As String
        Public f_ROAD_COLLISION As String
        Public f_SELECT_BUILD_SPOT As String
        Public f_BUILD_ON_PATH As String
        Public f_DRAGGABLE As String
        Public Shared f_instance As RTSGameStrings

        Shared Sub New()
            RTSGameStrings.f_instance = New RTSGameStrings()
        End Sub

        Public Sub New()
            Me.jfields_RTSGameStrings()
        End Sub

        Private Sub jfields_RTSGameStrings()
            Me.f_DRAG_TO_SPOT = "Please Drag"
            Me.f_NOT_YOURS = "Not Yours"
            Me.f_NEW_UNIT = "New Unit"
            Me.f_NEW_WAYPOINT = "New Waypoint"
            Me.f_BUILDING = "Building"
            Me.f_UPGRADE = "Upgrading"
            Me.f_DOWNGRADE = "Downgrading"
            Me.f_NO_MONEY = "Not Enough Money"
            Me.f_SPOT_TAKEN = "Spot Taken"
            Me.f_BUILDING_COLLISION = "Building Collision"
            Me.f_STRUCTURE_TO_CLOSE = "Building To Close"
            Me.f_MAP_EDGE = "Map Edge"
            Me.f_ROAD_COLLISION = "Road Collision"
            Me.f_SELECT_BUILD_SPOT = "Select Build Spot"
            Me.f_BUILD_ON_PATH = "Not On Path"
            Me.f_DRAGGABLE = "Draggable"
        End Sub
    

        Public Shared Overloads Function getInstance() As RTSGameStrings
        Return RTSGameStrings.f_instance
        End Function
    End Class

End Namespace

