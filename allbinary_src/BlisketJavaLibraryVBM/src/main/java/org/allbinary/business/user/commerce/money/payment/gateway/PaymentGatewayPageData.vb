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

    Public Class PaymentGatewayPageData
        Public f_MAKEPAYMENT As String
        Public f_CHECKOUT As String
        Public f_SHIPPING As String
        Public f_SHIPPINGADDRESS As String
        Public f_SHIPPINGADDRESSACTION As String
        Public f_BILLINGADDRESS As String
        Public f_PAYMENT As String
        Public f_AUTHORIZE As String
        Public f_FINISH As String
        Public Const f_EXTENSION As String = ".jsp"
        Public Shared f_NAME As String
        Public Const f_FORWARDMAKEPAYMENT As String = "MakePayment.jsp"
        Public Shared f_PAYMENTOPTIONS As String
        Public Shared f_STARTCHECKOUT As String

        Shared Sub New()
            PaymentGatewayPageData.f_NAME = StringUtil.getInstance().f_EMPTY_STRING
            PaymentGatewayPageData.f_PAYMENTOPTIONS = "PaymentOptions" & JR.str(PaymentGatewayPageData.f_EXTENSION)
            PaymentGatewayPageData.f_STARTCHECKOUT = "StartCheckout" & JR.str(PaymentGatewayPageData.f_EXTENSION)
        End Sub
    

        Public Sub New(ByVal location As String, ByVal paymentMethod As String)
        Dim paymentMethodString As String = JR.str(PaymentGatewayPageData.f_NAME) & JR.str(paymentMethod)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(location)
        stringBuffer.append("MakePayment")
        stringBuffer.append(PaymentGatewayPageData.f_EXTENSION)
        Me.f_MAKEPAYMENT = JR.toString(stringBuffer)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(paymentMethodString)
        stringBuffer.append("Checkout")
        stringBuffer.append(PaymentGatewayPageData.f_EXTENSION)
        Me.f_CHECKOUT = JR.toString(stringBuffer)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(paymentMethodString)
        stringBuffer.append("Shipping")
        stringBuffer.append(PaymentGatewayPageData.f_EXTENSION)
        Me.f_SHIPPING = JR.toString(stringBuffer)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(paymentMethodString)
        stringBuffer.append("ShippingAddress")
        stringBuffer.append(PaymentGatewayPageData.f_EXTENSION)
        Me.f_SHIPPINGADDRESS = JR.toString(stringBuffer)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(paymentMethodString)
        stringBuffer.append("ShippingAddressAction")
        stringBuffer.append(PaymentGatewayPageData.f_EXTENSION)
        Me.f_SHIPPINGADDRESSACTION = JR.toString(stringBuffer)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(paymentMethodString)
        stringBuffer.append("BillingAddress")
        stringBuffer.append(PaymentGatewayPageData.f_EXTENSION)
        Me.f_BILLINGADDRESS = JR.toString(stringBuffer)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(paymentMethodString)
        stringBuffer.append("Payment")
        stringBuffer.append(PaymentGatewayPageData.f_EXTENSION)
        Me.f_PAYMENT = JR.toString(stringBuffer)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(paymentMethodString)
        stringBuffer.append("Authorize")
        stringBuffer.append(PaymentGatewayPageData.f_EXTENSION)
        Me.f_AUTHORIZE = JR.toString(stringBuffer)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(paymentMethodString)
        stringBuffer.append("PaymentFinish")
        stringBuffer.append(PaymentGatewayPageData.f_EXTENSION)
        Me.f_FINISH = JR.toString(stringBuffer)
        End Sub
    End Class

End Namespace

