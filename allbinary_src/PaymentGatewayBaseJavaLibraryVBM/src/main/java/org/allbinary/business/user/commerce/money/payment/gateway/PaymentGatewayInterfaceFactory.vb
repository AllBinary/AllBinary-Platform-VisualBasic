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

    Public Class PaymentGatewayInterfaceFactory
        Implements PaymentGatewayInterfaceFactoryInterface
        Public f_logUtil As LogUtil

        Private Sub jfields_PaymentGatewayInterfaceFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_PaymentGatewayInterfaceFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal httpServletRequest As HttpServletRequest) As PaymentGatewayInterface
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PAYMENT) Then
                Me.f_logUtil.putF("Getting", Me, commonStrings_.f_GET_INSTANCE)
            End If
            Return Me.getInstance(New RequestParams(httpServletRequest).toHashMap())
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PAYMENTERROR) Then
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "getInstance(HttpServletRequest)", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal paymentType As BasicPaymentType) As PaymentGatewayInterface
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(JR.toString(PaymentGatewayData.f_NAME), paymentType.getName())
        Return Me.getInstance(hashMap)
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal hashMap As HashMap) As PaymentGatewayInterface
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Try
            Dim gatewayName As String = CType(hashMap.[get](JR.toString(PaymentGatewayData.f_NAME)), String)
            Dim paymentType As BasicPaymentType = BasicPaymentTypeUtil.getInstance().[get](gatewayName)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PAYMENT) Then
                Me.f_logUtil.putF("Getting PaymentGatewayInterface for PaymentType: " & JR.str(paymentType.getName()) & " with: " & JR.str(hashMap), Me, commonStrings_.f_GET_INSTANCE)
            End If
            Dim paymentGatewayInterfaceFactoryInterface_ As PaymentGatewayInterfaceFactoryInterface = paymentType.getPaymentGatewayInterfaceFactoryInterface()
            Return paymentGatewayInterfaceFactoryInterface_.getInstance(hashMap)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PAYMENTERROR) Then
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_GET_INSTANCE, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_PaymentGatewayInterfaceFactoryInterface_getInstance_1(ByVal jp0 As HashMap) As PaymentGatewayInterface Implements PaymentGatewayInterfaceFactoryInterface.getInstance
            Return Me.getInstance(jp0)
        End Function
    End Class

End Namespace

