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

    Public Class XmlRpcRemoteLicenseRegistrationClient
        Inherits XmlRpcAbeClient
        Public f_logUtil As LogUtil
        Public f_PAGE As String

        Private Sub jfields_XmlRpcRemoteLicenseRegistrationClient()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_PAGE = "licenseregistrationserverssl.php"
        End Sub
    

        Public Sub New(ByVal clientInfo As AbeClientInformationInterface)
            MyBase.New(clientInfo, "LicenseRegistrationServer.process")
            Me.jfields_XmlRpcRemoteLicenseRegistrationClient()
        
        Me.setServer(0)
        End Sub
    

        Public Overridable Overloads Function [get](ByVal anyType As Object, ByVal cryptInterface_ As CryptInterface) As Object
        Try
            Dim server As String = Me.getClientInfo().getLicenseServer(Me.getServer())
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(Me.f_TRYING)
            stringBuffer.appendint(Me.getServer())
            stringBuffer.append(Me.f_SEP)
            stringBuffer.append(server)
            Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_START_LABEL) & JR.str(JR.toString(stringBuffer)), Me, Me.f_commonStrings.f_GET)
            Dim param As BasicArrayList = New BasicArrayListD()
            Dim serverUrl As String = Me.getClientInfo().getLicenseServer(Me.getServer())
            Dim index As Integer = JString.lastIndexOf(serverUrl, "/")
            serverUrl = JR.str(JString.substring(serverUrl, 0, index + 1)) & JR.str(Me.f_PAGE)
            Dim xmlRpcClient_ As XmlRpcClient = New XmlRpcClient(serverUrl)
            Me.setClient(xmlRpcClient_)
            xmlRpcClient_.setBasicAuthentication(StringUtil.getInstance().f_EMPTY_STRING, StringUtil.getInstance().f_EMPTY_STRING)
            Dim hashtable_ As ABHashtable = CType(anyType, ABHashtable)
            Me.f_logUtil.putF(JR.str(Me.f_CLIENT_INFO) & JR.str(JR.toString(hashtable_)), Me, Me.f_commonStrings.f_GET)
            param.add(hashtable_)
            Dim result As Object = xmlRpcClient_.executeWithCrypt(Me.getRemoteMethod(), param, cryptInterface_)
            Me.f_logUtil.putF(JR.str(Me.f_RESULT) & JR.str(JR.toString(result)), Me, Me.f_commonStrings.f_GET)
            XmlRpcAbeClient.f_isOnline = True
            Return result
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JIOException Then
                Dim e As JIOException = jt1
            Me.f_logUtil.putF(JR.str(Me.f_TRYING_OTHER_SERVERS) & JR.str(ExceptionUtil.getInstance().getStackTrace(e)), Me, Me.f_commonStrings.f_GET)
            If Not (JString.startsWith(e.getMessage(), Me.f_HOST_NOT_RESOLVED)) Then
                Return Me.tryAnother(anyType)
            Else
                Throw JR.toThrow(New JException(Me.f_HOST_NOT_RESOLVED_MSG))
            End If
            ElseIf TypeOf jt1 Is XmlRpcException Then
                Dim e As XmlRpcException = jt1
            Me.f_logUtil.put(Me.f_SERVER_REPORTED_ERROR, Me, Me.f_commonStrings.f_GET, e)
            Return Me.tryAnother(anyType)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_UNKNOWN_ERROR, Me, Me.f_commonStrings.f_GET, e)
            Return Me.tryAnother(anyType)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

