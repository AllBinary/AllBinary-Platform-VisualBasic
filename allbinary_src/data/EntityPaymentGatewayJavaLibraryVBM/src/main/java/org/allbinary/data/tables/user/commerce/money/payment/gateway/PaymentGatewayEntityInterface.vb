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

    Public Interface PaymentGatewayEntityInterface
        Inherits BasicDataTableInterface
        Overloads Function getPaymentGatewayInterface(ByVal storeName As String, ByVal paymentType As BasicPaymentType) As PaymentGatewayInterface
        Overloads Function findPaymentTypeVectorByStore(ByVal storeName As String) As BasicArrayList
        Overloads Sub remove(ByVal storeName As String, ByVal paymentType As BasicPaymentType)
        Overloads Sub add(ByVal paymentGatewayInterface_ As PaymentGatewayInterface)
        Overloads Sub update(ByVal paymentGatewayInterface_ As PaymentGatewayInterface)
    End Interface

End Namespace

