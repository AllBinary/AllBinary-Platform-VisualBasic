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

    Public Class EmailServerConfiguration
        Implements EmailServerConfigurationInterface
        Public f_logUtil As LogUtil
        Public f_accountName As String
        Public f_password As String
        Public f_smtpServer As String

        Private Sub jfields_EmailServerConfiguration()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_EmailServerConfiguration()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF(commonStrings_.f_START, Me, commonStrings_.f_CONSTRUCTOR)
        End If
        Me.setSmtpServer(StringUtil.getInstance().f_EMPTY_STRING)
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
            Me.jfields_EmailServerConfiguration()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF(commonStrings_.f_START, Me, "EmailServerConfiguration(HashMap)")
        End If
        Me.setAccountName(CType(hashMap.[get](EmailServerConfigurationData.f_ACCOUNT), String))
        Me.setPassword(CType(hashMap.[get](EmailServerConfigurationData.f_PASSWORD), String))
        Me.setSmtpServer(CType(hashMap.[get](EmailServerConfigurationData.f_SERVER), String))
        Me.log()
        End Sub
    

        Public Sub New(ByVal account As String, ByVal password As String, ByVal server As String)
            Me.jfields_EmailServerConfiguration()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF(commonStrings_.f_START, Me, "EmailServerConfiguration(HashMap)")
        End If
        Me.setAccountName(account)
        Me.setPassword(password)
        Me.setSmtpServer(server)
        Me.log()
        End Sub
    

        Public Overridable Overloads Sub setSmtpServer(ByVal value As String)
        Me.f_smtpServer = value
        End Sub
    

        Public Overridable Overloads Function getSmtpServer() As String
        Return Me.f_smtpServer
        End Function
    

        Public Overridable Overloads Function getAccountName() As String
        Return Me.f_accountName
        End Function
    

        Public Overridable Overloads Sub setAccountName(ByVal accountName As String)
        Me.f_accountName = accountName
        End Sub
    

        Public Overridable Overloads Function getPassword() As String
        Return Me.f_password
        End Function
    

        Public Overridable Overloads Sub setPassword(ByVal password As String)
        Me.f_password = password
        End Sub
    

        Public Overridable Overloads Sub log()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Me.f_logUtil.putF(JR.toString(Me), Me, "EmailServerConfiguration")
        End If
        End Sub
    

        Public Overrides Function ToString() As String
        Return JR.str(("Email Server Configuration:" & ChrW(10) & "")) & JR.str(("Smtp Server: " & ChrW(10) & "")) & JR.str(Me.getSmtpServer()) & JR.str(("" & ChrW(10) & "Account Name: ")) & JR.str(Me.getAccountName()) & JR.str(("" & ChrW(10) & "Password: ")) & JR.str(Me.getPassword())
        End Function

        Private Sub jimpl_EmailServerConfigurationInterface_setSmtpServer_1(ByVal jp0 As String) Implements EmailServerConfigurationInterface.setSmtpServer
            Me.setSmtpServer(jp0)
        End Sub

        Private Function jimpl_EmailServerConfigurationInterface_getSmtpServer_2() As String Implements EmailServerConfigurationInterface.getSmtpServer
            Return Me.getSmtpServer()
        End Function

        Private Function jimpl_EmailServerConfigurationInterface_getAccountName_3() As String Implements EmailServerConfigurationInterface.getAccountName
            Return Me.getAccountName()
        End Function

        Private Sub jimpl_EmailServerConfigurationInterface_setAccountName_4(ByVal jp0 As String) Implements EmailServerConfigurationInterface.setAccountName
            Me.setAccountName(jp0)
        End Sub

        Private Function jimpl_EmailServerConfigurationInterface_getPassword_5() As String Implements EmailServerConfigurationInterface.getPassword
            Return Me.getPassword()
        End Function

        Private Sub jimpl_EmailServerConfigurationInterface_setPassword_6(ByVal jp0 As String) Implements EmailServerConfigurationInterface.setPassword
            Me.setPassword(jp0)
        End Sub

        Private Sub jimpl_EmailServerConfigurationInterface_log_7() Implements EmailServerConfigurationInterface.log
            Me.log()
        End Sub
    End Class

End Namespace

