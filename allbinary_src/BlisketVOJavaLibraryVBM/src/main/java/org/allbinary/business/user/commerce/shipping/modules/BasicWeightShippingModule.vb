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

    Public Class BasicWeightShippingModule
        Implements ShippingInterface
        Public f_commonStrings As CommonStrings
        Public f_name As String
        Public f_description As String

        Private Sub jfields_BasicWeightShippingModule()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_name = "Basic Shipping (5 to 7 working days)"
            Me.f_description = "We will soon provide a variety of shipping methods."
        End Sub
    

        Public Sub New()
            Me.jfields_BasicWeightShippingModule()
        End Sub
    

        Public Overridable Overloads Function getCost(ByVal order As OrderInterface) As Money
        Dim basket As BasketInterface = order.getBasket()
        Dim money_ As Money = New Money()
        money_.add(basket.getTotalWeight())
        money_.multiply(1)
        money_.add("3.50")
        Return money_
        End Function
    

        Public Overridable Overloads Function getDescription() As String
        Return Me.f_description
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function

        Private Function jimpl_ShippingInterface_getCost_1(ByVal jp0 As OrderInterface) As Money Implements ShippingInterface.getCost
            Return Me.getCost(jp0)
        End Function

        Private Function jimpl_ShippingInterface_getName_2() As String Implements ShippingInterface.getName
            Return Me.getName()
        End Function

        Private Function jimpl_ShippingInterface_getDescription_3() As String Implements ShippingInterface.getDescription
            Return Me.getDescription()
        End Function
    End Class

End Namespace

