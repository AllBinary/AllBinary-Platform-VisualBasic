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

    Public Class PaymentGatewayData
        Public f_key As String
        Public Const f_CRYPTNUM As Integer = 5
        Public Shared f_ID As PaymentGatewayData
        Public Shared f_NAME As PaymentGatewayData
        Public Shared f_VALUE As PaymentGatewayData
        Public Shared f_PAYMENTTRANSACTIONINTERFACEFACTORYINTERFACE As PaymentGatewayData
        Public Shared f_PAYMENTPROCESSORINTERFACEFACTORYINTERFACE As PaymentGatewayData
        Public Shared f_MODE As PaymentGatewayData
        Public Shared f_SERVERPROTOCOL As PaymentGatewayData
        Public Shared f_SERVER As PaymentGatewayData
        Public Shared f_SERVERPORT As PaymentGatewayData
        Public Shared f_SERVERPATH As PaymentGatewayData
        Public Shared f_TESTPROTOCOL As PaymentGatewayData
        Public Shared f_TESTSERVER As PaymentGatewayData
        Public Shared f_TESTPORT As PaymentGatewayData
        Public Shared f_TESTPATH As PaymentGatewayData
        Public Shared f_TIMEOUT As PaymentGatewayData
        Public Shared f_PROXYPROTOCOL As PaymentGatewayData
        Public Shared f_PROXYSERVER As PaymentGatewayData
        Public Shared f_PROXYPATH As PaymentGatewayData
        Public Shared f_PROXYUSERNAME As PaymentGatewayData
        Public Shared f_PROXYPASSWORD As PaymentGatewayData
        Public Shared f_PROXYPORT As PaymentGatewayData
        Public Shared f_PROXYTIMEOUT As PaymentGatewayData
        Public Shared f_SPECIAL1 As PaymentGatewayData
        Public Shared f_SPECIAL2 As PaymentGatewayData
        Public Shared f_SPECIAL3 As PaymentGatewayData
        Public Shared f_SPECIAL4 As PaymentGatewayData
        Public Shared f_SPECIAL5 As PaymentGatewayData
        Public Shared f_SPECIAL6 As PaymentGatewayData
        Public Shared f_SPECIAL7 As PaymentGatewayData
        Public Shared f_SPECIAL8 As PaymentGatewayData
        Public Shared f_SPECIAL9 As PaymentGatewayData

        Shared Sub New()
            PaymentGatewayData.f_ID = New PaymentGatewayData("PAYMENTGATEWAY_ID")
            PaymentGatewayData.f_NAME = New PaymentGatewayData("PAYMENTGATEWAY_NAME")
            PaymentGatewayData.f_VALUE = New PaymentGatewayData("PAYMENTGATEWAY_VALUE")
            PaymentGatewayData.f_PAYMENTTRANSACTIONINTERFACEFACTORYINTERFACE = New PaymentGatewayData("PAYMENTGATEWAY_PAYMENTTRANSACTIONINTERFACEFACTORYINTERFACE")
            PaymentGatewayData.f_PAYMENTPROCESSORINTERFACEFACTORYINTERFACE = New PaymentGatewayData("PAYMENTGATEWAY_PAYMENTPROCESSORINTERFACEFACTORYINTERFACE")
            PaymentGatewayData.f_MODE = New PaymentGatewayData("MODE")
            PaymentGatewayData.f_SERVERPROTOCOL = New PaymentGatewayData("SERVERPROTOCOL")
            PaymentGatewayData.f_SERVER = New PaymentGatewayData("SERVER")
            PaymentGatewayData.f_SERVERPORT = New PaymentGatewayData("SERVERPORT")
            PaymentGatewayData.f_SERVERPATH = New PaymentGatewayData("SERVERPATH")
            PaymentGatewayData.f_TESTPROTOCOL = New PaymentGatewayData("TESTSERVERPROTOCOL")
            PaymentGatewayData.f_TESTSERVER = New PaymentGatewayData("TESTSERVER")
            PaymentGatewayData.f_TESTPORT = New PaymentGatewayData("TESTPORT")
            PaymentGatewayData.f_TESTPATH = New PaymentGatewayData("TESTSERVERPATH")
            PaymentGatewayData.f_TIMEOUT = New PaymentGatewayData("TIMEOUT")
            PaymentGatewayData.f_PROXYPROTOCOL = New PaymentGatewayData("PROXYPROTOCOL")
            PaymentGatewayData.f_PROXYSERVER = New PaymentGatewayData("PROXYSERVER")
            PaymentGatewayData.f_PROXYPATH = New PaymentGatewayData("PROXYPATH")
            PaymentGatewayData.f_PROXYUSERNAME = New PaymentGatewayData("PROXYUSERNAME")
            PaymentGatewayData.f_PROXYPASSWORD = New PaymentGatewayData("PROXYPASSWORD")
            PaymentGatewayData.f_PROXYPORT = New PaymentGatewayData("PROXYPORT")
            PaymentGatewayData.f_PROXYTIMEOUT = New PaymentGatewayData("PROXYTIMEOUT")
            PaymentGatewayData.f_SPECIAL1 = New PaymentGatewayData("SPECIAL1")
            PaymentGatewayData.f_SPECIAL2 = New PaymentGatewayData("SPECIAL2")
            PaymentGatewayData.f_SPECIAL3 = New PaymentGatewayData("SPECIAL3")
            PaymentGatewayData.f_SPECIAL4 = New PaymentGatewayData("SPECIAL4")
            PaymentGatewayData.f_SPECIAL5 = New PaymentGatewayData("SPECIAL5")
            PaymentGatewayData.f_SPECIAL6 = New PaymentGatewayData("SPECIAL6")
            PaymentGatewayData.f_SPECIAL7 = New PaymentGatewayData("SPECIAL7")
            PaymentGatewayData.f_SPECIAL8 = New PaymentGatewayData("SPECIAL8")
            PaymentGatewayData.f_SPECIAL9 = New PaymentGatewayData("SPECIAL9")
        End Sub
    

        Public Sub New(ByVal value As String)
        Me.f_key = value
        End Sub
    

        Public Overrides Function ToString() As String
        Return Me.f_key
        End Function
    End Class

End Namespace

