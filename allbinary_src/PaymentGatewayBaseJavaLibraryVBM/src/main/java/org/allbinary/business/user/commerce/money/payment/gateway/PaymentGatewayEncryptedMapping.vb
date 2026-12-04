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

    Public Class PaymentGatewayEncryptedMapping
        Implements TableMappingInterface
        Public f_paymentGatewayInterface As PaymentGatewayInterface
    

        Public Sub New(ByVal paymentGatewayInterface_ As PaymentGatewayInterface)
        Me.f_paymentGatewayInterface = paymentGatewayInterface_
        End Sub
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Return Me.f_paymentGatewayInterface.toHashMap(True)
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Return Me.f_paymentGatewayInterface.toVector(True)
        End Function
    

        Public Overridable Overloads Function getKey() As Object
        Return CObj(Me.f_paymentGatewayInterface.getKey())
        End Function

        Private Function jimpl_TableMappingInterface_getKey_1() As Object Implements TableMappingInterface.getKey
            Return Me.getKey()
        End Function

        Private Function jimpl_TableMappingInterface_toVector_2() As BasicArrayList Implements TableMappingInterface.toVector
            Return Me.toVector()
        End Function

        Private Function jimpl_TableMappingInterface_toHashMap_3() As HashMap Implements TableMappingInterface.toHashMap
            Return Me.toHashMap()
        End Function
    End Class

End Namespace

