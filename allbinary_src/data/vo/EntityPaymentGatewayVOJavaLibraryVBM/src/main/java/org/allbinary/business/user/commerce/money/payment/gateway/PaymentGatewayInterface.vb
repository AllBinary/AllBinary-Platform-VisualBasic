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

    Public Interface PaymentGatewayInterface
        Inherits TableMappingInterface
        Overloads Function getEnable() As String
        Overloads Function getStoreName() As String
        Overloads Function getName() As String
        Overloads Function getPaymentMethod() As String
        Overloads Function getMode() As String
        Overloads Function getTestProtocol() As String
        Overloads Function getTestServer() As String
        Overloads Function getTestPort() As String
        Overloads Function getTestPath() As String
        Overloads Function getServerProtocol() As String
        Overloads Function getServer() As String
        Overloads Function getServerPort() As String
        Overloads Function getServerPath() As String
        Overloads Function getUserName() As String
        Overloads Function getPassword() As String
        Overloads Function getProxyProtocol() As String
        Overloads Function getProxyServer() As String
        Overloads Function getProxyPath() As String
        Overloads Function getProxyPort() As String
        Overloads Function getProxyUserName() As String
        Overloads Function getProxyPassword() As String
        Overloads Function getTimeout() As String
        Overloads Function getProxyTimeout() As String
        Overloads Function getSpecial1() As String
        Overloads Function getSpecial2() As String
        Overloads Function getSpecial3() As String
        Overloads Function getSpecial4() As String
        Overloads Function getSpecial5() As String
        Overloads Function getSpecial6() As String
        Overloads Function getSpecial7() As String
        Overloads Function getSpecial8() As String
        Overloads Function getSpecial9() As String
        Overloads Function getLastModified() As String
        Overloads Function getTimeEntered() As String
        Overloads Sub setEnable(ByVal value As String)
        Overloads Sub setStoreName(ByVal value As String)
        Overloads Sub setName(ByVal value As String)
        Overloads Sub setPaymentMethod(ByVal value As String)
        Overloads Sub setMode(ByVal value As String)
        Overloads Sub setTestProtocol(ByVal value As String)
        Overloads Sub setTestServer(ByVal value As String)
        Overloads Sub setTestPort(ByVal value As String)
        Overloads Sub setTestPath(ByVal value As String)
        Overloads Sub setServerProtocol(ByVal value As String)
        Overloads Sub setServer(ByVal value As String)
        Overloads Sub setServerPort(ByVal value As String)
        Overloads Sub setServerPath(ByVal value As String)
        Overloads Sub setUserName(ByVal value As String)
        Overloads Sub setPassword(ByVal value As String)
        Overloads Sub setProxyProtocol(ByVal value As String)
        Overloads Sub setProxyServer(ByVal value As String)
        Overloads Sub setProxyPath(ByVal value As String)
        Overloads Sub setProxyPort(ByVal value As String)
        Overloads Sub setProxyUserName(ByVal value As String)
        Overloads Sub setProxyPassword(ByVal value As String)
        Overloads Sub setTimeout(ByVal value As String)
        Overloads Sub setProxyTimeout(ByVal value As String)
        Overloads Sub setSpecial1(ByVal value As String)
        Overloads Sub setSpecial2(ByVal value As String)
        Overloads Sub setSpecial3(ByVal value As String)
        Overloads Sub setSpecial4(ByVal value As String)
        Overloads Sub setSpecial5(ByVal value As String)
        Overloads Sub setSpecial6(ByVal value As String)
        Overloads Sub setSpecial7(ByVal value As String)
        Overloads Sub setSpecial8(ByVal value As String)
        Overloads Sub setSpecial9(ByVal value As String)
        Overloads Sub setLastModified(ByVal value As String)
        Overloads Sub setTimeEntered(ByVal value As String)
        Overloads Function toHashMap(ByVal isEncrypted As Boolean) As HashMap
        Overloads Function toVector(ByVal isEncrypted As Boolean) As BasicArrayList
    End Interface

End Namespace

