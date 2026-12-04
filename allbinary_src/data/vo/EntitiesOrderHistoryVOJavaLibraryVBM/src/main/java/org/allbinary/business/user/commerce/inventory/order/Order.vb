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

    Public Class Order
        Implements OrderInterface, Serializable
        Public f_basket As BasketInterface
        Public f_paymentMethod As String
        Public f_shippingType As String
        Public f_storeName As String
        Public f_special As String
        Public f_id As String
        Public f_userComment As String
        Public f_userCancelComment As String
        Public f_storeComment As String
        Public f_storeCancelComment As String
    

        Public Sub New(ByVal basket As BasketInterface)
        Me.f_basket = basket
        Me.f_id = Nothing
        Me.f_shippingType = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    

        Public Sub New(ByVal storeName As String, ByVal basket As BasketInterface, ByVal id_ As String, ByVal shippingType As String, ByVal special As String, ByVal paymentMethod As String)
        Me.f_storeName = storeName
        Me.f_basket = basket
        Me.f_id = id_
        Me.f_shippingType = shippingType
        Me.f_special = special
        Me.f_paymentMethod = paymentMethod
        End Sub
    

        Public Overridable Overloads Function isIdValid() As Object
        If (((Me.getId() Is Nothing) OrElse (JString.compareTo(Me.getId(), StringUtil.getInstance().f_EMPTY_STRING) = 0)) OrElse (JString.length(Me.getId()) > OrderHistoryData.f_MAXIDLEN)) OrElse (Not (StringValidationUtil.getInstance().isNumber(Me.getId()))) Then
            Return False
        End If
        Return True
        End Function
    

        Public Overridable Overloads Function isValid() As Object
        Return True
        End Function
    

        Public Overridable Overloads Function getIdValidationInfo() As String
        Dim EMPTY_STRING As String = StringUtil.getInstance().f_EMPTY_STRING
        If (((Me.getId() Is Nothing) OrElse (JString.compareTo(Me.getId(), EMPTY_STRING) = 0)) OrElse (JString.length(Me.getId()) > OrderHistoryData.f_MAXIDLEN)) OrElse (Not (StringValidationUtil.getInstance().isNumber(Me.getId()))) Then
            Return "Please enter a valid order Id < " & JR.str(OrderHistoryData.f_MAXIDLEN) & " digits in length.<br>"
        End If
        Return EMPTY_STRING
        End Function
    

        Public Overridable Overloads Sub setShippingMethod(ByVal shippingType As String)
        Me.f_shippingType = shippingType
        End Sub
    

        Public Overridable Overloads Sub setPaymentMethod(ByVal value As String)
        Me.f_paymentMethod = value
        End Sub
    

        Public Overridable Overloads Sub setSpecial(ByVal special As String)
        Me.f_special = special
        End Sub
    

        Public Overridable Overloads Sub setId(ByVal value As String)
        Me.f_id = value
        End Sub
    

        Public Overridable Overloads Sub setStoreName(ByVal value As String)
        Me.f_storeName = value
        End Sub
    

        Public Overridable Overloads Sub setUserComments(ByVal value As String)
        Me.f_userComment = value
        End Sub
    

        Public Overridable Overloads Sub setUserCancelComments(ByVal value As String)
        Me.f_userCancelComment = value
        End Sub
    

        Public Overridable Overloads Sub setStoreComments(ByVal value As String)
        Me.f_storeComment = value
        End Sub
    

        Public Overridable Overloads Sub setStoreCancelComments(ByVal value As String)
        Me.f_storeCancelComment = value
        End Sub
    

        Public Overridable Overloads Function getBasket() As BasketInterface
        Return Me.f_basket
        End Function
    

        Public Overridable Overloads Function getShippingMethod() As String
        Return Me.f_shippingType
        End Function
    

        Public Overridable Overloads Function getPaymentMethod() As String
        Return Me.f_paymentMethod
        End Function
    

        Public Overridable Overloads Function getSpecial() As String
        Return Me.f_special
        End Function
    

        Public Overridable Overloads Function getId() As String
        Return Me.f_id
        End Function
    

        Public Overridable Overloads Function getStoreName() As String
        Return Me.f_storeName
        End Function
    

        Public Overridable Overloads Function getUserComments() As String
        Return Me.f_userComment
        End Function
    

        Public Overridable Overloads Function getUserCancelComments() As String
        Return Me.f_userCancelComment
        End Function
    

        Public Overridable Overloads Function getStoreComments() As String
        Return Me.f_storeComment
        End Function
    

        Public Overridable Overloads Function getStoreCancelComments() As String
        Return Me.f_storeCancelComment
        End Function
    

        Public Overridable Overloads Function reviewOrder(ByVal paymentMethod As String) As String
        Return "Create your own Order.reviewOrder"
        End Function
    

        Public Overridable Overloads Function viewOrder(ByVal paymentMethod As String) As String
        Return "Create your own Order.viewOrder"
        End Function
    

        Public Overridable Overloads Function emailOrder(ByVal userName As String, ByVal paymentMethod As String, ByVal storeFrontInterface_ As StoreFrontInterface) As String
        Return "Create your own Order.emailOrder"
        End Function
    

        Public Overridable Overloads Function toHashMapOrder() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(PaymentData.f_METHOD, Me.f_paymentMethod)
        hashMap.put(ShippingMethodData.f_NAME, Me.f_shippingType)
        hashMap.put(StoreFrontData.getInstance().f_NAME, Me.f_storeName)
        hashMap.put(EntryData.getInstance().f_SPECIAL, Me.f_special)
        hashMap.put(OrderData.f_ID, Me.f_id)
        hashMap.put(OrderData.f_CUSTOMERCOMMENT, Me.f_userComment)
        hashMap.put(OrderData.f_CUSTOMERCANCELCOMMENT, Me.f_userCancelComment)
        hashMap.put(OrderData.f_STORECOMMENT, Me.f_storeComment)
        hashMap.put(OrderData.f_STORECANCELCOMMENT, Me.f_storeCancelComment)
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim hashMap As HashMap = Me.toHashMapOrder()
        Dim keySet As [Set] = hashMap.keySet()
        Dim keyArray As Object() = keySet.toArray()
        Dim size As Integer = keyArray.Length
        Dim node_ As Node = document_.createElement(OrderData.f_ORDER)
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

        Private Sub jimpl_OrderInterface_setShippingMethod_1(ByVal jp0 As String) Implements OrderInterface.setShippingMethod
            Me.setShippingMethod(jp0)
        End Sub

        Private Sub jimpl_OrderInterface_setPaymentMethod_2(ByVal jp0 As String) Implements OrderInterface.setPaymentMethod
            Me.setPaymentMethod(jp0)
        End Sub

        Private Sub jimpl_OrderInterface_setSpecial_3(ByVal jp0 As String) Implements OrderInterface.setSpecial
            Me.setSpecial(jp0)
        End Sub

        Private Sub jimpl_OrderInterface_setStoreName_4(ByVal jp0 As String) Implements OrderInterface.setStoreName
            Me.setStoreName(jp0)
        End Sub

        Private Sub jimpl_OrderInterface_setUserComments_5(ByVal jp0 As String) Implements OrderInterface.setUserComments
            Me.setUserComments(jp0)
        End Sub

        Private Sub jimpl_OrderInterface_setUserCancelComments_6(ByVal jp0 As String) Implements OrderInterface.setUserCancelComments
            Me.setUserCancelComments(jp0)
        End Sub

        Private Sub jimpl_OrderInterface_setStoreComments_7(ByVal jp0 As String) Implements OrderInterface.setStoreComments
            Me.setStoreComments(jp0)
        End Sub

        Private Sub jimpl_OrderInterface_setStoreCancelComments_8(ByVal jp0 As String) Implements OrderInterface.setStoreCancelComments
            Me.setStoreCancelComments(jp0)
        End Sub

        Private Function jimpl_OrderInterface_getBasket_9() As BasketInterface Implements OrderInterface.getBasket
            Return Me.getBasket()
        End Function

        Private Function jimpl_OrderInterface_getShippingMethod_10() As String Implements OrderInterface.getShippingMethod
            Return Me.getShippingMethod()
        End Function

        Private Function jimpl_OrderInterface_getPaymentMethod_11() As String Implements OrderInterface.getPaymentMethod
            Return Me.getPaymentMethod()
        End Function

        Private Function jimpl_OrderInterface_getSpecial_12() As String Implements OrderInterface.getSpecial
            Return Me.getSpecial()
        End Function

        Private Function jimpl_OrderInterface_getId_13() As String Implements OrderInterface.getId
            Return Me.getId()
        End Function

        Private Function jimpl_OrderInterface_getStoreName_14() As String Implements OrderInterface.getStoreName
            Return Me.getStoreName()
        End Function

        Private Function jimpl_OrderInterface_getUserComments_15() As String Implements OrderInterface.getUserComments
            Return Me.getUserComments()
        End Function

        Private Function jimpl_OrderInterface_getUserCancelComments_16() As String Implements OrderInterface.getUserCancelComments
            Return Me.getUserCancelComments()
        End Function

        Private Function jimpl_OrderInterface_getStoreComments_17() As String Implements OrderInterface.getStoreComments
            Return Me.getStoreComments()
        End Function

        Private Function jimpl_OrderInterface_getStoreCancelComments_18() As String Implements OrderInterface.getStoreCancelComments
            Return Me.getStoreCancelComments()
        End Function
    End Class

End Namespace

