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

    Public Class PaymentTransactionInterfaceFactory
        Public f_logUtil As LogUtil
        Public Shared f_instance As PaymentTransactionInterfaceFactory

        Shared Sub New()
            PaymentTransactionInterfaceFactory.f_instance = New PaymentTransactionInterfaceFactory()
        End Sub

        Private Sub jfields_PaymentTransactionInterfaceFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As PaymentTransactionInterfaceFactory
        Return PaymentTransactionInterfaceFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_PaymentTransactionInterfaceFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal orderReview As OrderHistory) As PaymentTransactionInterface
        Try
            Dim gatewayName As String = orderReview.getPaymentMethod()
            If gatewayName IsNot Nothing Then
                Dim paymentType_ As PaymentType = PaymentTypeUtil.getInstance().[get](gatewayName)
                Dim paymentTransactionInterfaceFactoryInterface_ As PaymentTransactionInterfaceFactoryInterface = paymentType_.getPaymentTransactionInterfaceFactoryInterface()
                Dim paymentTransactionInterface_ As PaymentTransactionInterface = paymentTransactionInterfaceFactoryInterface_.getInstance(orderReview)
                Return paymentTransactionInterface_
            End If
            Throw JR.toThrow(New JException("Failed to create PaymentTransactionInterface: " & "GatewayName is: " & JR.str(gatewayName)))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PAYMENTERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put("Failed to generate test data", Me, commonStrings_.f_GET_INSTANCE, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

