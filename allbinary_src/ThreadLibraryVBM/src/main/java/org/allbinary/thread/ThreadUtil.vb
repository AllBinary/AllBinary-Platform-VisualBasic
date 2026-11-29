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

    Public Class ThreadUtil
        Public f_logUtil As LogUtil
        Public f_JOIN As String
        Public Shared f_instance As ThreadUtil

        Shared Sub New()
            ThreadUtil.f_instance = New ThreadUtil()
        End Sub

        Public Sub New()
            Me.jfields_ThreadUtil()
        End Sub

        Private Sub jfields_ThreadUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_JOIN = "join"
        End Sub
    

        Public Shared Overloads Function getInstance() As ThreadUtil
        Return ThreadUtil.f_instance
        End Function
    

        Public Overridable Overloads Function isRunning(ByVal thread As Thread) As Boolean
        If (thread IsNot Nothing) AndAlso thread.isAlive() Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Sub join(ByVal thread As Thread)
        If ThreadUtil.getInstance().isRunning(thread) Then
            Me.f_logUtil.putF("Waiting for Thread To Join/End", Me, Me.f_JOIN)
            thread.join()
        End If
        End Sub
    End Class

End Namespace

