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

    Public Class OrderHistoryHelper
        Inherits TagHelper
        Public f_logUtil As LogUtil
        Public f_weblisketSession As WeblisketSession
        Public f_storeFrontInterface As StoreFrontInterface
        Public f_propertiesHashMap As HashMap
        Public f_pageContext As PageContext
        Public f_request As HttpServletRequest
        Public f_streetAddress As StreetAddress
        Public f_id As String
        Public f_groupId As String
        Public f_status As String
        Public f_newStatus As String

        Private Sub jfields_OrderHistoryHelper()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_OrderHistoryHelper()
        Me.f_propertiesHashMap = propertiesHashMap
        Me.f_pageContext = pageContext
        Me.f_request = CType(pageContext.getRequest(), HttpServletRequest)
        Dim storeName As String = CType(propertiesHashMap.[get](StoreFrontData.getInstance().f_NAME), String)
        Me.f_newStatus = CType(propertiesHashMap.[get](OrderHistoryData.f_STATUS), String)
        If storeName IsNot Nothing Then
            Me.f_storeFrontInterface = StoreFrontFactory.getInstance(storeName)
        End If
        Me.getFormData()
        End Sub
    

        Public Overloads Sub getFormData()
        Me.f_id = Me.f_request.getParameter(OrderData.f_ID)
        Me.f_groupId = Me.f_request.getParameter(ShippingMethodData.f_GROUP)
        If Me.f_newStatus Is Nothing Then
            Me.f_newStatus = Me.f_request.getParameter(OrderHistoryData.f_STATUS)
        End If
        End Sub
    

        Public Overridable Overloads Function setOrderStatus() As String
        Try
            Dim success As String = "Status successfully set to: " & JR.str(Me.f_status)
            Dim orderReviewInterface As OrderHistoryInterface = OrderHistoryFactory.getInstance(Me.f_id)
            Dim status As String = orderReviewInterface.getStatus()
            If JString.compareTo(status, OrderHistoryData.f_CANCELLED) = 0 Then
                Return "Order " & JR.str(Me.f_id) & " Already Cancelled<br/>"
            ElseIf JString.compareTo(status, OrderHistoryData.f_SHIPPED) = 0 Then
                Return "Order " & JR.str(Me.f_id) & " Already Shipped. You can't cancel a shipped order.<br/>"
            ElseIf JString.compareTo(status, OrderHistoryData.f_PREPROCESSING) = 0 Then
                Return "Order " & JR.str(Me.f_id) & " has been cancelled.<br/>"
            ElseIf JString.compareTo(status, OrderHistoryData.f_PARTIALLYSHIPPED) = 0 Then
                Return "Order " & JR.str(Me.f_id) & " Partially Shipped. You can cancel unshipped items, but not the whole order.<br/>"
            ElseIf JString.compareTo(status, OrderHistoryData.f_PROCESSING) = 0 Then
                Dim orderHistoryEntityInterface_ As OrderHistoryEntityInterface = OrderHistoryEntityFactory.getInstance()
                orderHistoryEntityInterface_.setStatus(Me.f_id, Me.f_newStatus)
                Return "Order " & JR.str(Me.f_id) & " has been cancelled.<br/>"
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "setOrderStatus()")
            End If
            Return "Error Setting Order Status"
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to set order status"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "setOrderStatus()", e)
            End If
            Return JR.str([error]) & "<br/>" & "Exception: " & JR.str(e) & "<br/>"
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

