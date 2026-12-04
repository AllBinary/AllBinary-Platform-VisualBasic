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

    Public Class AbeLicenseClient
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_MINSERVERS As Integer

        Private Sub jfields_AbeLicenseClient()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_MINSERVERS = 3
        End Sub
    

        Public Sub New()
            Me.jfields_AbeLicenseClient()
        End Sub
    

        Public Overridable Overloads Function [get](ByVal abeClientInformation As AbeClientInformationInterface) As AbeLicenseInterface
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_GET)
            Dim xmlRpcAbeLicenseClient As XmlRpcAbeClient = New XmlRpcAbeLicenseRetrievalClient(abeClientInformation)
            Dim abeLicenseInterface_ As AbeLicenseInterface = CType(xmlRpcAbeLicenseClient.[get](Nothing), AbeLicenseInterface)
            Dim licenseId As String = abeLicenseInterface_.getLicenseId()
            Dim servers As BasicArrayList = abeLicenseInterface_.getServers()
            Dim isNewLicenseId As Boolean = False
            Dim isBetterServerList As Boolean = False
            Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
            If stringValidationUtil_.isEmpty(abeClientInformation.getLicenseId()) AndAlso (Not (abeClientInformation.isSameId(licenseId))) Then
                isNewLicenseId = True
            End If
            If (servers.size() >= Me.f_MINSERVERS) AndAlso abeClientInformation.isLargerOrDifferentServerList(servers) Then
                isBetterServerList = True
            End If
            If isBetterServerList OrElse isNewLicenseId Then
                Dim initInfo As LicenseInitInfo = LicenseInitInfoUtil.getInstance().read()
                initInfo.setLicenseId(licenseId)
                initInfo.setServerList(servers)
                LicenseInitInfoUtil.getInstance().write(initInfo)
                abeClientInformation.init()
            End If
            Me.f_logUtil.putF(Me.f_commonStrings.f_END, Me, Me.f_commonStrings.f_GET)
            Return abeLicenseInterface_
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

