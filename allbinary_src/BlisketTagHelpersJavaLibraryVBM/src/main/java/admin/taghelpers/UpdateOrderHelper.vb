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

    Public Class UpdateOrderHelper
        Inherits TagHelper
        Public f_logUtil As LogUtil
        Public f_request As HttpServletRequest
        Public f_entryId As String
        Public f_orderId As String
        Public f_userName As String
        Public f_storeName As String
        Public f_shipDate As String
        Public f_orderDate As String
        Public f_transDate As String
        Public f_cancelDate As String
        Public f_status As String
        Public f_paymentMethod As String
        Public f_name As String
        Public f_type As String
        Public f_expiration As String
        Public f_number As String
        Public f_encryption As String
        Public f_billingName As String
        Public f_billingStreet As String
        Public f_billingCity As String
        Public f_billingState As String
        Public f_billingCode As String
        Public f_billingCountry As String
        Public f_shippingName As String
        Public f_shippingStreet As String
        Public f_shippingCity As String
        Public f_shippingState As String
        Public f_shippingCode As String
        Public f_shippingCountry As String
        Public f_shippingMethodName As String
        Public f_subTotal As String
        Public f_shippingCost As String
        Public f_tax As String
        Public f_total As String
        Public f_special As String
        Public f_userComment As String
        Public f_userCancelComment As String
        Public f_storeComment As String
        Public f_storeCancelComment As String

        Private Sub jfields_UpdateOrderHelper()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_UpdateOrderHelper()
        Me.f_request = CType(pageContext.getRequest(), HttpServletRequest)
        Me.getFormData()
        End Sub
    

        Public Overloads Sub getFormData()
        Me.f_entryId = Me.f_request.getParameter(EntryData.getInstance().f_ID)
        Me.f_orderId = Me.f_request.getParameter(OrderData.f_ID)
        Me.f_userName = Me.f_request.getParameter(UserData.f_USERNAME)
        Me.f_storeName = Me.f_request.getParameter(StoreFrontData.getInstance().f_NAME)
        Me.f_shipDate = Me.f_request.getParameter(OrderHistoryData.f_SHIPPEDDATE)
        Me.f_orderDate = Me.f_request.getParameter(OrderHistoryData.f_ORDERDATE)
        Me.f_transDate = Me.f_request.getParameter(OrderHistoryData.f_TRANSDATE)
        Me.f_cancelDate = Me.f_request.getParameter(OrderHistoryData.f_CANCELDATE)
        Me.f_status = Me.f_request.getParameter(OrderHistoryData.f_STATUS)
        Me.f_paymentMethod = Me.f_request.getParameter(PaymentData.f_METHOD)
        Me.f_name = Me.f_request.getParameter(PaymentData.f_NAME)
        Me.f_type = Me.f_request.getParameter(PaymentData.f_TYPE)
        Me.f_expiration = Me.f_request.getParameter(PaymentData.f_EXPIRATION)
        Me.f_number = Me.f_request.getParameter(PaymentData.f_NUMBER)
        Me.f_encryption = Me.f_request.getParameter(EntryData.getInstance().f_ENCRYPTION)
        Me.f_billingName = Me.f_request.getParameter(BillingAddressData.f_NAME)
        Me.f_billingStreet = Me.f_request.getParameter(BillingAddressData.f_STREET)
        Me.f_billingCity = Me.f_request.getParameter(BillingAddressData.f_CITY)
        Me.f_billingState = Me.f_request.getParameter(BillingAddressData.f_STATE)
        Me.f_billingCode = Me.f_request.getParameter(BillingAddressData.f_CODE)
        Me.f_billingCountry = Me.f_request.getParameter(BillingAddressData.f_COUNTRY)
        Me.f_shippingName = Me.f_request.getParameter(ShippingAddressData.f_NAME)
        Me.f_shippingStreet = Me.f_request.getParameter(ShippingAddressData.f_STREET)
        Me.f_shippingCity = Me.f_request.getParameter(ShippingAddressData.f_CITY)
        Me.f_shippingState = Me.f_request.getParameter(ShippingAddressData.f_STATE)
        Me.f_shippingCode = Me.f_request.getParameter(ShippingAddressData.f_CODE)
        Me.f_shippingCountry = Me.f_request.getParameter(ShippingAddressData.f_COUNTRY)
        Me.f_shippingMethodName = Me.f_request.getParameter(ShippingMethodData.f_NAME)
        Me.f_subTotal = Me.f_request.getParameter(OrderHistoryData.f_SUBTOTAL)
        Me.f_shippingCost = Me.f_request.getParameter(OrderHistoryData.f_SHIPPINGCOST)
        Me.f_tax = Me.f_request.getParameter(OrderHistoryData.f_TAX)
        Me.f_total = Me.f_request.getParameter(OrderHistoryData.f_TOTAL)
        Me.f_special = Me.f_request.getParameter(EntryData.getInstance().f_SPECIAL)
        Me.f_userComment = Me.f_request.getParameter(OrderData.f_CUSTOMERCOMMENT)
        Me.f_userCancelComment = Me.f_request.getParameter(OrderData.f_CUSTOMERCANCELCOMMENT)
        Me.f_storeComment = Me.f_request.getParameter(OrderData.f_STORECOMMENT)
        Me.f_storeCancelComment = Me.f_request.getParameter(OrderData.f_STORECANCELCOMMENT)
        End Sub
    

        Public Overridable Overloads Function update() As String
        Try
            Dim success As String = "Successful update"
            Dim orderHashMap As HashMap = StdUtil.getInstance().createHashMap()
            Dim whereHashMap As HashMap = StdUtil.getInstance().createHashMap()
            orderHashMap.put(EntryData.getInstance().f_ID, Me.f_entryId)
            orderHashMap.put(OrderData.f_ID, Me.f_orderId)
            orderHashMap.put(UserData.f_USERNAME, Me.f_userName)
            orderHashMap.put(StoreFrontData.getInstance().f_NAME, Me.f_storeName)
            orderHashMap.put(OrderHistoryData.f_SHIPPEDDATE, Me.f_shipDate)
            orderHashMap.put(OrderHistoryData.f_ORDERDATE, Me.f_orderDate)
            orderHashMap.put(OrderHistoryData.f_TRANSDATE, Me.f_transDate)
            orderHashMap.put(OrderHistoryData.f_CANCELDATE, Me.f_cancelDate)
            orderHashMap.put(OrderHistoryData.f_STATUS, Me.f_status)
            orderHashMap.put(PaymentData.f_METHOD, Me.f_paymentMethod)
            orderHashMap.put(PaymentData.f_NAME, Me.f_name)
            orderHashMap.put(PaymentData.f_TYPE, Me.f_type)
            orderHashMap.put(PaymentData.f_EXPIRATION, Me.f_expiration)
            orderHashMap.put(BillingAddressData.f_NAME, Me.f_billingName)
            orderHashMap.put(BillingAddressData.f_STREET, Me.f_billingStreet)
            orderHashMap.put(BillingAddressData.f_CITY, Me.f_billingCity)
            orderHashMap.put(BillingAddressData.f_STATE, Me.f_billingState)
            orderHashMap.put(BillingAddressData.f_CODE, Me.f_billingCode)
            orderHashMap.put(BillingAddressData.f_COUNTRY, Me.f_billingCountry)
            orderHashMap.put(ShippingAddressData.f_NAME, Me.f_shippingName)
            orderHashMap.put(ShippingAddressData.f_STREET, Me.f_shippingStreet)
            orderHashMap.put(ShippingAddressData.f_CITY, Me.f_shippingCity)
            orderHashMap.put(ShippingAddressData.f_STATE, Me.f_shippingState)
            orderHashMap.put(ShippingAddressData.f_CODE, Me.f_shippingCode)
            orderHashMap.put(ShippingAddressData.f_COUNTRY, Me.f_shippingCountry)
            orderHashMap.put(ShippingMethodData.f_NAME, Me.f_shippingMethodName)
            orderHashMap.put(OrderHistoryData.f_SUBTOTAL, Me.f_subTotal)
            orderHashMap.put(OrderHistoryData.f_SHIPPINGCOST, Me.f_shippingCost)
            orderHashMap.put(OrderHistoryData.f_TAX, Me.f_tax)
            orderHashMap.put(OrderHistoryData.f_TOTAL, Me.f_total)
            orderHashMap.put(EntryData.getInstance().f_SPECIAL, Me.f_special)
            orderHashMap.put(OrderData.f_CUSTOMERCOMMENT, Me.f_userComment)
            orderHashMap.put(OrderData.f_CUSTOMERCANCELCOMMENT, Me.f_userCancelComment)
            orderHashMap.put(OrderData.f_STORECOMMENT, Me.f_storeComment)
            orderHashMap.put(OrderData.f_STORECANCELCOMMENT, Me.f_storeCancelComment)
            whereHashMap.put(OrderData.f_ID, Me.f_orderId)
            OrderHistoryEntityFactory.getInstance().update(whereHashMap, orderHashMap)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "update()")
            End If
            Return success
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to update order table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "update()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

