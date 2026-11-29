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

    Public Class ThreadPoolStrings
        Public f_ADD_TASK As String
        Public f_START_TASK As String
        Public f_COMPLETE_TASK As String
        Public Shared f_instance As ThreadPoolStrings

        Shared Sub New()
            ThreadPoolStrings.f_instance = New ThreadPoolStrings()
        End Sub

        Public Sub New()
            Me.jfields_ThreadPoolStrings()
        End Sub

        Private Sub jfields_ThreadPoolStrings()
            Me.f_ADD_TASK = "addTask"
            Me.f_START_TASK = "Started Task: "
            Me.f_COMPLETE_TASK = "Completed Task: "
        End Sub
    

        Public Shared Overloads Function getInstance() As ThreadPoolStrings
        Return ThreadPoolStrings.f_instance
        End Function
    End Class

End Namespace

