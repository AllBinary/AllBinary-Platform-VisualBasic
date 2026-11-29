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

    Public Class BasicAccelerationProperties
        Public f_forward As Integer
        Public f_reverse As Integer
    

        Public Sub New(ByVal forward As Integer, ByVal reverse As Integer)
        Me.setForward(forward)
        Me.setReverse(reverse)
        End Sub
    

        Public Overridable Overloads Sub setReverse(ByVal reverse As Integer)
        Me.f_reverse = reverse
        End Sub
    

        Public Overridable Overloads Function getReverse() As Integer
        Return Me.f_reverse
        End Function
    

        Public Overridable Overloads Sub setForward(ByVal forward As Integer)
        Me.f_forward = forward
        End Sub
    

        Public Overridable Overloads Function getForward() As Integer
        Return Me.f_forward
        End Function
    End Class

End Namespace

