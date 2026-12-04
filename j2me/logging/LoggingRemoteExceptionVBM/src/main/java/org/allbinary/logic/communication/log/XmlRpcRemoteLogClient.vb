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

    Public Class XmlRpcRemoteLogClient
        Inherits XmlRpcAbeClient
        Public f_noCrypt As NoCrypt

        Private Sub jfields_XmlRpcRemoteLogClient()
            Me.f_noCrypt = New NoCrypt()
        End Sub
    

        Public Sub New(ByVal clientInfo As AbeClientInformationInterface)
            MyBase.New(clientInfo, "SSLLogServ.logUtil")
            Me.jfields_XmlRpcRemoteLogClient()
        
        End Sub
    

        Public Overloads Overrides Function [get](ByVal anyType As Object) As Object
        Try
            Dim param As BasicArrayList = New BasicArrayListD()
            Dim serverUrl As String = Me.getClientInfo().getLicenseServer(Me.getServer())
            Dim index As Integer = JString.lastIndexOf(serverUrl, "/")
            serverUrl = JR.str(JString.substring(serverUrl, 0, index + 1)) & "logservssl.php"
            Dim xmlRpcClient_ As XmlRpcClient = New XmlRpcClient(serverUrl)
            Me.setClient(xmlRpcClient_)
            xmlRpcClient_.setBasicAuthentication(StringUtil.getInstance().f_EMPTY_STRING, StringUtil.getInstance().f_EMPTY_STRING)
            Dim hashtable_ As ABHashtable = CType(anyType, ABHashtable)
            param.add(hashtable_)
            Dim result As Object = xmlRpcClient_.executeWithCrypt(Me.getRemoteMethod(), param, Me.f_noCrypt)
            JSystem.f_out.println(JR.str(CommonLabels.getInstance().f_RESULT_) & JR.str(CommonSeps.getInstance().f_NEW_LINE) & JR.str(JR.toString(result)))
            Return result
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JIOException Then
                Dim e As JIOException = jt1
            JSystem.f_out.println("IOException Trying Other Servers")
            If Not (JString.startsWith(e.getMessage(), Me.f_HOST_NOT_RESOLVED)) Then
                Return Me.tryAnother(anyType)
            Else
                Throw JR.toThrow(New JException(Me.f_HOST_NOT_RESOLVED_MSG))
            End If
            ElseIf TypeOf jt1 Is XmlRpcException Then
                Dim e As XmlRpcException = jt1
            Return Me.tryAnother(anyType)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Return Me.tryAnother(anyType)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

