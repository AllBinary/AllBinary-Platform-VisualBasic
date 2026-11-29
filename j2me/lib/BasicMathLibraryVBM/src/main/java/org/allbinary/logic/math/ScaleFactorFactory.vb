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

    Public Class ScaleFactorFactory
        Public f_DEFAULT_SCALE_FACTOR As Integer
        Public f_DEFAULT_SCALE_VALUE As Integer
        Public Shared f_instance As ScaleFactorFactory

        Shared Sub New()
            ScaleFactorFactory.f_instance = New ScaleFactorFactory()
        End Sub

        Public Sub New()
            Me.jfields_ScaleFactorFactory()
        End Sub

        Private Sub jfields_ScaleFactorFactory()
            Me.f_DEFAULT_SCALE_FACTOR = 10
            Me.f_DEFAULT_SCALE_VALUE = 1024
        End Sub
    

        Public Shared Overloads Function getInstance() As ScaleFactorFactory
        Return ScaleFactorFactory.f_instance
        End Function
    End Class

End Namespace

