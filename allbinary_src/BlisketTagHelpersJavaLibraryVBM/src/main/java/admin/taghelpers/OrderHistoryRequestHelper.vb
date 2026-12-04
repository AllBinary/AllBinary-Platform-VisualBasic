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

    Public Class OrderHistoryRequestHelper
        Inherits TagHelper
        Public f_logUtil As LogUtil
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_request As HttpServletRequest
        Public f_id As String
        Public f_groupId As String
        Public f_status As String

        Private Sub jfields_OrderHistoryRequestHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_abeClientInformation = ServiceClientInformationInterfaceFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_OrderHistoryRequestHelper()
        Me.f_request = CType(pageContext.getRequest(), HttpServletRequest)
        Me.getFormData()
        End Sub
    

        Public Overloads Sub getFormData()
        Me.f_id = Me.f_request.getParameter(OrderData.f_ID)
        Me.f_groupId = Me.f_request.getParameter(ShippingMethodData.f_GROUP)
        Me.f_status = Me.f_request.getParameter(OrderHistoryData.f_STATUS)
        End Sub
    

        Public Overridable Overloads Function setOrderStatus() As String
        Try
            If JString.compareTo(Me.f_groupId, CommonPhoneStrings.getInstance().f_ZERO) <> 0 Then
                If OrderItemsEntityFactory.getInstance().isEverythingShipped(Me.f_id) Then
                    Me.f_status = OrderHistoryData.f_SHIPPED
                Else
                    Me.f_status = OrderHistoryData.f_PARTIALLYSHIPPED
                End If
            End If
            Dim success As String = "Status successfully set to: " & JR.str(Me.f_status)
            OrderHistoryEntityFactory.getInstance().setStatus(Me.f_id, Me.f_status)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF("Success", Me, "setOrderStatus()")
            End If
            Return success
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to set order status"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "setOrderStatus()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function setOrderStatus(ByVal newStatus As String) As String
        Try
            If newStatus Is Nothing Then
            newStatus = Me.f_status
            End If
            Dim success As String = "Status successfully set to: " & JR.str(newStatus)
            OrderHistoryEntityFactory.getInstance().setStatus(Me.f_id, newStatus)
            Dim orderHistory_ As OrderHistory = OrderHistoryEntityFactory.getInstance().getOrder(Me.f_id)
            Call New OrderStatusEmail(Me.f_abeClientInformation, orderHistory_).process()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF("Success", Me, "setOrderStatus()")
            End If
            Return success
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to view order table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "setOrderStatus(newStatus)", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

