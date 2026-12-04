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

    Public Class ShippingMethods
        Implements ShippingMethodsInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_shippingVector As BasicArrayList
        Public f_defaultShippingMethodInterface As ShippingInterface

        Private Sub jfields_ShippingMethods()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal storeFrontInterface_ As StoreFrontInterface)
            Me.jfields_ShippingMethods()
        Me.f_defaultShippingMethodInterface = New ShippingMethodsFactory(abeClientInformation, storeFrontInterface_).getDefaultInstance()
        Me.f_shippingVector = New ShippingMethodsFactory(abeClientInformation, storeFrontInterface_).getInstance()
        End Sub
    

        Public Overridable Overloads Function [get]() As BasicArrayList
        Return Me.f_shippingVector
        End Function
    

        Public Overridable Overloads Function getShippingInterface(ByVal name As String) As ShippingInterface
        Dim shipping As ShippingInterface = Nothing
        Dim size As Integer = Me.f_shippingVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            shipping = CType(Me.f_shippingVector.[get](index), ShippingInterface)
            If JString.compareTo(name, shipping.getName()) = 0 Then
            Return shipping
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim [error] As String = "Error Finding Shipping: " & JR.str(name)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SHIPPINGERROR) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_EXCEPTION, Me, "getShippingInterface(String name)")
        End If
        Throw JR.toThrow(New JException([error]))
        End Function
    

        Public Overridable Overloads Function getDefault() As ShippingInterface
        Return Me.f_defaultShippingMethodInterface
        End Function

        Private Function jimpl_ShippingMethodsInterface_get_1() As BasicArrayList Implements ShippingMethodsInterface.[get]
            Return Me.[get]()
        End Function

        Private Function jimpl_ShippingMethodsInterface_getShippingInterface_2(ByVal jp0 As String) As ShippingInterface Implements ShippingMethodsInterface.getShippingInterface
            Return Me.getShippingInterface(jp0)
        End Function

        Private Function jimpl_ShippingMethodsInterface_getDefault_3() As ShippingInterface Implements ShippingMethodsInterface.getDefault
            Return Me.getDefault()
        End Function
    End Class

End Namespace

