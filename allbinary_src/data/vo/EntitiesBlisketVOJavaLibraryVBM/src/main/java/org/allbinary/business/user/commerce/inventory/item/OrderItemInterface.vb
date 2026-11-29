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

    Public Interface OrderItemInterface
        Inherits ItemInterface
        Overloads Sub setGroup(ByVal value As String)
        Overloads Sub setTax(ByVal value As String)
        Overloads Sub setShippingType(ByVal value As String)
        Overloads Sub setShippingCost(ByVal value As String)
        Overloads Sub setShippingAddress(ByVal value As StreetAddress)
        Overloads Sub setSpecial(ByVal value As String)
        Overloads Function getGroup() As String
        Overloads Function getTax() As String
        Overloads Function getShippingType() As String
        Overloads Function getShippingCost() As String
        Overloads Function getShippingAddress() As StreetAddress
        Overloads Function getSpecial() As String
    End Interface

End Namespace

