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

    Public Class StoreFrontOrdersHistoryStatisticsData
        Public f_NAME As String
        Public f_NUMBEROFORDERS As String
        Public f_SUBTOTAL As String
        Public f_SHIPPINGCOST As String
        Public f_TAXES As String
        Public f_TOTAL As String
        Public Shared f_instance As StoreFrontOrdersHistoryStatisticsData

        Shared Sub New()
            StoreFrontOrdersHistoryStatisticsData.f_instance = New StoreFrontOrdersHistoryStatisticsData()
        End Sub

        Private Sub jfields_StoreFrontOrdersHistoryStatisticsData()
            Me.f_NAME = "STOREFRONT_ORDERS_HISTORY_STATISTICS_NAME"
            Me.f_NUMBEROFORDERS = "STOREFRONT_ORDERS_HISTORY_STATISTICS_NUMBER_OF_ORDERS"
            Me.f_SUBTOTAL = "STOREFRONT_ORDERS_HISTORY_STATISTICS_SUBTOTAL"
            Me.f_SHIPPINGCOST = "STOREFRONT_ORDERS_HISTORY_STATISTICS_SHIPPINGCOST"
            Me.f_TAXES = "STOREFRONT_ORDERS_HISTORY_STATISTICS_TAXES"
            Me.f_TOTAL = "STOREFRONT_ORDERS_HISTORY_STATISTICS_TOTAL"
        End Sub
    

        Public Shared Overloads Function getInstance() As StoreFrontOrdersHistoryStatisticsData
        Return StoreFrontOrdersHistoryStatisticsData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_StoreFrontOrdersHistoryStatisticsData()
        End Sub
    End Class

End Namespace

