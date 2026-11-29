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

    Public Class PickUpShippingModule
        Implements ShippingInterface
        Public f_commonStrings As CommonStrings
        Public f_name As String
        Public f_description As String

        Private Sub jfields_PickUpShippingModule()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_name = "No Shipping (For Pickup Orders Only)"
            Me.f_description = "This shipping method is for pickup orders only."
        End Sub
    

        Public Sub New()
            Me.jfields_PickUpShippingModule()
        End Sub
    

        Public Overridable Overloads Function getCost(ByVal order As OrderInterface) As Money
        Return New Money()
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

