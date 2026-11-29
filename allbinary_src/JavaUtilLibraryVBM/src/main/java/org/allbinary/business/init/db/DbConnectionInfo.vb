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

    Public Class DbConnectionInfo
        Implements DatabaseConnectionInfoInterface
        Public f_jdbcDriver As String
        Public f_name As String
        Public f_userName As String
        Public f_password As String
        Public f_schema As String
        Public f_server As String
        Public f_port As String
        Public f_url As String
        Public f_host As String
        Public f_SCHEMA_SEP As String
        Public f_USER_NAME_KEY As String
        Public f_PASSWORD_KEY As String

        Private Sub jfields_DbConnectionInfo()
            Me.f_SCHEMA_SEP = "://"
            Me.f_USER_NAME_KEY = "?user="
            Me.f_PASSWORD_KEY = "&password="
        End Sub
    

        Public Sub New()
            Me.jfields_DbConnectionInfo()
        End Sub
    

        Public Overloads Sub updateUrl()
        Me.updateHost()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.getHost())
        stringBuffer.append(Me.getName())
        stringBuffer.append(Me.getUserNameKey())
        stringBuffer.append(Me.getUserName())
        stringBuffer.append(Me.getPasswordKey())
        stringBuffer.append(Me.getPassword())
        Me.f_url = JR.toString(stringBuffer)
        End Sub
    

        Public Overridable Overloads Function getUrl() As String
        Return Me.f_url
        End Function
    

        Public Overridable Overloads Function getJdbcDriver() As String
        Return Me.f_jdbcDriver
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function getUserName() As String
        Return Me.f_userName
        End Function
    

        Public Overridable Overloads Function getPassword() As String
        Return Me.f_password
        End Function
    

        Public Overloads Sub updateHost()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.getSchema())
        stringBuffer.append(Me.f_SCHEMA_SEP)
        stringBuffer.append(Me.getServer())
        If (Me.getPort() IsNot Nothing) AndAlso (JString.length(Me.getPort()) > 1) Then
            stringBuffer.append(CommonSeps.getInstance().f_COLON)
            stringBuffer.append(Me.getPort())
        End If
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        Me.f_host = JR.toString(stringBuffer)
        End Sub
    

        Public Overridable Overloads Function getHost() As String
        Return Me.f_host
        End Function
    

        Public Overridable Overloads Function getSchema() As String
        Return Me.f_schema
        End Function
    

        Public Overridable Overloads Function getServer() As String
        Return Me.f_server
        End Function
    

        Public Overridable Overloads Function getPort() As String
        Return Me.f_port
        End Function
    

        Public Overridable Overloads Sub setJdbcDriver(ByVal value As String)
        Me.f_jdbcDriver = value
        End Sub
    

        Public Overridable Overloads Sub setName(ByVal value As String)
        Me.f_name = value
        Me.updateUrl()
        End Sub
    

        Public Overridable Overloads Sub setUserName(ByVal value As String)
        Me.f_userName = value
        Me.updateUrl()
        End Sub
    

        Public Overridable Overloads Sub setPassword(ByVal value As String)
        Me.f_password = value
        Me.updateUrl()
        End Sub
    

        Public Overridable Overloads Sub setSchema(ByVal value As String)
        Me.f_schema = value
        Me.updateUrl()
        End Sub
    

        Public Overridable Overloads Sub setServer(ByVal value As String)
        Me.f_server = value
        Me.updateUrl()
        End Sub
    

        Public Overridable Overloads Sub setPort(ByVal value As String)
        Me.f_port = value
        Me.updateUrl()
        End Sub
    

        Public Overloads Function getUserNameKey() As String
        Return Me.f_USER_NAME_KEY
        End Function
    

        Public Overloads Function getPasswordKey() As String
        Return Me.f_PASSWORD_KEY
        End Function

        Private Function jimpl_DatabaseConnectionInfoInterface_getUrl_1() As String Implements DatabaseConnectionInfoInterface.getUrl
            Return Me.getUrl()
        End Function

        Private Function jimpl_DatabaseConnectionInfoInterface_getJdbcDriver_2() As String Implements DatabaseConnectionInfoInterface.getJdbcDriver
            Return Me.getJdbcDriver()
        End Function

        Private Function jimpl_DatabaseConnectionInfoInterface_getName_3() As String Implements DatabaseConnectionInfoInterface.getName
            Return Me.getName()
        End Function

        Private Function jimpl_DatabaseConnectionInfoInterface_getUserName_4() As String Implements DatabaseConnectionInfoInterface.getUserName
            Return Me.getUserName()
        End Function

        Private Function jimpl_DatabaseConnectionInfoInterface_getPassword_5() As String Implements DatabaseConnectionInfoInterface.getPassword
            Return Me.getPassword()
        End Function

        Private Function jimpl_DatabaseConnectionInfoInterface_getHost_6() As String Implements DatabaseConnectionInfoInterface.getHost
            Return Me.getHost()
        End Function

        Private Function jimpl_DatabaseConnectionInfoInterface_getSchema_7() As String Implements DatabaseConnectionInfoInterface.getSchema
            Return Me.getSchema()
        End Function

        Private Function jimpl_DatabaseConnectionInfoInterface_getServer_8() As String Implements DatabaseConnectionInfoInterface.getServer
            Return Me.getServer()
        End Function

        Private Function jimpl_DatabaseConnectionInfoInterface_getPort_9() As String Implements DatabaseConnectionInfoInterface.getPort
            Return Me.getPort()
        End Function

        Private Sub jimpl_DatabaseConnectionInfoInterface_setJdbcDriver_10(ByVal jp0 As String) Implements DatabaseConnectionInfoInterface.setJdbcDriver
            Me.setJdbcDriver(jp0)
        End Sub

        Private Sub jimpl_DatabaseConnectionInfoInterface_setName_11(ByVal jp0 As String) Implements DatabaseConnectionInfoInterface.setName
            Me.setName(jp0)
        End Sub

        Private Sub jimpl_DatabaseConnectionInfoInterface_setUserName_12(ByVal jp0 As String) Implements DatabaseConnectionInfoInterface.setUserName
            Me.setUserName(jp0)
        End Sub

        Private Sub jimpl_DatabaseConnectionInfoInterface_setPassword_13(ByVal jp0 As String) Implements DatabaseConnectionInfoInterface.setPassword
            Me.setPassword(jp0)
        End Sub

        Private Sub jimpl_DatabaseConnectionInfoInterface_setSchema_14(ByVal jp0 As String) Implements DatabaseConnectionInfoInterface.setSchema
            Me.setSchema(jp0)
        End Sub

        Private Sub jimpl_DatabaseConnectionInfoInterface_setServer_15(ByVal jp0 As String) Implements DatabaseConnectionInfoInterface.setServer
            Me.setServer(jp0)
        End Sub

        Private Sub jimpl_DatabaseConnectionInfoInterface_setPort_16(ByVal jp0 As String) Implements DatabaseConnectionInfoInterface.setPort
            Me.setPort(jp0)
        End Sub

        Private Function jimpl_DatabaseConnectionInfoInterface_getUserNameKey_17() As String Implements DatabaseConnectionInfoInterface.getUserNameKey
            Return Me.getUserNameKey()
        End Function

        Private Function jimpl_DatabaseConnectionInfoInterface_getPasswordKey_18() As String Implements DatabaseConnectionInfoInterface.getPasswordKey
            Return Me.getPasswordKey()
        End Function
    End Class

End Namespace

