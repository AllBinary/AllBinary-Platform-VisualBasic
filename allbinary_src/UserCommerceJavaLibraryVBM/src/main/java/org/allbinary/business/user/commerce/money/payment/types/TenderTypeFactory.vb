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

    Public Class TenderTypeFactory
        Public f_CREDITCARD As TenderType
        Public f_CHECK As TenderType
        Public f_ACH As TenderType
        Public Shared f_instance As TenderTypeFactory

        Shared Sub New()
            TenderTypeFactory.f_instance = New TenderTypeFactory()
        End Sub

        Public Sub New()
            Me.jfields_TenderTypeFactory()
        End Sub

        Private Sub jfields_TenderTypeFactory()
            Me.f_CREDITCARD = New TenderType("Credit Card")
            Me.f_CHECK = New TenderType("Check")
            Me.f_ACH = New TenderType("Ach")
        End Sub
    

        Public Shared Overloads Function getInstance() As TenderTypeFactory
        Return TenderTypeFactory.f_instance
        End Function
    End Class

End Namespace

