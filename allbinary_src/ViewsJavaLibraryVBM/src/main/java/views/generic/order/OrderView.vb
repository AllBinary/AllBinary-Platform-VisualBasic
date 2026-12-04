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

    Public Class OrderView
        Inherits HttpStoreComponentView
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_request As HttpServletRequest
        Public f_order As Order
        Public f_orderHistory As OrderHistory
        Public f_basketReview As BasketReview

        Private Sub jfields_OrderView()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_OrderView()
        
        Me.f_request = CType(Me.getPageContext().getRequest(), HttpServletRequest)
        Me.getFormData()
        End Sub
    

        Public Overloads Sub getFormData()
        Dim id_ As String = Me.f_request.getParameter(OrderData.f_ID)
        If id_ Is Nothing Then
            id_ = Me.getWeblisketSession().getOrder().getId()
        End If
        Me.f_order = New Order(New Basket())
        Me.f_order.setId(id_)
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Try
            Dim orderHistoryNode As Node = Me.f_orderHistory.toXmlNode(document_)
            Dim node_ As Node = document_.createElement(Me.f_orderHistory.getPaymentMethod())
            orderHistoryNode.appendChild(Me.f_basketReview.toXmlNode(document_))
            node_.appendChild(orderHistoryNode)
            Return node_
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_XSLLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "toXmlNode", e)
            End If
            Return Nothing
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

