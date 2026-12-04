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

    Public Interface OrderHistoryEntityInterface
        Inherits BasicDataTableInterface
        Overloads Sub insert(ByVal userName As String, ByVal order_ As Order)
        Overloads Sub setStatus(ByVal orderId As String, ByVal status As String)
        Overloads Sub setPaymentMethod(ByVal orderId As String, ByVal status As String)
        Overloads Function getStoreOrders(ByVal storeFrontInterface_ As StoreFrontInterface) As BasicArrayList
        Overloads Function getOrders(ByVal userName As String) As BasicArrayList
        Overloads Function getOrders(ByVal status As String, ByVal fromDate As String, ByVal toDate As String) As BasicArrayList
        Overloads Function getOrder(ByVal id_ As String) As OrderHistory
        Overloads Sub update(ByVal whereHashMap As HashMap, ByVal orderHashMap As HashMap)
    End Interface

End Namespace

