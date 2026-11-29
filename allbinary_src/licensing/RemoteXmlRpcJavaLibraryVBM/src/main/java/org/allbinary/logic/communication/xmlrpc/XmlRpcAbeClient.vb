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

    Public Class XmlRpcAbeClient
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_remoteMethod As String
        Public f_clientInfo As AbeClientInformationInterface
        Public f_client As XmlRpcHandler
        Public f_server As Integer
        Public f_start As Integer
        Public f_maxServers As Integer
        Public f_isDone As Boolean
        Public f_START_SERVER As String
        Public f_TRYING As String
        Public f_SEP As String
        Public f_CLIENT_INFO As String
        Public f_RESULT As String
        Public f_INVALID As String
        Public f_EXCEPTION_IN_CLIENT As String
        Public f_SERVER_REPORTED_ERROR As String
        Public f_UNKNOWN_ERROR As String
        Public f_TRYING_OTHER_SERVERS As String
        Public f_HOST_NOT_RESOLVED_MSG As String
        Public f_HOST_NOT_RESOLVED As String
        Public f_myRandomFactory As MyRandomFactory
        Public Shared f_isOnline As Boolean

        Shared Sub New()
            XmlRpcAbeClient.f_isOnline = True
        End Sub

        Private Sub jfields_XmlRpcAbeClient()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_client = NullXmlRpcHandler.f_NULL_XML_RPC_HANDLER
            Me.f_START_SERVER = "Start With Server #"
            Me.f_TRYING = "Trying Server #"
            Me.f_SEP = CommonLabels.getInstance().f_COLON_SEP
            Me.f_CLIENT_INFO = ("Client Info: " & ChrW(10) & "")
            Me.f_RESULT = JR.str(CommonLabels.getInstance().f_RESULT_) & JR.str(CommonSeps.getInstance().f_NEW_LINE)
            Me.f_INVALID = "License data is Invalid Trying Other Servers"
            Me.f_EXCEPTION_IN_CLIENT = "Exception in client"
            Me.f_SERVER_REPORTED_ERROR = "Server reported error"
            Me.f_UNKNOWN_ERROR = "Unknown License Retrieval Failure"
            Me.f_TRYING_OTHER_SERVERS = "IOException Trying Other Servers"
            Me.f_HOST_NOT_RESOLVED_MSG = "Not Trying Again Since Host Unresolved"
            Me.f_HOST_NOT_RESOLVED = "Host is unresolved"
            Me.f_myRandomFactory = MyRandomFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal clientInfo As AbeClientInformationInterface, ByVal remoteMethod As String)
            Me.jfields_XmlRpcAbeClient()
        Me.f_remoteMethod = remoteMethod
        Me.f_clientInfo = clientInfo
        If clientInfo.getNumberOfLicenseServers() > 1 Then
            Me.f_maxServers = clientInfo.getNumberOfLicenseServers() - 2
            Me.f_start = Me.f_myRandomFactory.getAbsoluteNextInt(Me.f_maxServers) + 1
        ElseIf clientInfo.getNumberOfLicenseServers() = 1 Then
            Me.f_maxServers = 0
            Me.f_start = 0
        End If
        Me.f_isDone = False
        Me.f_server = Me.f_start
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_START_SERVER)
        stringBuffer.appendint(Me.getServer())
        stringBuffer.append(Me.f_SEP)
        stringBuffer.append(clientInfo.getLicenseServer(Me.getServer()))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End Sub
    

        Public Overridable Overloads Function [get](ByVal anyType As Object) As Object
        ForcedLogUtil.log(Me.f_commonStrings.f_NOT_IMPLEMENTED, Me)
        Return NullUtil.getInstance().f_NULL_OBJECT
        End Function
    

        Public Overridable Overloads Function tryAnother(ByVal anyType As Object) As Object
        If Me.getServer() < Me.getMaxServers() Then
            Me.setServer(Me.getServer() + 1)
        Else
            Me.setServer(0)
        End If
        If (Me.getServer() <> Me.getStart()) AndAlso (Not (Me.isIsDone())) Then
            Return Me.[get](anyType)
        Else
            Me.setIsDone(True)
        End If
        Throw JR.toThrow(New JException("Tried All Servers But Still Failed"))
        End Function
    

        Public Overridable Overloads Function getClientInfo() As AbeClientInformationInterface
        Return Me.f_clientInfo
        End Function
    

        Public Overridable Overloads Function getClient() As XmlRpcHandler
        Return Me.f_client
        End Function
    

        Public Overridable Overloads Sub setClient(ByVal client As XmlRpcClient)
        Me.f_client = client
        End Sub
    

        Public Overridable Overloads Function getServer() As Integer
        Return Me.f_server
        End Function
    

        Public Overridable Overloads Sub setServer(ByVal server As Integer)
        Me.f_server = server
        End Sub
    

        Public Overridable Overloads Function getStart() As Integer
        Return Me.f_start
        End Function
    

        Public Overridable Overloads Sub setStart(ByVal start As Integer)
        Me.f_start = start
        End Sub
    

        Public Overridable Overloads Function getMaxServers() As Integer
        Return Me.f_maxServers
        End Function
    

        Public Overridable Overloads Sub setMaxServers(ByVal maxServers As Integer)
        Me.f_maxServers = maxServers
        End Sub
    

        Public Overridable Overloads Function isIsDone() As Boolean
        Return Me.f_isDone
        End Function
    

        Public Overridable Overloads Sub setIsDone(ByVal isDone As Boolean)
        Me.f_isDone = isDone
        End Sub
    

        Public Overridable Overloads Function getRemoteMethod() As String
        Return Me.f_remoteMethod
        End Function
    End Class

End Namespace

