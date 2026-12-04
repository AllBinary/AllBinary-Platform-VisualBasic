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

    Public Class OrderProcessorUtil
        Public f_ORDER_PROCESSED As String
        Public Shared f_instance As OrderProcessorUtil

        Shared Sub New()
            OrderProcessorUtil.f_instance = New OrderProcessorUtil()
        End Sub

        Public Sub New()
            Me.jfields_OrderProcessorUtil()
        End Sub

        Private Sub jfields_OrderProcessorUtil()
            Me.f_ORDER_PROCESSED = "Order Processed"
        End Sub
    

        Public Shared Overloads Function getInstance() As OrderProcessorUtil
        Return OrderProcessorUtil.f_instance
        End Function
    

        Public Overridable Overloads Function process(ByVal userName As String, ByVal order_ As Order) As String
        Dim orderItems As OrderItemsEntity = New OrderItemsEntity()
        Dim orderHistory_ As OrderHistoryEntity = New OrderHistoryEntity()
        order_.setId(New OrderIdGenerator().getNext())
        orderItems.insert(userName, order_)
        orderHistory_.insert(userName, order_)
        Return Me.f_ORDER_PROCESSED
        End Function
    End Class

End Namespace

