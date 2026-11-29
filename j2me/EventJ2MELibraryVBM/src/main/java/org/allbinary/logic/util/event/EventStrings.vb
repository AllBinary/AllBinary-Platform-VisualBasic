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

    Public Class EventStrings
        Public f_PERFORMANCE_MESSAGE As String
        Public f_TOTAL_LISTENERS As String
        Public f_LISTENER_LABEL As String
        Public f_FIRE_EVENT As String
        Public Shared f_instance As EventStrings

        Shared Sub New()
            EventStrings.f_instance = New EventStrings()
        End Sub

        Public Sub New()
            Me.jfields_EventStrings()
        End Sub

        Private Sub jfields_EventStrings()
            Me.f_PERFORMANCE_MESSAGE = "Use Custom onEvent Methods for needed optimization"
            Me.f_TOTAL_LISTENERS = "Total Listeners: "
            Me.f_LISTENER_LABEL = " Listener: "
            Me.f_FIRE_EVENT = "fireEvent"
        End Sub
    

        Public Shared Overloads Function getInstance() As EventStrings
        Return EventStrings.f_instance
        End Function
    End Class

End Namespace

