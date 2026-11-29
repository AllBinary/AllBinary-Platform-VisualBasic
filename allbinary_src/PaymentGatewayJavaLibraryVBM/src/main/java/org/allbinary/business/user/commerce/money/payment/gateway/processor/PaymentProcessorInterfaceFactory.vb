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

    Public Class PaymentProcessorInterfaceFactory
        Public f_logUtil As LogUtil
        Public Shared f_instance As PaymentProcessorInterfaceFactory

        Shared Sub New()
            PaymentProcessorInterfaceFactory.f_instance = New PaymentProcessorInterfaceFactory()
        End Sub

        Private Sub jfields_PaymentProcessorInterfaceFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As PaymentProcessorInterfaceFactory
        Return PaymentProcessorInterfaceFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_PaymentProcessorInterfaceFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal transformInfoInterface As TransformInfoInterface) As PaymentProcessorInterface
        Try
            Dim paymentTransactionInterface As PaymentTransactionInterface = PaymentTransactionInterfaceRequestFactory.getInstance().getInstance(transformInfoInterface)
            Dim gatewayName As String = paymentTransactionInterface.getOrderHistory().getPaymentMethod()
            If Not (StringValidationUtil.getInstance().isEmpty(gatewayName)) Then
                Dim paymentType As PaymentType = PaymentTypeUtil.getInstance().[get](gatewayName)
                Dim paymentProcessorInterfaceFactoryInterface As PaymentProcessorInterfaceFactoryInterface = paymentType.getPaymentProcessorInterfaceFactoryInterface()
                Return CType(paymentProcessorInterfaceFactoryInterface.getInstance(transformInfoInterface, paymentTransactionInterface), PaymentProcessorInterface)
            End If
            Throw JR.toThrow(New JException("Error Getting PaymentProcessorInterface"))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PAYMENTERROR) Then
                Dim commonStrings As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings.f_EXCEPTION, Me, commonStrings.f_GET_INSTANCE, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

