' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' To change this license header, choose License Headers in Project Properties. 
' To change this template file, choose Tools | Templates 
' and open the template in the editor.  
Namespace AllBinary

    Public Class RemoteInfo
        Public Const f_NEW_PLAYER_ID As Integer = 0
        Public Shared f_REMOTE_INFO As RemoteInfo

        Shared Sub New()
            RemoteInfo.f_REMOTE_INFO = New RemoteInfo(StringUtil.getInstance().f_EMPTY_STRING, -1, -1, RemoteInfo.f_NEW_PLAYER_ID)
        End Sub
    

        Public Sub New(ByVal username As String, ByVal actorSessionId As Integer, ByVal playerInputId As Integer, ByVal id_ As Integer)
        End Sub
    End Class

End Namespace

