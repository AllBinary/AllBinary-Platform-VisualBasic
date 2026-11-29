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

    Public Class CreditCardTypeFactory
        Public f_VISA As CreditCardType
        Public f_MASTERCARD As CreditCardType
        Public f_DISCOVER As CreditCardType
        Public f_AMERICANEXPRESS As CreditCardType
        Public Shared f_instance As CreditCardTypeFactory

        Shared Sub New()
            CreditCardTypeFactory.f_instance = New CreditCardTypeFactory()
        End Sub

        Public Sub New()
            Me.jfields_CreditCardTypeFactory()
        End Sub

        Private Sub jfields_CreditCardTypeFactory()
            Me.f_VISA = New CreditCardType("Visa")
            Me.f_MASTERCARD = New CreditCardType("MasterCard")
            Me.f_DISCOVER = New CreditCardType("Discover")
            Me.f_AMERICANEXPRESS = New CreditCardType("AMX")
        End Sub
    

        Public Shared Overloads Function getInstance() As CreditCardTypeFactory
        Return CreditCardTypeFactory.f_instance
        End Function
    End Class

End Namespace

