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

    Public Class AndroidInfoFactory
        Public f_version As Integer
        Public Shared f_instance As AndroidInfoFactory

        Shared Sub New()
            AndroidInfoFactory.f_instance = New AndroidInfoFactory()
        End Sub

        Public Sub New()
            Me.jfields_AndroidInfoFactory()
        End Sub

        Private Sub jfields_AndroidInfoFactory()
            Me.f_version = JInteger.parseInt(Build.f_VERSION.f_SDK)
        End Sub
    

        Public Shared Overloads Function getInstance() As AndroidInfoFactory
        Return AndroidInfoFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getVersion() As Integer
        Return Me.f_version
        End Function
    End Class

End Namespace

