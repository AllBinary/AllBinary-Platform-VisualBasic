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

    Public Class NoMovementFactory
        Public f_movement As Movement
        Public Shared f_instance As NoMovementFactory

        Shared Sub New()
            NoMovementFactory.f_instance = New NoMovementFactory()
        End Sub

        Public Sub New()
            Me.jfields_NoMovementFactory()
        End Sub

        Private Sub jfields_NoMovementFactory()
            Me.f_movement = New Movement()
        End Sub
    

        Public Shared Overloads Function getInstance() As NoMovementFactory
        Return NoMovementFactory.f_instance
        End Function
    

        Public Overloads Function getMovmentInstance() As Movement
        Return Me.f_movement
        End Function
    End Class

End Namespace

