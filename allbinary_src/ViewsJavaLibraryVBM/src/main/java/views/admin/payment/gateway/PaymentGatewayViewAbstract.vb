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

    Public Class PaymentGatewayViewAbstract
        Inherits TransformInfoHttpComposite
        Public f_paymentGatewayPrimaryKey As PaymentGatewayPrimaryKey
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
        
        Me.getFormData(CType(Me.getPageContext().getRequest(), HttpServletRequest))
        End Sub
    

        Public Overridable Overloads Sub getFormData(ByVal request As HttpServletRequest)
        Dim storeName As String = Me.getWeblisketSession().getStoreName()
        Dim gatewayName As String = request.getParameter(JR.toString(PaymentGatewayData.f_NAME))
        Me.setPaymentGatewayPrimaryKey(New PaymentGatewayPrimaryKey(storeName, gatewayName))
        End Sub
    

        Public Overridable Overloads Function getPaymentGatewayPrimaryKey() As PaymentGatewayPrimaryKey
        Return Me.f_paymentGatewayPrimaryKey
        End Function
    

        Public Overridable Overloads Sub setPaymentGatewayPrimaryKey(ByVal paymentGatewayPrimaryKey_ As PaymentGatewayPrimaryKey)
        Me.f_paymentGatewayPrimaryKey = paymentGatewayPrimaryKey_
        End Sub
    End Class

End Namespace

