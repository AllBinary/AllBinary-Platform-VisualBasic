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

    Public Class PaymentGateway
        Implements PaymentGatewayInterface
        Public f_storeName As String
        Public f_name As String
        Public f_enable As String
        Public f_paymentMethod As String
        Public f_mode As String
        Public f_testProtocol As String
        Public f_testServer As String
        Public f_testPort As String
        Public f_testPath As String
        Public f_serverProtocol As String
        Public f_server As String
        Public f_serverPort As String
        Public f_serverPath As String
        Public f_timeout As String
        Public f_userName As String
        Public f_password As String
        Public f_proxyProtocol As String
        Public f_proxyServer As String
        Public f_proxyPort As String
        Public f_proxyPath As String
        Public f_proxyUserName As String
        Public f_proxyPassword As String
        Public f_proxyTimeout As String
        Public f_special1 As String
        Public f_special2 As String
        Public f_special3 As String
        Public f_special4 As String
        Public f_special5 As String
        Public f_special6 As String
        Public f_special7 As String
        Public f_special8 As String
        Public f_special9 As String
        Public f_lastModified As String
        Public f_timeEntered As String
    

        Public Sub New(ByVal hashMap As HashMap)
        Me.getFormData(hashMap)
        End Sub
    

        Public Overridable Overloads Sub getFormData(ByVal hashMap As HashMap)
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim empty As String = stringUtil_.f_EMPTY_STRING
        Me.f_storeName = CType(hashMap.[get](JR.toString(StoreFrontData.getInstance().f_NAME)), String)
        Me.f_name = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_NAME)), String)
        Me.f_enable = stringUtil_.getNonNull(CType(hashMap.[get](JString.toString(EntryData.getInstance().f_ENABLE)), String))
        Me.f_paymentMethod = stringUtil_.getNonNull(CType(hashMap.[get](JString.toString(PaymentData.f_METHOD)), String))
        Me.f_mode = stringUtil_.getNonNull(CType(hashMap.[get](JR.toString(PaymentGatewayData.f_MODE)), String))
        Me.f_testProtocol = stringUtil_.getNonNull(CType(hashMap.[get](JR.toString(PaymentGatewayData.f_TESTPROTOCOL)), String))
        Me.f_testServer = stringUtil_.getNonNull(CType(hashMap.[get](JR.toString(PaymentGatewayData.f_TESTSERVER)), String))
        Me.f_testPort = stringUtil_.getNonNull(CType(hashMap.[get](JR.toString(PaymentGatewayData.f_TESTPORT)), String))
        Me.f_testPath = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_TESTPATH)), String)
        If Me.f_testPath Is Nothing Then
        Me.f_testPath = empty
        End If
        Me.f_serverProtocol = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_SERVERPROTOCOL)), String)
        If Me.f_serverProtocol Is Nothing Then
        Me.f_serverProtocol = empty
        End If
        Me.f_server = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_SERVER)), String)
        If Me.f_server Is Nothing Then
        Me.f_server = empty
        End If
        Me.f_serverPort = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_SERVERPORT)), String)
        If Me.f_serverPort Is Nothing Then
        Me.f_serverPort = empty
        End If
        Me.f_serverPath = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_SERVERPATH)), String)
        If Me.f_serverPath Is Nothing Then
        Me.f_serverPath = empty
        End If
        Me.f_userName = CType(hashMap.[get](JString.toString(UserData.f_USERNAME)), String)
        If Me.f_userName Is Nothing Then
        Me.f_userName = empty
        End If
        Me.f_password = CType(hashMap.[get](JString.toString(UserData.f_PASSWORD)), String)
        If Me.f_password Is Nothing Then
        Me.f_password = empty
        End If
        Me.f_timeout = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_TIMEOUT)), String)
        If Me.f_timeout Is Nothing Then
        Me.f_timeout = empty
        End If
        Me.f_proxyProtocol = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_PROXYPROTOCOL)), String)
        If Me.f_proxyProtocol Is Nothing Then
        Me.f_proxyProtocol = empty
        End If
        Me.f_proxyServer = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_PROXYSERVER)), String)
        If Me.f_proxyServer Is Nothing Then
        Me.f_proxyServer = empty
        End If
        Me.f_proxyPort = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_PROXYPORT)), String)
        If Me.f_proxyPort Is Nothing Then
        Me.f_proxyPort = empty
        End If
        Me.f_proxyPath = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_PROXYPATH)), String)
        If Me.f_proxyPath Is Nothing Then
        Me.f_proxyPath = empty
        End If
        Me.f_proxyUserName = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_PROXYUSERNAME)), String)
        If Me.f_proxyUserName Is Nothing Then
        Me.f_proxyUserName = empty
        End If
        Me.f_proxyPassword = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_PROXYPASSWORD)), String)
        If Me.f_proxyPassword Is Nothing Then
        Me.f_proxyPassword = empty
        End If
        Me.f_proxyTimeout = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_PROXYTIMEOUT)), String)
        If Me.f_proxyTimeout Is Nothing Then
        Me.f_proxyTimeout = empty
        End If
        Me.f_special1 = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_SPECIAL1)), String)
        If Me.f_special1 Is Nothing Then
        Me.f_special1 = empty
        End If
        Me.f_special2 = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_SPECIAL2)), String)
        If Me.f_special2 Is Nothing Then
        Me.f_special2 = empty
        End If
        Me.f_special3 = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_SPECIAL3)), String)
        If Me.f_special3 Is Nothing Then
        Me.f_special3 = empty
        End If
        Me.f_special4 = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_SPECIAL4)), String)
        If Me.f_special4 Is Nothing Then
        Me.f_special4 = empty
        End If
        Me.f_special5 = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_SPECIAL5)), String)
        If Me.f_special5 Is Nothing Then
        Me.f_special5 = empty
        End If
        Me.f_special6 = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_SPECIAL6)), String)
        If Me.f_special6 Is Nothing Then
        Me.f_special6 = empty
        End If
        Me.f_special7 = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_SPECIAL7)), String)
        If Me.f_special7 Is Nothing Then
        Me.f_special7 = empty
        End If
        Me.f_special8 = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_SPECIAL8)), String)
        If Me.f_special8 Is Nothing Then
        Me.f_special8 = empty
        End If
        Me.f_special9 = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_SPECIAL9)), String)
        If Me.f_special9 Is Nothing Then
        Me.f_special9 = empty
        End If
        Me.f_lastModified = CType(hashMap.[get](JString.toString(EntryData.getInstance().f_LASTMODIFIED)), String)
        If Me.f_lastModified Is Nothing Then
        Me.f_lastModified = empty
        End If
        Me.f_timeEntered = CType(hashMap.[get](JString.toString(EntryData.getInstance().f_TIMECREATED)), String)
        If Me.f_timeEntered Is Nothing Then
        Me.f_timeEntered = empty
        End If
        End Sub
    

        Public Overridable Overloads Function getStoreName() As String
        Return Me.f_storeName
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function getEnable() As String
        Return Me.f_enable
        End Function
    

        Public Overridable Overloads Function getPaymentMethod() As String
        Return Me.f_paymentMethod
        End Function
    

        Public Overridable Overloads Function getMode() As String
        Return Me.f_mode
        End Function
    

        Public Overridable Overloads Function getTestProtocol() As String
        Return Me.f_testProtocol
        End Function
    

        Public Overridable Overloads Function getTestServer() As String
        Return Me.f_testServer
        End Function
    

        Public Overridable Overloads Function getTestPort() As String
        Return Me.f_testPort
        End Function
    

        Public Overridable Overloads Function getTestPath() As String
        Return Me.f_testPath
        End Function
    

        Public Overridable Overloads Function getServerProtocol() As String
        Return Me.f_serverProtocol
        End Function
    

        Public Overridable Overloads Function getServer() As String
        Return Me.f_server
        End Function
    

        Public Overridable Overloads Function getServerPort() As String
        Return Me.f_serverPort
        End Function
    

        Public Overridable Overloads Function getServerPath() As String
        Return Me.f_serverPath
        End Function
    

        Public Overridable Overloads Function getUserName() As String
        Return Me.f_userName
        End Function
    

        Public Overridable Overloads Function getPassword() As String
        Return Me.f_password
        End Function
    

        Public Overridable Overloads Function getProxyProtocol() As String
        Return Me.f_proxyProtocol
        End Function
    

        Public Overridable Overloads Function getProxyServer() As String
        Return Me.f_proxyServer
        End Function
    

        Public Overridable Overloads Function getProxyPath() As String
        Return Me.f_proxyPath
        End Function
    

        Public Overridable Overloads Function getProxyPort() As String
        Return Me.f_proxyPort
        End Function
    

        Public Overridable Overloads Function getProxyUserName() As String
        Return Me.f_proxyUserName
        End Function
    

        Public Overridable Overloads Function getProxyPassword() As String
        Return Me.f_proxyPassword
        End Function
    

        Public Overridable Overloads Function getTimeout() As String
        Return Me.f_timeout
        End Function
    

        Public Overridable Overloads Function getProxyTimeout() As String
        Return Me.f_proxyTimeout
        End Function
    

        Public Overridable Overloads Function getSpecial1() As String
        Return Me.f_special1
        End Function
    

        Public Overridable Overloads Function getSpecial2() As String
        Return Me.f_special2
        End Function
    

        Public Overridable Overloads Function getSpecial3() As String
        Return Me.f_special3
        End Function
    

        Public Overridable Overloads Function getSpecial4() As String
        Return Me.f_special4
        End Function
    

        Public Overridable Overloads Function getSpecial5() As String
        Return Me.f_special5
        End Function
    

        Public Overridable Overloads Function getSpecial6() As String
        Return Me.f_special6
        End Function
    

        Public Overridable Overloads Function getSpecial7() As String
        Return Me.f_special7
        End Function
    

        Public Overridable Overloads Function getSpecial8() As String
        Return Me.f_special8
        End Function
    

        Public Overridable Overloads Function getSpecial9() As String
        Return Me.f_special9
        End Function
    

        Public Overridable Overloads Function getLastModified() As String
        Return Me.f_lastModified
        End Function
    

        Public Overridable Overloads Function getTimeEntered() As String
        Return Me.f_timeEntered
        End Function
    

        Public Overridable Overloads Sub setEnable(ByVal value As String)
        Me.f_enable = value
        End Sub
    

        Public Overridable Overloads Sub setStoreName(ByVal value As String)
        Me.f_storeName = value
        End Sub
    

        Public Overridable Overloads Sub setName(ByVal value As String)
        Me.f_name = value
        End Sub
    

        Public Overridable Overloads Sub setPaymentMethod(ByVal value As String)
        Me.f_paymentMethod = value
        End Sub
    

        Public Overridable Overloads Sub setMode(ByVal value As String)
        Me.f_mode = value
        End Sub
    

        Public Overridable Overloads Sub setTestProtocol(ByVal value As String)
        Me.f_testProtocol = value
        End Sub
    

        Public Overridable Overloads Sub setTestServer(ByVal value As String)
        Me.f_testServer = value
        End Sub
    

        Public Overridable Overloads Sub setTestPort(ByVal value As String)
        Me.f_testPort = value
        End Sub
    

        Public Overridable Overloads Sub setTestPath(ByVal value As String)
        Me.f_testPath = value
        End Sub
    

        Public Overridable Overloads Sub setServerProtocol(ByVal value As String)
        Me.f_serverProtocol = value
        End Sub
    

        Public Overridable Overloads Sub setServer(ByVal value As String)
        Me.f_server = value
        End Sub
    

        Public Overridable Overloads Sub setServerPort(ByVal value As String)
        Me.f_serverPort = value
        End Sub
    

        Public Overridable Overloads Sub setServerPath(ByVal value As String)
        Me.f_serverPath = value
        End Sub
    

        Public Overridable Overloads Sub setTimeout(ByVal value As String)
        Me.f_timeout = value
        End Sub
    

        Public Overridable Overloads Sub setUserName(ByVal value As String)
        Me.f_userName = value
        End Sub
    

        Public Overridable Overloads Sub setPassword(ByVal value As String)
        Me.f_password = value
        End Sub
    

        Public Overridable Overloads Sub setProxyProtocol(ByVal value As String)
        Me.f_proxyProtocol = value
        End Sub
    

        Public Overridable Overloads Sub setProxyServer(ByVal value As String)
        Me.f_proxyServer = value
        End Sub
    

        Public Overridable Overloads Sub setProxyPort(ByVal value As String)
        Me.f_proxyPort = value
        End Sub
    

        Public Overridable Overloads Sub setProxyPath(ByVal value As String)
        Me.f_proxyPath = value
        End Sub
    

        Public Overridable Overloads Sub setProxyUserName(ByVal value As String)
        Me.f_proxyUserName = value
        End Sub
    

        Public Overridable Overloads Sub setProxyPassword(ByVal value As String)
        Me.f_proxyPassword = value
        End Sub
    

        Public Overridable Overloads Sub setProxyTimeout(ByVal value As String)
        Me.f_proxyTimeout = value
        End Sub
    

        Public Overridable Overloads Sub setSpecial1(ByVal value As String)
        Me.f_special1 = value
        End Sub
    

        Public Overridable Overloads Sub setSpecial2(ByVal value As String)
        Me.f_special2 = value
        End Sub
    

        Public Overridable Overloads Sub setSpecial3(ByVal value As String)
        Me.f_special3 = value
        End Sub
    

        Public Overridable Overloads Sub setSpecial4(ByVal value As String)
        Me.f_special4 = value
        End Sub
    

        Public Overridable Overloads Sub setSpecial5(ByVal value As String)
        Me.f_special5 = value
        End Sub
    

        Public Overridable Overloads Sub setSpecial6(ByVal value As String)
        Me.f_special6 = value
        End Sub
    

        Public Overridable Overloads Sub setSpecial7(ByVal value As String)
        Me.f_special7 = value
        End Sub
    

        Public Overridable Overloads Sub setSpecial8(ByVal value As String)
        Me.f_special8 = value
        End Sub
    

        Public Overridable Overloads Sub setSpecial9(ByVal value As String)
        Me.f_special9 = value
        End Sub
    

        Public Overridable Overloads Sub setLastModified(ByVal value As String)
        Me.f_lastModified = value
        End Sub
    

        Public Overridable Overloads Sub setTimeEntered(ByVal value As String)
        Me.f_timeEntered = value
        End Sub
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Return Me.toHashMap(True)
        End Function
    

        Public Overridable Overloads Function toHashMap(ByVal isEncrypted As Boolean) As HashMap
        Dim paymentGatewayHashMap As HashMap = StdUtil.getInstance().createHashMap()
        paymentGatewayHashMap.put(EntryData.getInstance().f_ENABLE, Me.f_enable)
        paymentGatewayHashMap.put(JR.toString(StoreFrontData.getInstance().f_NAME), Me.f_storeName)
        paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_NAME), Me.getName())
        paymentGatewayHashMap.put(JString.toString(PaymentData.f_METHOD), Me.f_paymentMethod)
        paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_MODE), Me.f_mode)
        paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_TESTPROTOCOL), Me.f_testProtocol)
        paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_TESTSERVER), Me.f_testServer)
        paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_TESTPORT), Me.f_testPort)
        paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_TESTPATH), Me.f_testPath)
        paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SERVERPROTOCOL), Me.f_serverProtocol)
        paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SERVER), Me.f_server)
        paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SERVERPORT), Me.f_serverPort)
        paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SERVERPATH), Me.f_serverPath)
        If isEncrypted Then
            Dim superCrypt_ As SuperCrypt = New SuperCrypt(PaymentGatewayData.f_CRYPTNUM)
            paymentGatewayHashMap.put(JString.toString(UserData.f_USERNAME), superCrypt_.encrypt(Me.f_userName))
            paymentGatewayHashMap.put(JString.toString(UserData.f_PASSWORD), superCrypt_.encrypt(Me.f_password))
        Else
            paymentGatewayHashMap.put(JString.toString(UserData.f_USERNAME), Me.f_userName)
            paymentGatewayHashMap.put(JString.toString(UserData.f_PASSWORD), Me.f_password)
        End If
        paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_TIMEOUT), Me.f_timeout)
        paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_PROXYPROTOCOL), Me.f_proxyProtocol)
        paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_PROXYSERVER), Me.f_proxyServer)
        paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_PROXYPORT), Me.f_proxyPort)
        paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_PROXYPATH), Me.f_proxyPath)
        paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_PROXYUSERNAME), Me.f_proxyUserName)
        paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_PROXYPASSWORD), Me.f_proxyPassword)
        paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_PROXYTIMEOUT), Me.f_proxyTimeout)
        If isEncrypted Then
            Dim superCrypt_ As SuperCrypt = New SuperCrypt(PaymentGatewayData.f_CRYPTNUM)
            paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL1), superCrypt_.encrypt(Me.f_special1))
            paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL2), superCrypt_.encrypt(Me.f_special2))
            paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL3), superCrypt_.encrypt(Me.f_special3))
            paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL4), superCrypt_.encrypt(Me.f_special4))
            paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL5), superCrypt_.encrypt(Me.f_special5))
            paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL6), superCrypt_.encrypt(Me.f_special6))
            paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL7), superCrypt_.encrypt(Me.f_special7))
            paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL8), superCrypt_.encrypt(Me.f_special8))
        Else
            paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL1), Me.f_special1)
            paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL2), Me.f_special2)
            paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL3), Me.f_special3)
            paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL4), Me.f_special4)
            paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL5), Me.f_special5)
            paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL6), Me.f_special6)
            paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL7), Me.f_special7)
            paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL8), Me.f_special8)
            paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL9), Me.f_special9)
        End If
        paymentGatewayHashMap.put(JString.toString(EntryData.getInstance().f_LASTMODIFIED), Me.f_lastModified)
        Return paymentGatewayHashMap
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Return Me.toVector(True)
        End Function
    

        Public Overridable Overloads Function toVector(ByVal isEncrypted As Boolean) As BasicArrayList
        Dim updateVector As BasicArrayList = New BasicArrayListD()
        updateVector.add(Me.f_enable)
        updateVector.add(Me.f_storeName)
        updateVector.add(Me.getName())
        updateVector.add(Me.f_paymentMethod)
        updateVector.add(Me.f_mode)
        updateVector.add(Me.f_testProtocol)
        updateVector.add(Me.f_testServer)
        updateVector.add(Me.f_testPort)
        updateVector.add(Me.f_testPath)
        updateVector.add(Me.f_serverProtocol)
        updateVector.add(Me.f_server)
        updateVector.add(Me.f_serverPort)
        updateVector.add(Me.f_serverPath)
        If isEncrypted Then
            Dim superCrypt_ As SuperCrypt = New SuperCrypt(PaymentGatewayData.f_CRYPTNUM)
            updateVector.add(superCrypt_.encrypt(Me.f_userName))
            updateVector.add(superCrypt_.encrypt(Me.f_password))
        Else
            updateVector.add(Me.f_userName)
            updateVector.add(Me.f_password)
        End If
        updateVector.add(Me.f_timeout)
        updateVector.add(Me.f_proxyProtocol)
        updateVector.add(Me.f_proxyServer)
        updateVector.add(Me.f_proxyPort)
        updateVector.add(Me.f_proxyPath)
        updateVector.add(Me.f_proxyUserName)
        updateVector.add(Me.f_proxyPassword)
        updateVector.add(Me.f_proxyTimeout)
        If isEncrypted Then
            Dim superCrypt_ As SuperCrypt = New SuperCrypt(PaymentGatewayData.f_CRYPTNUM)
            updateVector.add(superCrypt_.encrypt(Me.f_special1))
            updateVector.add(superCrypt_.encrypt(Me.f_special2))
            updateVector.add(superCrypt_.encrypt(Me.f_special3))
            updateVector.add(superCrypt_.encrypt(Me.f_special4))
            updateVector.add(superCrypt_.encrypt(Me.f_special5))
            updateVector.add(superCrypt_.encrypt(Me.f_special6))
            updateVector.add(superCrypt_.encrypt(Me.f_special7))
            updateVector.add(superCrypt_.encrypt(Me.f_special8))
            updateVector.add(superCrypt_.encrypt(Me.f_special9))
        Else
            updateVector.add(Me.f_special1)
            updateVector.add(Me.f_special2)
            updateVector.add(Me.f_special3)
            updateVector.add(Me.f_special4)
            updateVector.add(Me.f_special5)
            updateVector.add(Me.f_special6)
            updateVector.add(Me.f_special7)
            updateVector.add(Me.f_special8)
            updateVector.add(Me.f_special9)
        End If
        Return updateVector
        End Function
    

        Public Overridable Overloads Function getKey() As Object
        Return CObj(New PaymentGatewayPrimaryKey(Me.getStoreName(), Me.getName()))
        End Function

        Private Function jimpl_PaymentGatewayInterface_getEnable_1() As String Implements PaymentGatewayInterface.getEnable
            Return Me.getEnable()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getStoreName_2() As String Implements PaymentGatewayInterface.getStoreName
            Return Me.getStoreName()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getName_3() As String Implements PaymentGatewayInterface.getName
            Return Me.getName()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getPaymentMethod_4() As String Implements PaymentGatewayInterface.getPaymentMethod
            Return Me.getPaymentMethod()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getMode_5() As String Implements PaymentGatewayInterface.getMode
            Return Me.getMode()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getTestProtocol_6() As String Implements PaymentGatewayInterface.getTestProtocol
            Return Me.getTestProtocol()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getTestServer_7() As String Implements PaymentGatewayInterface.getTestServer
            Return Me.getTestServer()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getTestPort_8() As String Implements PaymentGatewayInterface.getTestPort
            Return Me.getTestPort()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getTestPath_9() As String Implements PaymentGatewayInterface.getTestPath
            Return Me.getTestPath()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getServerProtocol_10() As String Implements PaymentGatewayInterface.getServerProtocol
            Return Me.getServerProtocol()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getServer_11() As String Implements PaymentGatewayInterface.getServer
            Return Me.getServer()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getServerPort_12() As String Implements PaymentGatewayInterface.getServerPort
            Return Me.getServerPort()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getServerPath_13() As String Implements PaymentGatewayInterface.getServerPath
            Return Me.getServerPath()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getUserName_14() As String Implements PaymentGatewayInterface.getUserName
            Return Me.getUserName()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getPassword_15() As String Implements PaymentGatewayInterface.getPassword
            Return Me.getPassword()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getProxyProtocol_16() As String Implements PaymentGatewayInterface.getProxyProtocol
            Return Me.getProxyProtocol()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getProxyServer_17() As String Implements PaymentGatewayInterface.getProxyServer
            Return Me.getProxyServer()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getProxyPath_18() As String Implements PaymentGatewayInterface.getProxyPath
            Return Me.getProxyPath()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getProxyPort_19() As String Implements PaymentGatewayInterface.getProxyPort
            Return Me.getProxyPort()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getProxyUserName_20() As String Implements PaymentGatewayInterface.getProxyUserName
            Return Me.getProxyUserName()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getProxyPassword_21() As String Implements PaymentGatewayInterface.getProxyPassword
            Return Me.getProxyPassword()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getTimeout_22() As String Implements PaymentGatewayInterface.getTimeout
            Return Me.getTimeout()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getProxyTimeout_23() As String Implements PaymentGatewayInterface.getProxyTimeout
            Return Me.getProxyTimeout()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getSpecial1_24() As String Implements PaymentGatewayInterface.getSpecial1
            Return Me.getSpecial1()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getSpecial2_25() As String Implements PaymentGatewayInterface.getSpecial2
            Return Me.getSpecial2()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getSpecial3_26() As String Implements PaymentGatewayInterface.getSpecial3
            Return Me.getSpecial3()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getSpecial4_27() As String Implements PaymentGatewayInterface.getSpecial4
            Return Me.getSpecial4()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getSpecial5_28() As String Implements PaymentGatewayInterface.getSpecial5
            Return Me.getSpecial5()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getSpecial6_29() As String Implements PaymentGatewayInterface.getSpecial6
            Return Me.getSpecial6()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getSpecial7_30() As String Implements PaymentGatewayInterface.getSpecial7
            Return Me.getSpecial7()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getSpecial8_31() As String Implements PaymentGatewayInterface.getSpecial8
            Return Me.getSpecial8()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getSpecial9_32() As String Implements PaymentGatewayInterface.getSpecial9
            Return Me.getSpecial9()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getLastModified_33() As String Implements PaymentGatewayInterface.getLastModified
            Return Me.getLastModified()
        End Function

        Private Function jimpl_PaymentGatewayInterface_getTimeEntered_34() As String Implements PaymentGatewayInterface.getTimeEntered
            Return Me.getTimeEntered()
        End Function

        Private Sub jimpl_PaymentGatewayInterface_setEnable_35(ByVal jp0 As String) Implements PaymentGatewayInterface.setEnable
            Me.setEnable(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setStoreName_36(ByVal jp0 As String) Implements PaymentGatewayInterface.setStoreName
            Me.setStoreName(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setName_37(ByVal jp0 As String) Implements PaymentGatewayInterface.setName
            Me.setName(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setPaymentMethod_38(ByVal jp0 As String) Implements PaymentGatewayInterface.setPaymentMethod
            Me.setPaymentMethod(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setMode_39(ByVal jp0 As String) Implements PaymentGatewayInterface.setMode
            Me.setMode(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setTestProtocol_40(ByVal jp0 As String) Implements PaymentGatewayInterface.setTestProtocol
            Me.setTestProtocol(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setTestServer_41(ByVal jp0 As String) Implements PaymentGatewayInterface.setTestServer
            Me.setTestServer(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setTestPort_42(ByVal jp0 As String) Implements PaymentGatewayInterface.setTestPort
            Me.setTestPort(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setTestPath_43(ByVal jp0 As String) Implements PaymentGatewayInterface.setTestPath
            Me.setTestPath(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setServerProtocol_44(ByVal jp0 As String) Implements PaymentGatewayInterface.setServerProtocol
            Me.setServerProtocol(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setServer_45(ByVal jp0 As String) Implements PaymentGatewayInterface.setServer
            Me.setServer(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setServerPort_46(ByVal jp0 As String) Implements PaymentGatewayInterface.setServerPort
            Me.setServerPort(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setServerPath_47(ByVal jp0 As String) Implements PaymentGatewayInterface.setServerPath
            Me.setServerPath(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setUserName_48(ByVal jp0 As String) Implements PaymentGatewayInterface.setUserName
            Me.setUserName(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setPassword_49(ByVal jp0 As String) Implements PaymentGatewayInterface.setPassword
            Me.setPassword(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setProxyProtocol_50(ByVal jp0 As String) Implements PaymentGatewayInterface.setProxyProtocol
            Me.setProxyProtocol(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setProxyServer_51(ByVal jp0 As String) Implements PaymentGatewayInterface.setProxyServer
            Me.setProxyServer(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setProxyPath_52(ByVal jp0 As String) Implements PaymentGatewayInterface.setProxyPath
            Me.setProxyPath(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setProxyPort_53(ByVal jp0 As String) Implements PaymentGatewayInterface.setProxyPort
            Me.setProxyPort(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setProxyUserName_54(ByVal jp0 As String) Implements PaymentGatewayInterface.setProxyUserName
            Me.setProxyUserName(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setProxyPassword_55(ByVal jp0 As String) Implements PaymentGatewayInterface.setProxyPassword
            Me.setProxyPassword(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setTimeout_56(ByVal jp0 As String) Implements PaymentGatewayInterface.setTimeout
            Me.setTimeout(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setProxyTimeout_57(ByVal jp0 As String) Implements PaymentGatewayInterface.setProxyTimeout
            Me.setProxyTimeout(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setSpecial1_58(ByVal jp0 As String) Implements PaymentGatewayInterface.setSpecial1
            Me.setSpecial1(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setSpecial2_59(ByVal jp0 As String) Implements PaymentGatewayInterface.setSpecial2
            Me.setSpecial2(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setSpecial3_60(ByVal jp0 As String) Implements PaymentGatewayInterface.setSpecial3
            Me.setSpecial3(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setSpecial4_61(ByVal jp0 As String) Implements PaymentGatewayInterface.setSpecial4
            Me.setSpecial4(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setSpecial5_62(ByVal jp0 As String) Implements PaymentGatewayInterface.setSpecial5
            Me.setSpecial5(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setSpecial6_63(ByVal jp0 As String) Implements PaymentGatewayInterface.setSpecial6
            Me.setSpecial6(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setSpecial7_64(ByVal jp0 As String) Implements PaymentGatewayInterface.setSpecial7
            Me.setSpecial7(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setSpecial8_65(ByVal jp0 As String) Implements PaymentGatewayInterface.setSpecial8
            Me.setSpecial8(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setSpecial9_66(ByVal jp0 As String) Implements PaymentGatewayInterface.setSpecial9
            Me.setSpecial9(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setLastModified_67(ByVal jp0 As String) Implements PaymentGatewayInterface.setLastModified
            Me.setLastModified(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayInterface_setTimeEntered_68(ByVal jp0 As String) Implements PaymentGatewayInterface.setTimeEntered
            Me.setTimeEntered(jp0)
        End Sub

        Private Function jimpl_PaymentGatewayInterface_toHashMap_69(ByVal jp0 As Boolean) As HashMap Implements PaymentGatewayInterface.toHashMap
            Return Me.toHashMap(jp0)
        End Function

        Private Function jimpl_PaymentGatewayInterface_toVector_70(ByVal jp0 As Boolean) As BasicArrayList Implements PaymentGatewayInterface.toVector
            Return Me.toVector(jp0)
        End Function

        Private Function jimpl_TableMappingInterface_getKey_1() As Object Implements TableMappingInterface.getKey
            Return Me.getKey()
        End Function

        Private Function jimpl_TableMappingInterface_toVector_2() As BasicArrayList Implements TableMappingInterface.toVector
            Return Me.toVector()
        End Function

        Private Function jimpl_TableMappingInterface_toHashMap_3() As HashMap Implements TableMappingInterface.toHashMap
            Return Me.toHashMap()
        End Function
    End Class

End Namespace

