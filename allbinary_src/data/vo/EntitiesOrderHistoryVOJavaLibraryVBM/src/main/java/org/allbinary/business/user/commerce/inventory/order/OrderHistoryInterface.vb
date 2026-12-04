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

    Public Interface OrderHistoryInterface
        Overloads Sub setUserName(ByVal value As String)
        Overloads Sub setDefaultShippingAddress(ByVal shippingAddress As StreetAddress)
        Overloads Sub setBillingAddress(ByVal billingAddress As StreetAddress)
        Overloads Sub setPaymentInfo(ByVal payment_ As Payment)
        Overloads Sub setShipDate(ByVal value As String)
        Overloads Sub setOrderDate(ByVal value As String)
        Overloads Sub setTransDate(ByVal value As String)
        Overloads Sub setCancelDate(ByVal value As String)
        Overloads Sub setStatus(ByVal value As String)
        Overloads Sub setSubTotal(ByVal value As Money)
        Overloads Sub setShippingCost(ByVal value As Money)
        Overloads Sub setTaxes(ByVal value As Money)
        Overloads Sub setTotal(ByVal value As Money)
        Overloads Function getUserName() As String
        Overloads Function getShippingAddress() As StreetAddress
        Overloads Function getBillingAddress() As StreetAddress
        Overloads Function getPaymentInfo() As Payment
        Overloads Function getShipDate() As String
        Overloads Function getOrderDate() As String
        Overloads Function getTransDate() As String
        Overloads Function getCancelDate() As String
        Overloads Function getStatus() As String
        Overloads Function getSubTotal() As Money
        Overloads Function getShippingCost() As Money
        Overloads Function getTaxes() As Money
        Overloads Function getTotal() As Money
        Overloads Function getPaymentMethod() As String
    End Interface

End Namespace

