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

    Public Class CustomGravityConstantVelocityMovement
        Inherits BasicConstantVelocityMovement
        Public f_customGravity As Integer
        Public f_gravityUtil As GravityUtil

        Private Sub jfields_CustomGravityConstantVelocityMovement()
            Me.f_gravityUtil = GravityUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal speedBasicDecimal As BasicDecimal, ByVal customGravity As Integer)
            MyBase.New(speedBasicDecimal, New VelocityProperties(CInt(speedBasicDecimal.getUnscaled()), CInt(speedBasicDecimal.getUnscaled())))
            Me.jfields_CustomGravityConstantVelocityMovement()
        
        Me.f_customGravity = customGravity
        End Sub
    

        Public Overloads Overrides Sub process(ByVal layer_ As AllBinaryGameLayer)
        MyBase.process(layer_)
        Me.f_gravityUtil.process(Me.getVelocityProperties(), Me.f_customGravity)
        Dim velocityProperties_ As VelocityProperties = CType(Me.getVelocityProperties(), VelocityProperties)
        velocityProperties_.limitMaxYForwardVelocity()
        End Sub
    End Class

End Namespace

