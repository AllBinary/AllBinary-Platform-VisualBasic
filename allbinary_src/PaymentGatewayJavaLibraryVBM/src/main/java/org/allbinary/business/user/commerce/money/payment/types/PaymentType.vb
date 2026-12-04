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

    Public Class PaymentType
        Public f_basicPaymentType As BasicPaymentType
        Public f_paymentTransactionInterfaceFactoryInterface As PaymentTransactionInterfaceFactoryInterface
        Public f_paymentProcessorInterfaceFactoryInterface As PaymentProcessorInterfaceFactoryInterface
    

        Public Sub New(ByVal basicPaymentType_ As BasicPaymentType)
        Me.f_basicPaymentType = basicPaymentType_
        Me.f_paymentTransactionInterfaceFactoryInterface = Nothing
        Me.f_paymentProcessorInterfaceFactoryInterface = Nothing
        PaymentTypeUtil.getInstance().add(Me)
        End Sub
    

        Public Sub New(ByVal basicPaymentType_ As BasicPaymentType, ByVal paymentTransactionInterfaceFactoryInterface_ As PaymentTransactionInterfaceFactoryInterface, ByVal paymentProcessorInterfaceFactoryInterface_ As PaymentProcessorInterfaceFactoryInterface)
        Me.f_basicPaymentType = basicPaymentType_
        Me.f_paymentTransactionInterfaceFactoryInterface = paymentTransactionInterfaceFactoryInterface_
        Me.f_paymentProcessorInterfaceFactoryInterface = paymentProcessorInterfaceFactoryInterface_
        PaymentTypeUtil.getInstance().add(Me)
        End Sub
    

        Public Overridable Overloads Function getPaymentTransactionInterfaceFactoryInterface() As PaymentTransactionInterfaceFactoryInterface
        If Me.f_paymentTransactionInterfaceFactoryInterface Is Nothing Then
            Throw JR.toThrow(New JException("PaymentTransactionInterfaceFactoryInterface is Null"))
        End If
        Return Me.f_paymentTransactionInterfaceFactoryInterface
        End Function
    

        Public Overridable Overloads Function getPaymentProcessorInterfaceFactoryInterface() As PaymentProcessorInterfaceFactoryInterface
        If Me.f_paymentProcessorInterfaceFactoryInterface Is Nothing Then
            Throw JR.toThrow(New JException("PaymentProcessorInterfaceFactoryInterface is Null"))
        End If
        Return Me.f_paymentProcessorInterfaceFactoryInterface
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Dim vector_ As BasicArrayList = New BasicArrayListD()
        vector_.addAllList(Me.getBasicPaymentType().toVector())
        If Me.f_paymentTransactionInterfaceFactoryInterface IsNot Nothing Then
            vector_.add(JR.getClass(Me.f_paymentTransactionInterfaceFactoryInterface))
        End If
        If Me.f_paymentProcessorInterfaceFactoryInterface IsNot Nothing Then
            vector_.add(JR.getClass(Me.f_paymentProcessorInterfaceFactoryInterface))
        End If
        Return vector_
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.putAll(Me.getBasicPaymentType().toHashMap())
        If Me.f_paymentTransactionInterfaceFactoryInterface IsNot Nothing Then
            hashMap.put(JR.toString(PaymentGatewayData.f_PAYMENTTRANSACTIONINTERFACEFACTORYINTERFACE), JR.getClass(Me.f_paymentTransactionInterfaceFactoryInterface))
        End If
        If Me.f_paymentProcessorInterfaceFactoryInterface IsNot Nothing Then
            hashMap.put(JR.toString(PaymentGatewayData.f_PAYMENTPROCESSORINTERFACEFACTORYINTERFACE), JR.getClass(Me.f_paymentProcessorInterfaceFactoryInterface))
        End If
        Return hashMap
        End Function
    

        Public Overridable Overloads Function getBasicPaymentType() As BasicPaymentType
        Return Me.f_basicPaymentType
        End Function
    End Class

End Namespace

