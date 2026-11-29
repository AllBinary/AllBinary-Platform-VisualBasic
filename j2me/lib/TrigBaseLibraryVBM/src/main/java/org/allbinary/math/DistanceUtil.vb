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

    Public Class DistanceUtil
        Public f_mathUtil As MathUtil
        Public Shared f_instance As DistanceUtil

        Shared Sub New()
            DistanceUtil.f_instance = New DistanceUtil()
        End Sub

        Public Sub New()
            Me.jfields_DistanceUtil()
        End Sub

        Private Sub jfields_DistanceUtil()
            Me.f_mathUtil = MathUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As DistanceUtil
        Return DistanceUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getDistance(ByVal x1 As Integer, ByVal y1 As Integer, ByVal x2 As Integer, ByVal y2 As Integer) As Integer
        Dim dx As Integer = x1 - x2
        Dim dy As Integer = y1 - y2
        Return Me.f_mathUtil.sqrt((dx * dx) + (dy * dy))
        End Function
    End Class

End Namespace

