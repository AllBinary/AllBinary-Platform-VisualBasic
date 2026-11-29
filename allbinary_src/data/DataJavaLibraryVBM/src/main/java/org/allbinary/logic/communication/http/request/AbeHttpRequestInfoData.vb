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

    Public Class AbeHttpRequestInfoData
        Public f_HTTP_USER_AGENT As String
        Public f_REMOTE_ADDRESS As String
        Public f_REMOTE_HOST As String
        Public f_REMOTE_HOST_BY_ADDRESS As String
        Public f_REMOTE_PORT As String
        Public f_REQUEST_FILE_PATH As String
        Public Shared f_instance As AbeHttpRequestInfoData

        Shared Sub New()
            AbeHttpRequestInfoData.f_instance = New AbeHttpRequestInfoData()
        End Sub

        Private Sub jfields_AbeHttpRequestInfoData()
            Me.f_HTTP_USER_AGENT = "HTTP_USER_AGENT"
            Me.f_REMOTE_ADDRESS = "REMOTE_ADDRESS"
            Me.f_REMOTE_HOST = "REMOTE_HOST"
            Me.f_REMOTE_HOST_BY_ADDRESS = "REMOTE_HOST_BY_ADDRESS"
            Me.f_REMOTE_PORT = "REMOTE_PORT"
            Me.f_REQUEST_FILE_PATH = "REQUEST_FILE_PATH"
        End Sub
    

        Public Shared Overloads Function getInstance() As AbeHttpRequestInfoData
        Return AbeHttpRequestInfoData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AbeHttpRequestInfoData()
        End Sub
    End Class

End Namespace

