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

    Public Interface DatabaseConnectionInfoInterface
        Overloads Function getUrl() As String
        Overloads Function getJdbcDriver() As String
        Overloads Function getName() As String
        Overloads Function getUserName() As String
        Overloads Function getPassword() As String
        Overloads Function getHost() As String
        Overloads Function getSchema() As String
        Overloads Function getServer() As String
        Overloads Function getPort() As String
        Overloads Sub setJdbcDriver(ByVal value As String)
        Overloads Sub setName(ByVal value As String)
        Overloads Sub setUserName(ByVal value As String)
        Overloads Sub setPassword(ByVal value As String)
        Overloads Sub setSchema(ByVal value As String)
        Overloads Sub setServer(ByVal value As String)
        Overloads Sub setPort(ByVal value As String)
        Overloads Function getUserNameKey() As String
        Overloads Function getPasswordKey() As String
    End Interface

End Namespace

