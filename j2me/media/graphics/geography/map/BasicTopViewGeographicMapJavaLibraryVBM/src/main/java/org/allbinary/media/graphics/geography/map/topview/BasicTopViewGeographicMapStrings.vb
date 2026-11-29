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

    Public Class BasicTopViewGeographicMapStrings
        Public f_DEFAULT As String
        Public f_OTHER As String
        Public f_WALL As String
        Public f_OFF_MAP As String
        Public f_FLOOR As String
        Public f_DOOR As String
        Public f_STAIRS_UP As String
        Public f_STAIRS_DOWN As String
        Public Shared f_instance As BasicTopViewGeographicMapStrings

        Shared Sub New()
            BasicTopViewGeographicMapStrings.f_instance = New BasicTopViewGeographicMapStrings()
        End Sub

        Public Sub New()
            Me.jfields_BasicTopViewGeographicMapStrings()
        End Sub

        Private Sub jfields_BasicTopViewGeographicMapStrings()
            Me.f_DEFAULT = "Default"
            Me.f_OTHER = "Other"
            Me.f_WALL = "Wall"
            Me.f_OFF_MAP = "OffMap"
            Me.f_FLOOR = "Floor"
            Me.f_DOOR = "Door"
            Me.f_STAIRS_UP = "StairsUp"
            Me.f_STAIRS_DOWN = "StairsDown"
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicTopViewGeographicMapStrings
        Return BasicTopViewGeographicMapStrings.f_instance
        End Function
    End Class

End Namespace

