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

    Public Class DateRangeOrderHistoryView
        Inherits HttpStoreComponentView
        Implements ValidationComponentInterface, DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_VIEWALLORDERS As String
        Public f_VIEWORDERSINLASTHOUR As String
        Public f_VIEWORDERSINLASTDAY As String
        Public f_VIEWORDERSINLASTWEEK As String
        Public f_VIEWORDERSINLAST30DAYS As String
        Public f_request As HttpServletRequest
        Public f_shipped As String
        Public f_partiallyShipped As String
        Public f_processing As String
        Public f_preprocessing As String
        Public f_cancelled As String
        Public f_dateType As String
        Public f_toDate As String
        Public f_fromDate As String
        Public f_fromYear As String
        Public f_fromMonth As String
        Public f_fromDay As String
        Public f_fromHour As String
        Public f_toYear As String
        Public f_toMonth As String
        Public f_toDay As String
        Public f_toHour As String
        Public f_command As String
        Public f_ON As String
        Public f_MAXLEN As Integer

        Private Sub jfields_DateRangeOrderHistoryView()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_VIEWALLORDERS = "View All"
            Me.f_VIEWORDERSINLASTHOUR = "Last Hour"
            Me.f_VIEWORDERSINLASTDAY = "Last Day"
            Me.f_VIEWORDERSINLASTWEEK = "Last Week"
            Me.f_VIEWORDERSINLAST30DAYS = "30 Days"
            Me.f_ON = "on"
            Me.f_MAXLEN = 15
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_DateRangeOrderHistoryView()
        
        Me.f_request = CType(Me.getPageContext().getRequest(), HttpServletRequest)
        Me.getFormData()
        End Sub
    

        Public Overloads Sub getFormData()
        Me.f_dateType = Me.f_request.getParameter(OrderHistoryData.f_DATETYPE)
        Me.f_preprocessing = Me.f_request.getParameter(OrderHistoryData.f_PREPROCESSINGNAME)
        Me.f_shipped = Me.f_request.getParameter(OrderHistoryData.f_SHIPPEDNAME)
        Me.f_partiallyShipped = Me.f_request.getParameter(OrderHistoryData.f_PARTIALLYSHIPPEDNAME)
        Me.f_processing = Me.f_request.getParameter(OrderHistoryData.f_PROCESSINGNAME)
        Me.f_cancelled = Me.f_request.getParameter(OrderHistoryData.f_CANCELLEDNAME)
        Me.f_fromYear = Me.f_request.getParameter(OrderHistoryData.f_FROMYEAR)
        Me.f_fromMonth = Me.f_request.getParameter(OrderHistoryData.f_FROMMONTH)
        Me.f_fromDay = Me.f_request.getParameter(OrderHistoryData.f_FROMDAY)
        Me.f_fromHour = Me.f_request.getParameter(OrderHistoryData.f_FROMHOUR)
        Me.f_toYear = Me.f_request.getParameter(OrderHistoryData.f_TOYEAR)
        Me.f_toMonth = Me.f_request.getParameter(OrderHistoryData.f_TOMONTH)
        Me.f_toDay = Me.f_request.getParameter(OrderHistoryData.f_TODAY)
        Me.f_toHour = Me.f_request.getParameter(OrderHistoryData.f_TOHOUR)
        Me.f_command = Me.f_request.getParameter(GLOBALS2.f_ADMINCOMMAND)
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
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Attempt to View orders in (fromDate=")
                stringBuffer.append(Me.f_fromDate)
                stringBuffer.append(",toDate=")
                stringBuffer.append(Me.f_toDate)
                stringBuffer.append(") and status")
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "view")
            End If
            Dim node_ As Node = document_.createElement(OrderData.f_ORDERS)
            If (Me.f_preprocessing IsNot Nothing) AndAlso (JString.compareTo(Me.f_preprocessing, Me.f_ON) = 0) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("Adding Preprocessing Orders", Me, "toXmlNode")
                End If
                Dim orderHistoryVector As BasicArrayList = OrderHistoryEntityFactory.getInstance().getOrders(OrderHistoryData.f_PREPROCESSING, Me.f_fromDate, Me.f_toDate)
                Dim size As Integer = orderHistoryVector.size()
                If True Then
                Dim index As Integer = 0
                Do While index < size
                    Dim orderHistory_ As OrderHistory = CType(orderHistoryVector.[get](index), OrderHistory)
                    node_.appendChild(orderHistory_.toXmlNode(document_))
                jcontinue1:
                    index += 1
                Loop
                End If
                jbreak1:
            End If
            If (Me.f_shipped IsNot Nothing) AndAlso (JString.compareTo(Me.f_shipped, Me.f_ON) = 0) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("Adding Shipped Orders", Me, "toXmlNode")
                End If
                Dim orderHistoryVector As BasicArrayList = OrderHistoryEntityFactory.getInstance().getOrders(OrderHistoryData.f_SHIPPED, Me.f_fromDate, Me.f_toDate)
                Dim size As Integer = orderHistoryVector.size()
                If True Then
                Dim index As Integer = 0
                Do While index < size
                    Dim orderHistory_ As OrderHistory = CType(orderHistoryVector.[get](index), OrderHistory)
                    node_.appendChild(orderHistory_.toXmlNode(document_))
                jcontinue2:
                    index += 1
                Loop
                End If
                jbreak2:
            End If
            If (Me.f_partiallyShipped IsNot Nothing) AndAlso (JString.compareTo(Me.f_partiallyShipped, Me.f_ON) = 0) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("Adding Partially Shipped Orders", Me, "toDomNode")
                End If
                Dim orderHistoryVector As BasicArrayList = OrderHistoryEntityFactory.getInstance().getOrders(OrderHistoryData.f_PARTIALLYSHIPPED, Me.f_fromDate, Me.f_toDate)
                Dim size As Integer = orderHistoryVector.size()
                If True Then
                Dim index As Integer = 0
                Do While index < size
                    Dim orderHistory_ As OrderHistory = CType(orderHistoryVector.[get](index), OrderHistory)
                    node_.appendChild(orderHistory_.toXmlNode(document_))
                jcontinue3:
                    index += 1
                Loop
                End If
                jbreak3:
            End If
            If (Me.f_processing IsNot Nothing) AndAlso (JString.compareTo(Me.f_processing, Me.f_ON) = 0) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("Adding Processing Orders", Me, "toXmlNode")
                End If
                Dim orderHistoryVector As BasicArrayList = OrderHistoryEntityFactory.getInstance().getOrders(OrderHistoryData.f_PROCESSING, Me.f_fromDate, Me.f_toDate)
                Dim size As Integer = orderHistoryVector.size()
                If True Then
                Dim index As Integer = 0
                Do While index < size
                    Dim orderHistory_ As OrderHistory = CType(orderHistoryVector.[get](index), OrderHistory)
                    node_.appendChild(orderHistory_.toXmlNode(document_))
                jcontinue4:
                    index += 1
                Loop
                End If
                jbreak4:
            End If
            If (Me.f_cancelled IsNot Nothing) AndAlso (JString.compareTo(Me.f_cancelled, Me.f_ON) = 0) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("Adding Cancelled Orders", Me, "view")
                End If
                Dim orderHistoryVector As BasicArrayList = OrderHistoryEntityFactory.getInstance().getOrders(OrderHistoryData.f_CANCELLED, Me.f_fromDate, Me.f_toDate)
                Dim size As Integer = orderHistoryVector.size()
                If True Then
                Dim index As Integer = 0
                Do While index < size
                    Dim orderHistory_ As OrderHistory = CType(orderHistoryVector.[get](index), OrderHistory)
                    node_.appendChild(orderHistory_.toXmlNode(document_))
                jcontinue5:
                    index += 1
                Loop
                End If
                jbreak5:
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
        Try
            Dim isValid_ As Object = True
            If (Me.f_dateType Is Nothing) OrElse ((JString.compareTo(Me.f_dateType, OrderHistoryData.f_TYPELONG) <> 0) AndAlso (JString.compareTo(Me.f_dateType, OrderHistoryData.f_TYPECAESAR) <> 0)) Then
                isValid_ = False
            End If
            If Me.f_dateType IsNot Nothing Then
                If JString.compareTo(Me.f_dateType, OrderHistoryData.f_TYPELONG) = 0 Then
                    Dim calendar_ As Calendar = Calendar.getInstance()
                    Dim currentTime As Long = calendar_.getTimeInMillis()
                    Dim rangeDate As String = StringUtil.getInstance().f_EMPTY_STRING
                    If JString.compareTo(Me.f_command, Me.f_VIEWORDERSINLASTHOUR) = 0 Then
                        Dim oneHour As Long = ((CLng(60)) * 60) * 1000
                        rangeDate = JR.toString(JR.boxLong(oneHour))
                    ElseIf JString.compareTo(Me.f_command, Me.f_VIEWORDERSINLASTDAY) = 0 Then
                        Dim oneDay As Long = (((CLng(24)) * 60) * 60) * 1000
                        rangeDate = JR.toString(JR.boxLong(oneDay))
                    ElseIf JString.compareTo(Me.f_command, Me.f_VIEWORDERSINLASTWEEK) = 0 Then
                        Dim oneWeek As Long = ((((CLng(7)) * 24) * 60) * 60) * 1000
                        rangeDate = JR.toString(JR.boxLong(oneWeek))
                    ElseIf JString.compareTo(Me.f_command, Me.f_VIEWORDERSINLAST30DAYS) = 0 Then
                        Dim thirtyDays As Long = ((((CLng(30)) * 24) * 60) * 60) * 1000
                        rangeDate = JR.toString(JR.boxLong(thirtyDays))
                    ElseIf JString.compareTo(Me.f_command, Me.f_VIEWALLORDERS) = 0 Then
                        rangeDate = JR.toString(JR.boxLong(currentTime))
                    End If
                    Dim rangeDateLong As Long = JR.longValue(JR.boxLong(rangeDate))
                    Me.f_fromDate = JR.toString(JR.boxLong(currentTime - rangeDateLong))
                    Dim time As String = JString.newString(JR.toString(JR.boxLong(currentTime)))
                    Me.f_toDate = time
                ElseIf JString.compareTo(Me.f_dateType, OrderHistoryData.f_TYPECAESAR) = 0 Then
                    Dim calendar_ As Calendar = Calendar.getInstance()
                    TimeUtil.getInstance().setCalendar(calendar_, Me.f_fromYear, Me.f_fromMonth, Me.f_fromDay, Me.f_fromHour)
                    Me.f_fromDate = JR.toString(JR.boxLong(calendar_.getTimeInMillis()))
                    TimeUtil.getInstance().setCalendar(calendar_, Me.f_toYear, Me.f_toMonth, Me.f_toDay, Me.f_toHour)
                    Me.f_toDate = JR.toString(JR.boxLong(calendar_.getTimeInMillis()))
                End If
                If StringValidationUtil.getInstance().isEmpty(Me.f_toDate) OrElse (JString.length(Me.f_toDate) > Me.f_MAXLEN) Then
                    isValid_ = False
                End If
                If StringValidationUtil.getInstance().isEmpty(Me.f_fromDate) OrElse (JString.length(Me.f_fromDate) > Me.f_MAXLEN) Then
                    isValid_ = False
                End If
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Attempt to View orders in (fromDate=")
                stringBuffer.append(Me.f_fromDate)
                stringBuffer.append(",toDate=")
                stringBuffer.append(Me.f_toDate)
                stringBuffer.append(")")
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_IS_VALID)
            End If
            Return isValid_
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.put("Exception in validation", Me, Me.f_commonStrings.f_IS_VALID, e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function toValidationInfoDoc() As Document
        Return Nothing
        End Function
    

        Public Overridable Overloads Function toValidationInfoNode(ByVal document_ As Document) As Node
        Return Nothing
        End Function
    

        Public Overridable Overloads Function validationInfo() As String
        Try
            Dim result As StringMaker = New StringMaker()
            If (Me.f_dateType Is Nothing) OrElse ((JString.compareTo(Me.f_dateType, OrderHistoryData.f_TYPELONG) <> 0) AndAlso (JString.compareTo(Me.f_dateType, OrderHistoryData.f_TYPECAESAR) <> 0)) Then
                result.append("DATETYPE not recognized")
            End If
            If StringValidationUtil.getInstance().isEmpty(Me.f_toDate) OrElse (JString.length(Me.f_toDate) > Me.f_MAXLEN) Then
                result.append("Invalid To Date")
            End If
            If StringValidationUtil.getInstance().isEmpty(Me.f_fromDate) OrElse (JString.length(Me.f_fromDate) > Me.f_MAXLEN) Then
                result.append("Invalid From Date")
            End If
            Return JR.toString(result)
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put("Failed to generate validation error info", Me, "validationInfo()", e)
            End If
            Return "Error Getting Validation Info"
            Else
                Throw
            End If
        End Try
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

