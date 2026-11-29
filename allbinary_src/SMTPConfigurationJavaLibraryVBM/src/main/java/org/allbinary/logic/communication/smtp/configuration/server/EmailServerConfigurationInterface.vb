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

    Public Interface EmailServerConfigurationInterface
        Overloads Sub setSmtpServer(ByVal value As String)
        Overloads Function getSmtpServer() As String
        Overloads Function getAccountName() As String
        Overloads Sub setAccountName(ByVal accountName As String)
        Overloads Function getPassword() As String
        Overloads Sub setPassword(ByVal password As String)
        Overloads Sub log()
    End Interface

End Namespace

