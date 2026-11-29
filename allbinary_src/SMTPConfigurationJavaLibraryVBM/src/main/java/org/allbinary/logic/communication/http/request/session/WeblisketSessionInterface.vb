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

    Public Interface WeblisketSessionInterface
        Overloads Sub clear()
        Overloads Function getAttempts() As Object
        Overloads Function getAuthentication() As String
        Overloads Function getCreationTime() As Long
        Overloads Function getId() As String
        Overloads Function getLastAccessedTime() As Long
        Overloads Function getOrder() As OrderInterface
        Overloads Function getPassword() As String
        Overloads Function getPaymentMethod() As String
        Overloads Function getRole() As UserRole
        Overloads Function getStoreName() As String
        Overloads Function getTimeout() As String
        Overloads Function getUserName() As String
        Overloads Function getWebAppPath() As String
        Overloads Sub removeBasket()
        Overloads Sub setAttempts(ByVal value As Object)
        Overloads Sub setAuthenticated()
        Overloads Sub setAuthenticated(ByVal value As Boolean)
        Overloads Sub setPassword(ByVal password As String)
        Overloads Sub setPaymentMethod(ByVal value As String)
        Overloads Sub setRole(ByVal aRole As UserRole)
        Overloads Sub setStoreName(ByVal value As String)
        Overloads Sub setTimeout(ByVal value As String)
        Overloads Sub setUserName(ByVal userName As String)
    End Interface

End Namespace

