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

    Public Class BasicPaymentType
        Public f_name As String
        Public f_value As String
        Public f_paymentGatewayInterfaceFactoryInterface As PaymentGatewayInterfaceFactoryInterface
        Public f_paymentGatewayDomNodeFactoryInterface As PaymentGatewayDomNodeFactoryInterface
    

        Public Sub New(ByVal paymentMethod As String)
        Me.init(paymentMethod)
        End Sub
    

        Public Sub New(ByVal paymentMethod As String, ByVal paymentGatewayInterfaceFactoryInterface_ As PaymentGatewayInterfaceFactoryInterface, ByVal paymentGatewayDomNodeFactoryInterface_ As PaymentGatewayDomNodeFactoryInterface)
        Me.init(paymentMethod)
        Me.f_paymentGatewayInterfaceFactoryInterface = paymentGatewayInterfaceFactoryInterface_
        Me.f_paymentGatewayDomNodeFactoryInterface = paymentGatewayDomNodeFactoryInterface_
        End Sub
    

        Public Overloads Sub init(ByVal paymentMethod As String)
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        Dim UNDERSCORE As String = "_"
        hashMap.put(CommonSeps.getInstance().f_SPACE, UNDERSCORE)
        hashMap.put(AbPathData.getInstance().f_EXTENSION_SEP, UNDERSCORE)
        hashMap.put("-", UNDERSCORE)
        Dim replace_ As Replace = New Replace(hashMap)
        Me.f_name = replace_.all(paymentMethod)
        Me.f_value = paymentMethod
        BasicPaymentTypeUtil.getInstance().add(Me)
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function getValue() As String
        Return Me.f_value
        End Function
    

        Public Overridable Overloads Function getPaymentGatewayInterfaceFactoryInterface() As PaymentGatewayInterfaceFactoryInterface
        If Me.f_paymentGatewayInterfaceFactoryInterface Is Nothing Then
            Throw JR.toThrow(New JException("PaymentGatewayInterfaceFactoryInterface is Null"))
        End If
        Return Me.f_paymentGatewayInterfaceFactoryInterface
        End Function
    

        Public Overridable Overloads Function getPaymentGatewayDomNodeFactoryInterface() As PaymentGatewayDomNodeFactoryInterface
        If Me.f_paymentGatewayDomNodeFactoryInterface Is Nothing Then
            Throw JR.toThrow(New JException("PaymentGatewayDomNodeFactoryInterface is Null"))
        End If
        Return Me.f_paymentGatewayDomNodeFactoryInterface
        End Function
    

        Public Overridable Overloads Function getKey() As Object
        Return Me.getName()
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Dim vector_ As BasicArrayList = New BasicArrayListD()
        vector_.add(Me.f_name)
        vector_.add(Me.f_value)
        Return vector_
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(JR.toString(PaymentGatewayData.f_NAME), Me.f_name)
        hashMap.put(JR.toString(PaymentGatewayData.f_VALUE), Me.f_value)
        Return hashMap
        End Function
    

        Public Overrides Function ToString() As String
        Return Me.f_name
        End Function
    End Class

End Namespace

