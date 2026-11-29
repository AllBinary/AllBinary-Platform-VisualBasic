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

    Public Class OrderHistoryData
        Public Shared f_MAXIDLEN As Integer
        Public Const f_DATEDELTA As String = "DATE_DELTA"
        Public Const f_DATETYPE As String = "DATE_TYPE"
        Public Const f_TYPELONG As String = "TYPE_LONG"
        Public Const f_TYPECAESAR As String = "TYPE_CAESAR"
        Public Const f_TODATE As String = "TO_DATE"
        Public Const f_FROMHOUR As String = "FROM_HOUR"
        Public Const f_FROMDAY As String = "FROM_DAY"
        Public Const f_FROMMONTH As String = "FROM_MONTH"
        Public Const f_FROMYEAR As String = "FROM_YEAR"
        Public Const f_TOHOUR As String = "TO_HOUR"
        Public Const f_TODAY As String = "TO_DAY"
        Public Const f_TOMONTH As String = "TO_MONTH"
        Public Const f_TOYEAR As String = "TO_YEAR"
        Public Const f_ORDERHISTORY As String = "ORDERHISTORY"
        Public Const f_SHIPPEDDATE As String = "ORDERHISTORY_SHIPPED_DATE"
        Public Const f_ORDERDATE As String = "ORDERHISTORY_ORDER_DATE"
        Public Const f_TRANSDATE As String = "ORDERHISTORY_TRANS_DATE"
        Public Const f_CANCELDATE As String = "ORDERHISTORY_CANCEL_DATE"
        Public Const f_SHIPPEDDATEFORMATTED As String = "ORDERHISTORY_SHIPPED_DATE_FORMATTED"
        Public Const f_ORDERDATEFORMATTED As String = "ORDERHISTORY_ORDER_DATE_FORMATTED"
        Public Const f_TRANSDATEFORMATTED As String = "ORDERHISTORY_TRANS_DATE_FORMATTED"
        Public Const f_CANCELDATEFORMATTED As String = "ORDERHISTORY_CANCEL_DATE_FORMATTED"
        Public Const f_SUBTOTAL As String = "ORDERHISTORY_SUB_TOTAL"
        Public Const f_SHIPPINGCOST As String = "ORDERHISTORY_SHIPPING_COST"
        Public Const f_TAX As String = "ORDERHISTORY_TAX"
        Public Const f_TOTAL As String = "ORDERHISTORY_TOTAL"
        Public Const f_CANCELINFO As String = "ORDERHISTORY_CANCEL_INFO"
        Public Const f_CANCELTYPE As String = "ORDERHISTORY_CANCEL_TYPE"
        Public Const f_STATUS As String = "ORDERHISTORY_STATUS"
        Public Const f_PREPROCESSINGNAME As String = "PREPROCESSING"
        Public Const f_PROCESSINGNAME As String = "PROCESSING"
        Public Const f_CANCELLEDNAME As String = "CANCELLED"
        Public Const f_PARTIALLYSHIPPEDNAME As String = "PARTIALLYSHIPPED"
        Public Const f_SHIPPEDNAME As String = "SHIPPED"
        Public Const f_PREPROCESSING As String = "Order Preprocessing"
        Public Const f_PROCESSING As String = "Order Processing"
        Public Const f_CANCELLED As String = "Order Cancelled"
        Public Const f_PARTIALLYSHIPPED As String = "Order Partially Shipped"
        Public Const f_SHIPPED As String = "Order Shipped"
        Public Const f_SETSTATUS As String = "Set Status"

        Shared Sub New()
            OrderHistoryData.f_MAXIDLEN = 19
        End Sub

        Public Sub New()
        End Sub
    End Class

End Namespace

