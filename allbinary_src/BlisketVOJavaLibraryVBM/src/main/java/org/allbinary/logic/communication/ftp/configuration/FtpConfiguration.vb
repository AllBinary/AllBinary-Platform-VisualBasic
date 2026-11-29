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

    Public Class FtpConfiguration
        Implements FtpConfigurationInterface
        Public f_ftpServer As String
        Public f_ftpPath As String
        Public f_ftpUserName As String
        Public f_ftpPassword As String
    

        Public Sub New()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
        Me.f_ftpServer = CType(hashMap.[get](FtpConfigurationData.f_SERVER), String)
        Me.f_ftpPath = CType(hashMap.[get](FtpConfigurationData.f_PATH), String)
        Me.f_ftpUserName = CType(hashMap.[get](FtpConfigurationData.f_USERNAME), String)
        Me.f_ftpPassword = CType(hashMap.[get](FtpConfigurationData.f_PASSWORD), String)
        End Sub
    

        Public Overridable Overloads Function getServer() As String
        Return Me.f_ftpServer
        End Function
    

        Public Overridable Overloads Function getPath() As String
        Return Me.f_ftpPath
        End Function
    

        Public Overridable Overloads Function getUserName() As String
        Return Me.f_ftpUserName
        End Function
    

        Public Overridable Overloads Function getPassword() As String
        Return Me.f_ftpPassword
        End Function
    

        Public Overridable Overloads Sub setServer(ByVal value As String)
        Me.f_ftpServer = value
        End Sub
    

        Public Overridable Overloads Sub setPath(ByVal value As String)
        Me.f_ftpPath = value
        End Sub
    

        Public Overridable Overloads Sub setUserName(ByVal value As String)
        Me.f_ftpUserName = value
        End Sub
    

        Public Overridable Overloads Sub setPassword(ByVal value As String)
        Me.f_ftpPassword = value
        End Sub

        Private Function jimpl_FtpConfigurationInterface_getServer_1() As String Implements FtpConfigurationInterface.getServer
            Return Me.getServer()
        End Function

        Private Function jimpl_FtpConfigurationInterface_getPath_2() As String Implements FtpConfigurationInterface.getPath
            Return Me.getPath()
        End Function

        Private Function jimpl_FtpConfigurationInterface_getUserName_3() As String Implements FtpConfigurationInterface.getUserName
            Return Me.getUserName()
        End Function

        Private Function jimpl_FtpConfigurationInterface_getPassword_4() As String Implements FtpConfigurationInterface.getPassword
            Return Me.getPassword()
        End Function

        Private Sub jimpl_FtpConfigurationInterface_setServer_5(ByVal jp0 As String) Implements FtpConfigurationInterface.setServer
            Me.setServer(jp0)
        End Sub

        Private Sub jimpl_FtpConfigurationInterface_setPath_6(ByVal jp0 As String) Implements FtpConfigurationInterface.setPath
            Me.setPath(jp0)
        End Sub

        Private Sub jimpl_FtpConfigurationInterface_setUserName_7(ByVal jp0 As String) Implements FtpConfigurationInterface.setUserName
            Me.setUserName(jp0)
        End Sub

        Private Sub jimpl_FtpConfigurationInterface_setPassword_8(ByVal jp0 As String) Implements FtpConfigurationInterface.setPassword
            Me.setPassword(jp0)
        End Sub
    End Class

End Namespace

