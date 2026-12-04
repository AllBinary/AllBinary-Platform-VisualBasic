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

    Public Class UserNameOrderHistoryView
        Inherits HttpStoreComponentView
        Implements ValidationComponentInterface, DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_request As HttpServletRequest
        Public f_userName As String
        Public f_shipped As String
        Public f_partiallyShipped As String
        Public f_processing As String
        Public f_preprocessing As String
        Public f_cancelled As String
        Public f_ON As String

        Private Sub jfields_UserNameOrderHistoryView()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_ON = "on"
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_UserNameOrderHistoryView()
        
        Me.f_request = CType(Me.getPageContext().getRequest(), HttpServletRequest)
        Me.f_userName = Me.f_request.getParameter(UserData.f_USERNAME)
        Me.f_preprocessing = Me.f_request.getParameter(OrderHistoryData.f_PREPROCESSINGNAME)
        Me.f_shipped = Me.f_request.getParameter(OrderHistoryData.f_SHIPPEDNAME)
        Me.f_partiallyShipped = Me.f_request.getParameter(OrderHistoryData.f_PARTIALLYSHIPPEDNAME)
        Me.f_processing = Me.f_request.getParameter(OrderHistoryData.f_PROCESSINGNAME)
        Me.f_cancelled = Me.f_request.getParameter(OrderHistoryData.f_CANCELLEDNAME)
        End Sub
    

        Public Overridable Overloads Sub addDomNodeInterfaces()
        Me.addDomNodeInterface(CType(Me, DomNodeInterface))
        End Sub
    

        Public Overloads Overrides Function view() As String
        Try
            Me.addDomNodeInterfaces()
            Return MyBase.view()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "view()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Try
            Dim node_ As Node = document_.createElement(OrderData.f_ORDERS)
            Dim orderHistoryEntity_ As OrderHistoryEntity = New OrderHistoryEntity()
            Dim orderReviewVector As BasicArrayList = orderHistoryEntity_.getOrders(Me.f_userName)
            Dim size As Integer = orderReviewVector.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim orderHistory_ As OrderHistory = CType(orderReviewVector.[get](index), OrderHistory)
                Dim orderHistoryNode As Node = orderHistory_.toXmlNode(document_)
                Dim orderNode As Node = document_.createElement(orderHistory_.getPaymentMethod())
                node_.appendChild(orderHistory_.toXmlNode(document_))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Attempt to View a users order history", Me, "view")
            End If
            node_.appendChild(ModDomHelper.createNameValueNodes(document_, OrderHistoryData.f_PREPROCESSINGNAME, OrderHistoryData.f_PREPROCESSING))
            node_.appendChild(ModDomHelper.createNameValueNodes(document_, OrderHistoryData.f_PROCESSINGNAME, OrderHistoryData.f_PROCESSING))
            node_.appendChild(ModDomHelper.createNameValueNodes(document_, OrderHistoryData.f_CANCELLEDNAME, OrderHistoryData.f_CANCELLED))
            node_.appendChild(ModDomHelper.createNameValueNodes(document_, OrderHistoryData.f_PARTIALLYSHIPPEDNAME, OrderHistoryData.f_PARTIALLYSHIPPED))
            node_.appendChild(ModDomHelper.createNameValueNodes(document_, OrderHistoryData.f_SHIPPEDNAME, OrderHistoryData.f_SHIPPED))
            node_.appendChild(ModDomHelper.createNameValueNodes(document_, GLOBALS2.f_VIEWNAME, GLOBALS2.f_VIEW))
            Return node_
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_XSLLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "toXmlNode", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function isValid() As Object
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Started", Me, Me.f_commonStrings.f_IS_VALID)
        End If
        If JR.same(UserName.getInstance().isValid(Me.f_userName), True) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function toValidationInfoDoc() As Document
        Return Nothing
        End Function
    

        Public Overridable Overloads Function toValidationInfoNode(ByVal document_ As Document) As Node
        Return Nothing
        End Function
    

        Public Overridable Overloads Function validationInfo() As String
        If Me.f_userName Is Nothing Then
        Return "No User Name Specified<br />"
        End If
        If JR.same(UserName.getInstance().isValid(Me.f_userName), False) Then
            Return "Invalid User Name<br />"
        End If
        Return "Unknown Error<br />"
        End Function
    

        Public Overloads Overrides Function getTransformInfoInterface() As TransformInfoInterface
        Return MyBase.getTransformInfoInterface()
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function

        Private Function jimpl_TransformInterface_getTypeId_1() As Integer Implements TransformInterface.getTypeId
            Return Me.getTypeId()
        End Function

        Private Sub jimpl_TransformInterface_setTransformDocumentInterface_2(ByVal jp0 As TransformDocumentInterface) Implements TransformInterface.setTransformDocumentInterface
            Me.setTransformDocumentInterface(jp0)
        End Sub

        Private Function jimpl_TransformInterface_getTransformDocumentInterface_3() As TransformDocumentInterface Implements TransformInterface.getTransformDocumentInterface
            Return Me.getTransformDocumentInterface()
        End Function

        Private Function jimpl_TransformInterface_view_4() As String Implements TransformInterface.view
            Return Me.view()
        End Function

        Private Function jimpl_ValidationInterface_isValid_1() As Object Implements ValidationInterface.isValid
            Return Me.isValid()
        End Function

        Private Function jimpl_ValidationInterface_toValidationInfoNode_2(ByVal jp0 As Document) As Node Implements ValidationInterface.toValidationInfoNode
            Return Me.toValidationInfoNode(jp0)
        End Function

        Private Function jimpl_ValidationInterface_toValidationInfoDoc_3() As Document Implements ValidationInterface.toValidationInfoDoc
            Return Me.toValidationInfoDoc()
        End Function

        Private Function jimpl_ValidationInterface_validationInfo_4() As String Implements ValidationInterface.validationInfo
            Return Me.validationInfo()
        End Function

        Private Function jimpl_DomDocumentMappingInterface_toXmlDoc_1() As Document Implements DomDocumentMappingInterface.toXmlDoc
            Return Me.toXmlDoc()
        End Function

        Private Function jimpl_CompositeTransformInfoInterface_getTransformInfoInterface_1() As TransformInfoInterface Implements CompositeTransformInfoInterface.getTransformInfoInterface
            Return Me.getTransformInfoInterface()
        End Function
    End Class

End Namespace

