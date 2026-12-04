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

    Public Class PaymentGatewayComponent
        Inherits HttpStoreComponentView
        Public f_logUtil As LogUtil
        Public f_paymentGatewayInterface As PaymentGatewayInterface

        Private Sub jfields_PaymentGatewayComponent()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal paymentGatewayInterface_ As PaymentGatewayInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_PaymentGatewayComponent()
        
        Me.f_paymentGatewayInterface = paymentGatewayInterface_
        End Sub
    

        Public Overridable Overloads Sub addDomNodeInterfaces()
        Dim paymentType As BasicPaymentType = BasicPaymentTypeUtil.getInstance().[get](Me.f_paymentGatewayInterface.getName())
        Dim paymentGatewayDomNodeFactoryInterface_ As PaymentGatewayDomNodeFactoryInterface = paymentType.getPaymentGatewayDomNodeFactoryInterface()
        Dim domNodeInterface_ As DomNodeInterface = CType(paymentGatewayDomNodeFactoryInterface_.getInstance(Me.f_paymentGatewayInterface), DomNodeInterface)
        Me.addDomNodeInterface(domNodeInterface_)
        End Sub
    

        Public Overloads Overrides Function view() As String
        Try
            Me.addDomNodeInterfaces()
            Return MyBase.view()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to view payment gateway"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "view()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

