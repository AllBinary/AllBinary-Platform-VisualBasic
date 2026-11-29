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

    Public Interface OrderInterface
        Overloads Sub setShippingMethod(ByVal shippingType As String)
        Overloads Sub setPaymentMethod(ByVal value As String)
        Overloads Sub setSpecial(ByVal special As String)
        Overloads Sub setStoreName(ByVal value As String)
        Overloads Sub setUserComments(ByVal value As String)
        Overloads Sub setUserCancelComments(ByVal value As String)
        Overloads Sub setStoreComments(ByVal value As String)
        Overloads Sub setStoreCancelComments(ByVal value As String)
        Overloads Function getBasket() As BasketInterface
        Overloads Function getShippingMethod() As String
        Overloads Function getPaymentMethod() As String
        Overloads Function getSpecial() As String
        Overloads Function getId() As String
        Overloads Function getStoreName() As String
        Overloads Function getUserComments() As String
        Overloads Function getUserCancelComments() As String
        Overloads Function getStoreComments() As String
        Overloads Function getStoreCancelComments() As String
    End Interface

End Namespace

