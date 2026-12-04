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

    Public Class AbeHttpRequestInfo
        Public f_NAME As String
        Public f_abeHttpRequestInfoData As AbeHttpRequestInfoData
        Public f_commonSeps As CommonSeps
        Public f_httpUserAgent As String
        Public f_remoteAddress As String
        Public f_remoteHost As String
        Public f_remoteHostByAddr As String
        Public f_remotePort As String
        Public f_requestedFilePath As String

        Private Sub jfields_AbeHttpRequestInfo()
            Me.f_NAME = "AbeHttpRequestInfo"
            Me.f_abeHttpRequestInfoData = AbeHttpRequestInfoData.getInstance()
            Me.f_commonSeps = CommonSeps.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
            Me.jfields_AbeHttpRequestInfo()
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Me.f_httpUserAgent = stringUtil_.getNonNull(CType(hashMap.[get](Me.f_abeHttpRequestInfoData.f_HTTP_USER_AGENT), String))
        Me.f_remoteAddress = stringUtil_.getNonNull(CType(hashMap.[get](Me.f_abeHttpRequestInfoData.f_REMOTE_ADDRESS), String))
        Me.f_remoteHost = stringUtil_.getNonNull(CType(hashMap.[get](Me.f_abeHttpRequestInfoData.f_REMOTE_HOST), String))
        Me.f_remoteHostByAddr = stringUtil_.getNonNull(CType(hashMap.[get](Me.f_abeHttpRequestInfoData.f_REMOTE_HOST_BY_ADDRESS), String))
        Me.f_remotePort = stringUtil_.getNonNull(CType(hashMap.[get](Me.f_abeHttpRequestInfoData.f_REMOTE_PORT), String))
        Me.f_requestedFilePath = stringUtil_.getNonNull(CType(hashMap.[get](Me.f_abeHttpRequestInfoData.f_REQUEST_FILE_PATH), String))
        End Sub
    

        Public Sub New(ByVal httpServletRequest As HttpServletRequest)
            Me.jfields_AbeHttpRequestInfo()
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Me.f_httpUserAgent = stringUtil_.f_EMPTY_STRING
        Dim enumuration As Enumeration = httpServletRequest.getHeaderNames()
        Do While enumuration.hasMoreElements()
            Dim key As String = CType(enumuration.nextElement(), String)
            Dim value As String = httpServletRequest.getHeader(key)
            If JString.indexOf(key, "user") >= 0 Then
            Me.f_httpUserAgent = "key: " & JR.str(key) & " value: " & JR.str(value)
            End If
        jcontinue1:
        Loop
        jbreak1:
        Me.f_remoteHostByAddr = stringUtil_.f_EMPTY_STRING
        Me.f_remoteAddress = httpServletRequest.getRemoteAddr()
        Me.f_remoteHost = httpServletRequest.getRemoteHost()
        Me.f_requestedFilePath = httpServletRequest.getServletPath()
        Me.f_remotePort = JInteger.toString(httpServletRequest.getRemotePort())
        End Sub
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(Me.f_abeHttpRequestInfoData.f_HTTP_USER_AGENT, Me.f_httpUserAgent)
        hashMap.put(Me.f_abeHttpRequestInfoData.f_REMOTE_ADDRESS, Me.f_remoteAddress)
        hashMap.put(Me.f_abeHttpRequestInfoData.f_REMOTE_HOST, Me.f_remoteHost)
        hashMap.put(Me.f_abeHttpRequestInfoData.f_REMOTE_HOST_BY_ADDRESS, Me.f_remoteHostByAddr)
        hashMap.put(Me.f_abeHttpRequestInfoData.f_REMOTE_PORT, Me.f_remotePort)
        hashMap.put(Me.f_abeHttpRequestInfoData.f_REQUEST_FILE_PATH, Me.f_requestedFilePath)
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Dim vector_ As BasicArrayList = New BasicArrayListD()
        vector_.add(Me.f_httpUserAgent)
        vector_.add(Me.f_remoteAddress)
        vector_.add(Me.f_remoteHost)
        vector_.add(Me.f_remoteHostByAddr)
        vector_.add(Me.f_remotePort)
        vector_.add(Me.f_requestedFilePath)
        Return vector_
        End Function
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append(Me.f_NAME).append(Me.f_commonSeps.f_COLON_SEP).append(Me.f_abeHttpRequestInfoData.f_HTTP_USER_AGENT).append(Me.f_commonSeps.f_COLON_SEP).append(Me.f_httpUserAgent).append(Me.f_commonSeps.f_SPACE).append(Me.f_abeHttpRequestInfoData.f_REMOTE_ADDRESS).append(Me.f_commonSeps.f_COLON_SEP).append(Me.f_remoteAddress).append(Me.f_commonSeps.f_SPACE).append(Me.f_abeHttpRequestInfoData.f_REMOTE_HOST).append(Me.f_commonSeps.f_COLON_SEP).append(Me.f_remoteHost).append(Me.f_commonSeps.f_SPACE).append(Me.f_abeHttpRequestInfoData.f_REMOTE_HOST_BY_ADDRESS).append(Me.f_commonSeps.f_COLON_SEP).append(Me.f_remoteHostByAddr).append(Me.f_commonSeps.f_SPACE).append(Me.f_abeHttpRequestInfoData.f_REMOTE_PORT).append(Me.f_commonSeps.f_COLON_SEP).append(Me.f_remotePort).append(Me.f_commonSeps.f_SPACE).append(Me.f_abeHttpRequestInfoData.f_REQUEST_FILE_PATH).append(Me.f_commonSeps.f_COLON_SEP).append(Me.f_requestedFilePath))
        End Function
    End Class

End Namespace

