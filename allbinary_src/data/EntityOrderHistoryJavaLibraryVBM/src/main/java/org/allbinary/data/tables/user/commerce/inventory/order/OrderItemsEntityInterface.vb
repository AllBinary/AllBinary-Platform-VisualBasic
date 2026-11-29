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

    Public Interface OrderItemsEntityInterface
        Inherits BasicDataTableInterface
        Overloads Sub setStatus(ByVal orderId As String, ByVal groupId As String, ByVal status As String)
        Overloads Function isEverythingShipped(ByVal orderId As String) As Boolean
        Overloads Function getBasketReview(ByVal orderId As String) As BasketReview
        Overloads Sub insert(ByVal userName As String, ByVal order As OrderInterface)
        Overloads Sub insert(ByVal values As BasicArrayList)
    End Interface

End Namespace

