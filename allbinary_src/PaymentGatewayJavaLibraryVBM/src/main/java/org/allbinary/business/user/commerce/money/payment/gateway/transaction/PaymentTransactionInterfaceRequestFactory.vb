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

    Public Class PaymentTransactionInterfaceRequestFactory
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public Shared f_instance As PaymentTransactionInterfaceRequestFactory

        Shared Sub New()
            PaymentTransactionInterfaceRequestFactory.f_instance = New PaymentTransactionInterfaceRequestFactory()
        End Sub

        Private Sub jfields_PaymentTransactionInterfaceRequestFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As PaymentTransactionInterfaceRequestFactory
        Return PaymentTransactionInterfaceRequestFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_PaymentTransactionInterfaceRequestFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal transformInfoInterface As TransformInfoInterface) As PaymentTransactionInterface
        Try
            Dim httpTransformInfoInterface As TransformInfoHttpInterface = CType(transformInfoInterface, TransformInfoHttpInterface)
            Dim pageContext As PageContext = httpTransformInfoInterface.getPageContext()
            Dim httpServletRequest As HttpServletRequest = CType(pageContext.getRequest(), HttpServletRequest)
            Dim command As String = httpServletRequest.getParameter(GLOBALS2.f_ADMINCOMMAND)
            If (command IsNot Nothing) AndAlso (JString.compareTo(command, GLOBALS2.f_AUTHORIZEFORMEVALBODYONERROR) = 0) Then
                Return Me.generateFromTestData(transformInfoInterface)
            Else
                Dim propertiesHashMap As HashMap = httpTransformInfoInterface.getPropertiesHashMap()
                Dim weblisketSession As WeblisketSession = New WeblisketSession(propertiesHashMap, pageContext)
                Dim storeFrontInterface As StoreFrontInterface = StoreFrontFactory.getInstance(weblisketSession.getStoreName())
                Dim order As OrderInterface = weblisketSession.getOrder()
                Dim orderId As String = order.getId()
                Dim orderHistoryEntityInterface As OrderHistoryEntityInterface = OrderHistoryEntityFactory.getInstance()
                Dim orderReview As OrderHistory = orderHistoryEntityInterface.getOrder(orderId)
                Dim orderPaymentInfo As Payment = orderReview.getPaymentInfo()
                orderPaymentInfo.setTransactionType(JR.toString(TransactionTypeFactory.getInstance().f_SALE))
                orderPaymentInfo.setTenderType(JR.toString(TenderTypeFactory.getInstance().f_CREDITCARD))
                orderReview.setPaymentInfo(orderPaymentInfo)
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PAYMENT) Then
                    Me.f_logUtil.putF(orderReview.getId(), Me, "getPaymentTransactionInterface()")
                End If
                Dim paymentTransactionInterface As PaymentTransactionInterface = PaymentTransactionInterfaceFactory.getInstance().getInstance(orderReview)
                Return paymentTransactionInterface
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PAYMENTERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getPaymentTransactionInterface()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function generateFromTestData(ByVal transformInfoInterface As TransformInfoInterface) As PaymentTransactionInterface
        Try
            Dim httpTransformInfoInterface As TransformInfoHttpInterface = CType(transformInfoInterface, TransformInfoHttpInterface)
            Dim propertiesHashMap As HashMap = httpTransformInfoInterface.getPropertiesHashMap()
            Dim pageContext As PageContext = httpTransformInfoInterface.getPageContext()
            Dim weblisketSession As WeblisketSession = New WeblisketSession(propertiesHashMap, pageContext)
            Dim storeFrontInterface As StoreFrontInterface = StoreFrontFactory.getInstance(weblisketSession.getStoreName())
            Dim httpServletRequest As HttpServletRequest = CType(pageContext.getRequest(), HttpServletRequest)
            Dim gatewayName As String = CType(weblisketSession.getPaymentMethod(), String)
            If StringValidationUtil.getInstance().isEmpty(gatewayName) Then
                gatewayName = httpServletRequest.getParameter(JR.toString(PaymentGatewayData.f_NAME))
            End If
            Dim transactionType As String = httpServletRequest.getParameter(PaymentData.f_TRANSACTIONTYPE)
            Dim tenderType As String = httpServletRequest.getParameter(PaymentData.f_TENDERTYPE)
            Dim payment As Payment = New Payment()
            payment.setTransactionType(transactionType)
            payment.setTenderType(tenderType)
            Dim orderReview As OrderHistory = New OrderHistory(New Basket())
            orderReview.setStoreName(storeFrontInterface.getName())
            orderReview.setPaymentMethod(gatewayName)
            orderReview.setUserName("testing")
            Dim orderId As String = httpServletRequest.getParameter("orderNumber")
            If (orderId Is Nothing) OrElse (JString.compareTo(orderId, StringUtil.getInstance().f_EMPTY_STRING) = 0) Then
                orderId = New OrderIdGenerator().getNext()
                orderReview.setId(orderId)
                Dim account As String = httpServletRequest.getParameter("account")
                Dim expirationDate As String = httpServletRequest.getParameter("expirationDate")
                Dim checkNumber As String = httpServletRequest.getParameter("checkNumber")
                Dim driversLicense As String = httpServletRequest.getParameter("driversLicense")
                Dim magneticInkCheckReader As String = httpServletRequest.getParameter("magneticInkCheckReader")
                Dim aba As String = httpServletRequest.getParameter("aba")
                Dim accountType As String = httpServletRequest.getParameter("accountType")
                Dim name As String = httpServletRequest.getParameter("name")
                payment.setName(name)
                payment.setNumber(account)
                payment.setExpiration(expirationDate)
                payment.setCheckNumber(checkNumber)
                payment.setDriversLicense(driversLicense)
                payment.setMagneticInkCheckReader(magneticInkCheckReader)
                payment.setAba(aba)
                payment.setAccountType(accountType)
                Dim street As String = httpServletRequest.getParameter("street")
                Dim city As String = httpServletRequest.getParameter("city")
                Dim state As String = httpServletRequest.getParameter("state")
                Dim zip As String = httpServletRequest.getParameter("zip")
                Dim streetAddress As StreetAddress = New StreetAddress()
                streetAddress.setName(name)
                streetAddress.setStreet(street)
                streetAddress.setCity(city)
                streetAddress.setState(state)
                streetAddress.setCode(zip)
                Dim email As String = httpServletRequest.getParameter("email")
                Dim amount As String = httpServletRequest.getParameter("amount")
                orderReview.setTotal(New Money(amount))
                orderReview.setBillingAddress(streetAddress)
            Else
                orderReview.setId(orderId)
            End If
            orderReview.setPaymentInfo(payment)
            Dim paymentTransactionInterface As PaymentTransactionInterface = PaymentTransactionInterfaceFactory.getInstance().getInstance(orderReview)
            Return paymentTransactionInterface
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PAYMENTERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "generatePaymentTransactionInterfaceFromTestData()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

