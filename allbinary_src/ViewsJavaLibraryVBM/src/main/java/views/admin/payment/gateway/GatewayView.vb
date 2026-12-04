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

    Public Class GatewayView
        Inherits PaymentGatewayViewAbstract
        Public f_logUtil As LogUtil

        Private Sub jfields_GatewayView()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_GatewayView()
        
        End Sub
    

        Public Overloads Overrides Sub getFormData(ByVal request As HttpServletRequest)
        MyBase.getFormData(request)
        If StringValidationUtil.getInstance().isEmpty(Me.getPaymentGatewayPrimaryKey().getName()) Then
            Me.getPaymentGatewayPrimaryKey().setName(Me.getWeblisketSession().getPaymentMethod())
        End If
        End Sub
    

        Public Overridable Overloads Function view() As String
        Try
            Dim paymentGatewayInterface_ As PaymentGatewayInterface = PaymentGatewayEntityFactory.getInstance().getPaymentGatewayInterface(Me.getPaymentGatewayPrimaryKey().getStoreName(), BasicPaymentTypeUtil.getInstance().[get](Me.getPaymentGatewayPrimaryKey().getName()))
            Return New PaymentGatewayComponent(Me.getTransformInfoInterface(), paymentGatewayInterface_).view()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "edit()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

