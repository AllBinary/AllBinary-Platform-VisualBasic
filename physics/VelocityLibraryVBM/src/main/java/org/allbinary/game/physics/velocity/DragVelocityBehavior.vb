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

    Public Class DragVelocityBehavior
        Inherits VelocityBehaviorBase
        Public Shared f_instance As DragVelocityBehavior

        Shared Sub New()
            DragVelocityBehavior.f_instance = New DragVelocityBehavior()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Sub reduce(ByVal velocityProperties As BasicVelocityProperties, ByVal nominator As Integer, ByVal denominator As Integer)
        If velocityProperties.getVelocityXBasicDecimalP().getUnscaled() <> 0L Then
            Dim basicDecimal As BasicDecimal = velocityProperties.getVelocityXBasicDecimalP()
            basicDecimal.multiplyint(nominator)
            basicDecimal.divideint(denominator)
        End If
        If velocityProperties.getVelocityYBasicDecimalP().getUnscaled() <> 0L Then
            Dim basicDecimal As BasicDecimal = velocityProperties.getVelocityYBasicDecimalP()
            basicDecimal.multiplyint(nominator)
            basicDecimal.divideint(denominator)
        End If
        End Sub
    

        Public Overloads Overrides Sub reduceX(ByVal velocityProperties As BasicVelocityProperties, ByVal nominator As Integer, ByVal denominator As Integer)
        Dim basicDecimal As BasicDecimal = velocityProperties.getVelocityXBasicDecimalP()
        If basicDecimal.getUnscaled() <> 0L Then
            basicDecimal.multiplyint(nominator)
            basicDecimal.divideint(denominator)
        End If
        End Sub
    

        Public Overloads Overrides Sub reduceY(ByVal velocityProperties As BasicVelocityProperties, ByVal nominator As Integer, ByVal denominator As Integer)
        If velocityProperties.getVelocityYBasicDecimalP().getUnscaled() <> 0L Then
            Dim basicDecimal As BasicDecimal = velocityProperties.getVelocityYBasicDecimalP()
            basicDecimal.multiplyint(nominator)
            basicDecimal.divideint(denominator)
        End If
        End Sub
    End Class

End Namespace

