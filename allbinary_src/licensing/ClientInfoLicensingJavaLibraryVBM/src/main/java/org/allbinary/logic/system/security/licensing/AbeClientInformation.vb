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

    Public Class AbeClientInformation
        Inherits ClientInformation
        Public f_logUtil As LogUtil

        Private Sub jfields_AbeClientInformation()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal name As String, ByVal version As String, ByVal specialName As String, ByVal shortName As String)
            MyBase.New(name, version, specialName, shortName)
            Me.jfields_AbeClientInformation()
        
        End Sub
    

        Public Overloads Overrides Sub init()
        Try
            Me.setOperatingSystemInterface(OperatingSystemFactory.getInstance().getOperatingSystemInstance())
            Dim licenseInitInfo_ As LicenseInitInfo = LicenseInitInfoUtil.getInstance().read()
            Me.setLicenseId(licenseInitInfo_.getLicenseId())
            Me.setLicenseServers(licenseInitInfo_.getServerList())
            Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
            If stringValidationUtil_.isEmpty(Me.getLicenseId()) Then
                Dim NONE As String = "No License Id"
                Me.setLicenseId(NONE)
            End If
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            PreLogUtil.put(JR.toString(New StringMaker().append("Special Name: ").append(Me.getSpecialName())), Me, commonStrings_.f_CONSTRUCTOR)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            logUtil_.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_CONSTRUCTOR, e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

