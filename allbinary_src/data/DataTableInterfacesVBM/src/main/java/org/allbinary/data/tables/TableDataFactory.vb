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

    Public Class TableDataFactory
        Public f_INTEGER_MAX_VALUE_STRING As String
        Public f_ZERO_STRING As String
        Public Shared f_instance As TableDataFactory

        Shared Sub New()
            TableDataFactory.f_instance = New TableDataFactory()
        End Sub

        Public Sub New()
            Me.jfields_TableDataFactory()
        End Sub

        Private Sub jfields_TableDataFactory()
            Me.f_INTEGER_MAX_VALUE_STRING = JInteger.toString(JInteger.f_MAX_VALUE)
            Me.f_ZERO_STRING = CommonPhoneStrings.getInstance().f_ZERO
        End Sub
    

        Public Shared Overloads Function getInstance() As TableDataFactory
        Return TableDataFactory.f_instance
        End Function
    End Class

End Namespace

