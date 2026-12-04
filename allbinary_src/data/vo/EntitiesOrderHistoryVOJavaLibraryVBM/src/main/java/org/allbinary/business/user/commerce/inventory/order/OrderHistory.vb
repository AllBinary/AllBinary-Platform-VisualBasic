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

    Public Class OrderHistory
        Inherits Order
        Implements OrderHistoryInterface
        Public f_userName As String
        Public f_shippingAddress As StreetAddress
        Public f_billingAddress As StreetAddress
        Public f_payment As Payment
        Public f_shipDate As String
        Public f_orderDate As String
        Public f_transDate As String
        Public f_cancelDate As String
        Public f_status As String
        Public f_subTotal As Money
        Public f_shippingCost As Money
        Public f_taxes As Money
        Public f_total As Money
    

        Public Sub New(ByVal basketInterface_ As BasketInterface)
            MyBase.New(basketInterface_)
        
        End Sub
    

        Public Sub New(ByVal basketInterface_ As BasketInterface, ByVal orderHistory_ As OrderHistory)
            MyBase.New(orderHistory_.getStoreName(), basketInterface_, orderHistory_.getId(), orderHistory_.getShippingMethod(), orderHistory_.getSpecial(), orderHistory_.getPaymentMethod())
        
        Me.f_userName = orderHistory_.getUserName()
        Me.f_shippingAddress = orderHistory_.getShippingAddress()
        Me.f_billingAddress = orderHistory_.getBillingAddress()
        Me.f_payment = orderHistory_.getPaymentInfo()
        Me.f_shipDate = orderHistory_.getShipDate()
        Me.f_orderDate = orderHistory_.getOrderDate()
        Me.f_transDate = orderHistory_.getTransDate()
        Me.f_cancelDate = orderHistory_.getCancelDate()
        Me.f_status = orderHistory_.getStatus()
        Me.f_subTotal = orderHistory_.getSubTotal()
        Me.f_shippingCost = orderHistory_.getShippingCost()
        Me.f_taxes = orderHistory_.getTaxes()
        Me.f_total = orderHistory_.getTotal()
        MyBase.setUserComments(CType(orderHistory_.getUserComments(), String))
        MyBase.setUserCancelComments(CType(orderHistory_.getUserCancelComments(), String))
        MyBase.setStoreComments(CType(orderHistory_.getStoreComments(), String))
        MyBase.setStoreCancelComments(CType(orderHistory_.getStoreCancelComments(), String))
        End Sub
    

        Public Sub New(ByVal basketInterface_ As BasketInterface, ByVal orderHistoryHashMap As HashMap)
            MyBase.New(CType(orderHistoryHashMap.[get](StoreFrontData.getInstance().f_NAME), String), basketInterface_, CType(orderHistoryHashMap.[get](OrderData.f_ID), String), CType(orderHistoryHashMap.[get](ShippingMethodData.f_NAME), String), CType(orderHistoryHashMap.[get](EntryData.getInstance().f_SPECIAL), String), CType(orderHistoryHashMap.[get](PaymentData.f_METHOD), String))
        
        Me.f_shippingAddress = New StreetAddress(CType(orderHistoryHashMap.[get](ShippingAddressData.f_NAME), String), CType(orderHistoryHashMap.[get](ShippingAddressData.f_STREET), String), CType(orderHistoryHashMap.[get](ShippingAddressData.f_CITY), String), CType(orderHistoryHashMap.[get](ShippingAddressData.f_STATE), String), CType(orderHistoryHashMap.[get](ShippingAddressData.f_CODE), String), CType(orderHistoryHashMap.[get](ShippingAddressData.f_COUNTRY), String))
        Me.f_billingAddress = New StreetAddress(CType(orderHistoryHashMap.[get](BillingAddressData.f_NAME), String), CType(orderHistoryHashMap.[get](BillingAddressData.f_STREET), String), CType(orderHistoryHashMap.[get](BillingAddressData.f_CITY), String), CType(orderHistoryHashMap.[get](BillingAddressData.f_STATE), String), CType(orderHistoryHashMap.[get](BillingAddressData.f_CODE), String), CType(orderHistoryHashMap.[get](BillingAddressData.f_COUNTRY), String))
        Me.f_payment = New Payment(orderHistoryHashMap)
        Me.f_userName = CType(orderHistoryHashMap.[get](UserData.f_USERNAME), String)
        Me.f_orderDate = CType(orderHistoryHashMap.[get](OrderHistoryData.f_ORDERDATE), String)
        Me.f_shipDate = CType(orderHistoryHashMap.[get](OrderHistoryData.f_SHIPPEDDATE), String)
        Me.f_transDate = CType(orderHistoryHashMap.[get](OrderHistoryData.f_TRANSDATE), String)
        Me.f_cancelDate = CType(orderHistoryHashMap.[get](OrderHistoryData.f_CANCELDATE), String)
        Me.f_status = CType(orderHistoryHashMap.[get](OrderHistoryData.f_STATUS), String)
        Me.f_subTotal = New Money(CType(orderHistoryHashMap.[get](OrderHistoryData.f_SUBTOTAL), String))
        Me.f_total = New Money(CType(orderHistoryHashMap.[get](OrderHistoryData.f_TOTAL), String))
        Me.f_shippingCost = New Money(CType(orderHistoryHashMap.[get](OrderHistoryData.f_SHIPPINGCOST), String))
        Me.f_taxes = New Money(CType(orderHistoryHashMap.[get](OrderHistoryData.f_TAX), String))
        MyBase.setUserComments(CType(orderHistoryHashMap.[get](OrderData.f_CUSTOMERCOMMENT), String))
        MyBase.setUserCancelComments(CType(orderHistoryHashMap.[get](OrderData.f_CUSTOMERCANCELCOMMENT), String))
        MyBase.setStoreComments(CType(orderHistoryHashMap.[get](OrderData.f_STORECOMMENT), String))
        MyBase.setStoreCancelComments(CType(orderHistoryHashMap.[get](OrderData.f_STORECANCELCOMMENT), String))
        End Sub
    

        Public Overridable Overloads Sub setUserName(ByVal value As String)
        Me.f_userName = value
        End Sub
    

        Public Overridable Overloads Sub setDefaultShippingAddress(ByVal shippingAddress As StreetAddress)
        Me.f_shippingAddress = shippingAddress
        End Sub
    

        Public Overridable Overloads Sub setBillingAddress(ByVal billingAddress As StreetAddress)
        Me.f_billingAddress = billingAddress
        End Sub
    

        Public Overridable Overloads Sub setPaymentInfo(ByVal payment_ As Payment)
        Me.f_payment = payment_
        End Sub
    

        Public Overridable Overloads Sub setShipDate(ByVal value As String)
        Me.f_shipDate = value
        End Sub
    

        Public Overridable Overloads Sub setOrderDate(ByVal value As String)
        Me.f_orderDate = value
        End Sub
    

        Public Overridable Overloads Sub setTransDate(ByVal value As String)
        Me.f_transDate = value
        End Sub
    

        Public Overridable Overloads Sub setCancelDate(ByVal value As String)
        Me.f_cancelDate = value
        End Sub
    

        Public Overridable Overloads Sub setStatus(ByVal value As String)
        Me.f_status = value
        End Sub
    

        Public Overridable Overloads Sub setSubTotal(ByVal value As Money)
        Me.f_subTotal = value
        End Sub
    

        Public Overridable Overloads Sub setShippingCost(ByVal value As Money)
        Me.f_shippingCost = value
        End Sub
    

        Public Overridable Overloads Sub setTaxes(ByVal value As Money)
        Me.f_taxes = value
        End Sub
    

        Public Overridable Overloads Sub setTotal(ByVal value As Money)
        Me.f_total = value
        End Sub
    

        Public Overridable Overloads Function getUserName() As String
        Return Me.f_userName
        End Function
    

        Public Overridable Overloads Function getShippingAddress() As StreetAddress
        Return Me.f_shippingAddress
        End Function
    

        Public Overridable Overloads Function getBillingAddress() As StreetAddress
        Return Me.f_billingAddress
        End Function
    

        Public Overridable Overloads Function getPaymentInfo() As Payment
        Return Me.f_payment
        End Function
    

        Public Overridable Overloads Function getShipDate() As String
        Return Me.f_shipDate
        End Function
    

        Public Overridable Overloads Function getOrderDate() As String
        Return Me.f_orderDate
        End Function
    

        Public Overridable Overloads Function getTransDate() As String
        Return Me.f_transDate
        End Function
    

        Public Overridable Overloads Function getCancelDate() As String
        Return Me.f_cancelDate
        End Function
    

        Public Overridable Overloads Function getStatus() As String
        Return Me.f_status
        End Function
    

        Public Overridable Overloads Function getSubTotal() As Money
        Return Me.f_subTotal
        End Function
    

        Public Overridable Overloads Function getShippingCost() As Money
        Return Me.f_shippingCost
        End Function
    

        Public Overridable Overloads Function getTaxes() As Money
        Return Me.f_taxes
        End Function
    

        Public Overridable Overloads Function getTotal() As Money
        Return Me.f_total
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(UserData.f_USERNAME, Me.f_userName)
        hashMap.put(OrderHistoryData.f_ORDERDATE, Me.f_orderDate)
        hashMap.put(OrderHistoryData.f_SHIPPEDDATE, Me.f_shipDate)
        hashMap.put(OrderHistoryData.f_TRANSDATE, Me.f_transDate)
        hashMap.put(OrderHistoryData.f_CANCELDATE, Me.f_cancelDate)
        hashMap.put(OrderHistoryData.f_ORDERDATEFORMATTED, JR.toString(New [Date](JR.longValue(JR.boxLong(Me.f_orderDate)))))
        hashMap.put(OrderHistoryData.f_SHIPPEDDATEFORMATTED, JR.toString(New [Date](JR.longValue(JR.boxLong(Me.f_shipDate)))))
        hashMap.put(OrderHistoryData.f_TRANSDATEFORMATTED, JR.toString(New [Date](JR.longValue(JR.boxLong(Me.f_transDate)))))
        hashMap.put(OrderHistoryData.f_CANCELDATEFORMATTED, JR.toString(New [Date](JR.longValue(JR.boxLong(Me.f_cancelDate)))))
        hashMap.put(OrderHistoryData.f_STATUS, Me.f_status)
        hashMap.put(OrderHistoryData.f_SUBTOTAL, JR.toString(Me.f_subTotal))
        hashMap.put(OrderHistoryData.f_TOTAL, JR.toString(Me.f_total))
        hashMap.put(OrderHistoryData.f_SHIPPINGCOST, JR.toString(Me.f_shippingCost))
        hashMap.put(OrderHistoryData.f_TAX, JR.toString(Me.f_taxes))
        Return hashMap
        End Function
    

        Public Overloads Overrides Function toXmlNode(ByVal document_ As Document) As Node
        Dim hashMap As HashMap = Me.toHashMap()
        Dim keySet As [Set] = hashMap.keySet()
        Dim keyArray As Object() = keySet.toArray()
        Dim size As Integer = keyArray.Length
        Dim node_ As Node = document_.createElement(OrderHistoryData.f_ORDERHISTORY)
        node_.appendChild(MyBase.toXmlNode(document_))
        Dim billingAddressNode As Node = document_.createElement(BillingAddressData.f_BILLINGADDRESS)
        billingAddressNode.appendChild(Me.f_billingAddress.toXmlNode(document_))
        Dim shippingAddressNode As Node = document_.createElement(ShippingAddressData.f_SHIPPINGADDRESS)
        shippingAddressNode.appendChild(Me.f_shippingAddress.toXmlNode(document_))
        node_.appendChild(billingAddressNode)
        node_.appendChild(shippingAddressNode)
        node_.appendChild(Me.f_payment.toXmlNode(document_))
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim name As String = CType(keyArray(i), String)
            Dim value As String = CType(hashMap.[get](name), String)
            value = StringUtil.getInstance().getNonNull(value)
            node_.appendChild(ModDomHelper.createNameValueNodes(document_, name, value))
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Return node_
        End Function
    

        Public Overloads Overrides Function getPaymentMethod() As String
        Return MyBase.getPaymentMethod()
        End Function

        Private Sub jimpl_OrderHistoryInterface_setUserName_1(ByVal jp0 As String) Implements OrderHistoryInterface.setUserName
            Me.setUserName(jp0)
        End Sub

        Private Sub jimpl_OrderHistoryInterface_setDefaultShippingAddress_2(ByVal jp0 As StreetAddress) Implements OrderHistoryInterface.setDefaultShippingAddress
            Me.setDefaultShippingAddress(jp0)
        End Sub

        Private Sub jimpl_OrderHistoryInterface_setBillingAddress_3(ByVal jp0 As StreetAddress) Implements OrderHistoryInterface.setBillingAddress
            Me.setBillingAddress(jp0)
        End Sub

        Private Sub jimpl_OrderHistoryInterface_setPaymentInfo_4(ByVal jp0 As Payment) Implements OrderHistoryInterface.setPaymentInfo
            Me.setPaymentInfo(jp0)
        End Sub

        Private Sub jimpl_OrderHistoryInterface_setShipDate_5(ByVal jp0 As String) Implements OrderHistoryInterface.setShipDate
            Me.setShipDate(jp0)
        End Sub

        Private Sub jimpl_OrderHistoryInterface_setOrderDate_6(ByVal jp0 As String) Implements OrderHistoryInterface.setOrderDate
            Me.setOrderDate(jp0)
        End Sub

        Private Sub jimpl_OrderHistoryInterface_setTransDate_7(ByVal jp0 As String) Implements OrderHistoryInterface.setTransDate
            Me.setTransDate(jp0)
        End Sub

        Private Sub jimpl_OrderHistoryInterface_setCancelDate_8(ByVal jp0 As String) Implements OrderHistoryInterface.setCancelDate
            Me.setCancelDate(jp0)
        End Sub

        Private Sub jimpl_OrderHistoryInterface_setStatus_9(ByVal jp0 As String) Implements OrderHistoryInterface.setStatus
            Me.setStatus(jp0)
        End Sub

        Private Sub jimpl_OrderHistoryInterface_setSubTotal_10(ByVal jp0 As Money) Implements OrderHistoryInterface.setSubTotal
            Me.setSubTotal(jp0)
        End Sub

        Private Sub jimpl_OrderHistoryInterface_setShippingCost_11(ByVal jp0 As Money) Implements OrderHistoryInterface.setShippingCost
            Me.setShippingCost(jp0)
        End Sub

        Private Sub jimpl_OrderHistoryInterface_setTaxes_12(ByVal jp0 As Money) Implements OrderHistoryInterface.setTaxes
            Me.setTaxes(jp0)
        End Sub

        Private Sub jimpl_OrderHistoryInterface_setTotal_13(ByVal jp0 As Money) Implements OrderHistoryInterface.setTotal
            Me.setTotal(jp0)
        End Sub

        Private Function jimpl_OrderHistoryInterface_getUserName_14() As String Implements OrderHistoryInterface.getUserName
            Return Me.getUserName()
        End Function

        Private Function jimpl_OrderHistoryInterface_getShippingAddress_15() As StreetAddress Implements OrderHistoryInterface.getShippingAddress
            Return Me.getShippingAddress()
        End Function

        Private Function jimpl_OrderHistoryInterface_getBillingAddress_16() As StreetAddress Implements OrderHistoryInterface.getBillingAddress
            Return Me.getBillingAddress()
        End Function

        Private Function jimpl_OrderHistoryInterface_getPaymentInfo_17() As Payment Implements OrderHistoryInterface.getPaymentInfo
            Return Me.getPaymentInfo()
        End Function

        Private Function jimpl_OrderHistoryInterface_getShipDate_18() As String Implements OrderHistoryInterface.getShipDate
            Return Me.getShipDate()
        End Function

        Private Function jimpl_OrderHistoryInterface_getOrderDate_19() As String Implements OrderHistoryInterface.getOrderDate
            Return Me.getOrderDate()
        End Function

        Private Function jimpl_OrderHistoryInterface_getTransDate_20() As String Implements OrderHistoryInterface.getTransDate
            Return Me.getTransDate()
        End Function

        Private Function jimpl_OrderHistoryInterface_getCancelDate_21() As String Implements OrderHistoryInterface.getCancelDate
            Return Me.getCancelDate()
        End Function

        Private Function jimpl_OrderHistoryInterface_getStatus_22() As String Implements OrderHistoryInterface.getStatus
            Return Me.getStatus()
        End Function

        Private Function jimpl_OrderHistoryInterface_getSubTotal_23() As Money Implements OrderHistoryInterface.getSubTotal
            Return Me.getSubTotal()
        End Function

        Private Function jimpl_OrderHistoryInterface_getShippingCost_24() As Money Implements OrderHistoryInterface.getShippingCost
            Return Me.getShippingCost()
        End Function

        Private Function jimpl_OrderHistoryInterface_getTaxes_25() As Money Implements OrderHistoryInterface.getTaxes
            Return Me.getTaxes()
        End Function

        Private Function jimpl_OrderHistoryInterface_getTotal_26() As Money Implements OrderHistoryInterface.getTotal
            Return Me.getTotal()
        End Function

        Private Function jimpl_OrderHistoryInterface_getPaymentMethod_27() As String Implements OrderHistoryInterface.getPaymentMethod
            Return Me.getPaymentMethod()
        End Function
    End Class

End Namespace

