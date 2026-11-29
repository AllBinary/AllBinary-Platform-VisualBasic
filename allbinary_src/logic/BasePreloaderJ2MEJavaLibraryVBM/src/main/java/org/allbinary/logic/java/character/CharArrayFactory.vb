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

    Public Class CharArrayFactory
        Public f_zeroCharArray As Char()
        Public Shared f_instance As CharArrayFactory

        Shared Sub New()
            CharArrayFactory.f_instance = New CharArrayFactory()
        End Sub

        Public Sub New()
            Me.jfields_CharArrayFactory()
        End Sub

        Private Sub jfields_CharArrayFactory()
            Me.f_zeroCharArray = New Char((0) - 1) {}
        End Sub
    

        Public Shared Overloads Function getInstance() As CharArrayFactory
        Return CharArrayFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getZeroCharArray() As Char()
        Return Me.f_zeroCharArray
        End Function
    End Class

End Namespace

