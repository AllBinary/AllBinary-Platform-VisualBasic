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

    Public Class OrderHistoryView
        Inherits HttpStoreComponentView
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_request As HttpServletRequest
        Public f_shipped As String
        Public f_partiallyShipped As String
        Public f_processing As String
        Public f_preprocessing As String
        Public f_cancelled As String

        Private Sub jfields_OrderHistoryView()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface As TransformInfoInterface)
            MyBase.New(transformInfoInterface)
            Me.jfields_OrderHistoryView()
        
        Me.f_request = CType(Me.getPageContext().getRequest(), HttpServletRequest)
        Me.f_preprocessing = Me.f_request.getParameter(OrderHistoryData.f_PREPROCESSINGNAME)
        Me.f_shipped = Me.f_request.getParameter(OrderHistoryData.f_SHIPPEDNAME)
        Me.f_partiallyShipped = Me.f_request.getParameter(OrderHistoryData.f_PARTIALLYSHIPPEDNAME)
        Me.f_processing = Me.f_request.getParameter(OrderHistoryData.f_PROCESSINGNAME)
        Me.f_cancelled = Me.f_request.getParameter(OrderHistoryData.f_CANCELLEDNAME)
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document As Document) As Node
        Try
            Dim node As Node = document.createElement(OrderData.f_ORDERS)
            Dim orderHistoryEntity As OrderHistoryEntity = New OrderHistoryEntity()
            Dim orderReviewVector As BasicArrayList = orderHistoryEntity.getOrders(Me.getWeblisketSession().getUserName())
            Dim size As Integer = orderReviewVector.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim orderHistory As OrderHistory = CType(orderReviewVector.[get](index), OrderHistory)
                Dim orderHistoryNode As Node = orderHistory.toXmlNode(document)
                Dim orderNode As Node = document.createElement(orderHistory.getPaymentMethod())
                node.appendChild(orderHistory.toXmlNode(document))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Attempt to View a users order history", Me, "view")
            End If
            node.appendChild(ModDomHelper.createNameValueNodes(document, OrderHistoryData.f_PREPROCESSINGNAME, OrderHistoryData.f_PREPROCESSING))
            node.appendChild(ModDomHelper.createNameValueNodes(document, OrderHistoryData.f_PROCESSINGNAME, OrderHistoryData.f_PROCESSING))
            node.appendChild(ModDomHelper.createNameValueNodes(document, OrderHistoryData.f_CANCELLEDNAME, OrderHistoryData.f_CANCELLED))
            node.appendChild(ModDomHelper.createNameValueNodes(document, OrderHistoryData.f_PARTIALLYSHIPPEDNAME, OrderHistoryData.f_PARTIALLYSHIPPED))
            node.appendChild(ModDomHelper.createNameValueNodes(document, OrderHistoryData.f_SHIPPEDNAME, OrderHistoryData.f_SHIPPED))
            node.appendChild(ModDomHelper.createNameValueNodes(document, GLOBALS2.f_VIEWNAME, GLOBALS2.f_VIEW))
            Return node
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_XSLLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "toXmlNode", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub addDomNodeInterfaces()
        Me.addDomNodeInterface(CType(Me, DomNodeInterface))
        End Sub
    

        Public Overloads Overrides Function view() As String
        Try
            Me.addDomNodeInterfaces()
            Return MyBase.view()
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "view()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

