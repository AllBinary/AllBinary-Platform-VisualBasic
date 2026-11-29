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

    Public Class TimeData
        Public f_NAME As String
        Public f_START As String
        Public f_END As String
        Public Shared f_instance As TimeData

        Shared Sub New()
            TimeData.f_instance = New TimeData()
        End Sub

        Private Sub jfields_TimeData()
            Me.f_NAME = "TIME_NAME"
            Me.f_START = "TIME_START"
            Me.f_END = "TIME_END"
        End Sub
    

        Public Shared Overloads Function getInstance() As TimeData
        Return TimeData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TimeData()
        End Sub
    End Class

End Namespace

