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

    Public Class OrderHelper
        Inherits TagHelper
        Public f_logUtil As LogUtil
        Public f_weblisketSession As WeblisketSession
        Public f_storeFrontInterface As StoreFrontInterface
        Public f_propertiesHashMap As HashMap
        Public f_pageContext As PageContext
        Public f_request As HttpServletRequest

        Private Sub jfields_OrderHelper()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_OrderHelper()
        Me.f_propertiesHashMap = propertiesHashMap
        Me.f_pageContext = pageContext
        Me.f_request = CType(pageContext.getRequest(), HttpServletRequest)
        Dim storeName As String = CType(propertiesHashMap.[get](StoreFrontData.getInstance().f_NAME), String)
        If Not (StringValidationUtil.getInstance().isEmpty(storeName)) Then
            Me.f_storeFrontInterface = StoreFrontFactory.getInstance(storeName)
        End If
        Me.f_weblisketSession = New WeblisketSession(Me.f_propertiesHashMap, Me.f_pageContext)
        End Sub
    

        Public Overridable Overloads Function setPaymentGateway() As Object
        Try
            Dim paymentGatewayBoolean As Object = False
            Dim orderInterface_ As OrderInterface = Me.f_weblisketSession.getOrder()
            Dim requestPaymentGateway As String = CType(Me.f_request.getParameter(JR.toString(PaymentGatewayData.f_NAME)), String)
            If Not (StringValidationUtil.getInstance().isEmpty(requestPaymentGateway)) Then
                Me.f_weblisketSession.setPaymentMethod(requestPaymentGateway)
                orderInterface_.setPaymentMethod(requestPaymentGateway)
                paymentGatewayBoolean = True
            End If
            Dim paymentGatewayEntityInterface_ As PaymentGatewayEntity = CType(PaymentGatewayEntityFactory.getInstance(), PaymentGatewayEntity)
            Dim paymentTypeVector As BasicArrayList = paymentGatewayEntityInterface_.findPaymentTypeVectorByStore(Me.f_weblisketSession.getStoreName())
            If paymentTypeVector.size() = 1 Then
                Dim paymentType As BasicPaymentType = CType(paymentTypeVector.[get](0), BasicPaymentType)
                Dim paymentGatewayInterface_ As PaymentGatewayInterface = CType(paymentGatewayEntityInterface_.getPaymentGatewayInterface(Me.f_weblisketSession.getStoreName(), paymentType), PaymentGatewayInterface)
                Dim paymentGateway As String = paymentGatewayInterface_.getName()
                Me.f_weblisketSession.setPaymentMethod(paymentGateway)
                orderInterface_.setPaymentMethod(paymentGateway)
                paymentGatewayBoolean = True
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Successfully set PaymentGateway Order: ")
                stringBuffer.append(orderInterface_.getId())
                stringBuffer.append(" to: ")
                stringBuffer.append(orderInterface_.getPaymentMethod())
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "setPaymentGateway()")
            End If
            Return paymentGatewayBoolean
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Failed to set PaymentGateway for Order: ")
                Try
                    Dim orderInterface_ As OrderInterface = Me.f_weblisketSession.getOrder()
                    If orderInterface_ IsNot Nothing Then
                        stringBuffer.append(orderInterface_.getId())
                        stringBuffer.append(" to: ")
                        stringBuffer.append(orderInterface_.getPaymentMethod())
                    End If
                Catch jex2 As System.Exception
                    Dim jt2 As Object = JR.throwable(jex2)
                    If TypeOf jt2 Is JException Then
                        Dim ex As JException = jt2
                    stringBuffer.append(" Exception Getting")
                    Else
                        Throw
                    End If
                End Try
                Me.f_logUtil.put(JR.toString(stringBuffer), Me, "setPaymentGateway()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function process() As String
        Try
            Dim order_ As OrderInterface = Me.f_weblisketSession.getOrder()
            order_.setStoreName(Me.f_storeFrontInterface.getName())
            Dim result As String = OrderProcessorUtil.getInstance().process(Me.f_weblisketSession.getUserName(), CType(order_, Order))
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF("Successfully Processed Order: " & JR.str(result), Me, "processOrder()")
            End If
            Return result
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Failed to Process Order: ")
            Try
                stringBuffer.append(Me.f_weblisketSession.getOrder().getId())
            Catch jex4 As System.Exception
                Dim jt4 As Object = JR.throwable(jex4)
                If TypeOf jt4 Is JException Then
                    Dim ex As JException = jt4
                stringBuffer.append(" Exception Getting Id")
                Else
                    Throw
                End If
            End Try
            Dim [error] As String = JR.toString(stringBuffer)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_PROCESS, e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

