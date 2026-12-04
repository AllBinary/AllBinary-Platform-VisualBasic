' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class PreciseConstantVelocityMovement
        Inherits BasicConstantVelocityMovement
        Public f_accumulatedX As Integer
        Public f_accumulatedY As Integer
        Public f_accumulatedZ As Integer
        Public f_factorValue As Integer

        Private Sub jfields_PreciseConstantVelocityMovement()
            Me.f_factorValue = ScaleFactorFactory.getInstance().f_DEFAULT_SCALE_VALUE
        End Sub
    

        Public Sub New(ByVal basicDecimal_ As BasicDecimal, ByVal velocityProperties As BasicVelocityProperties)
            MyBase.New(basicDecimal_, velocityProperties)
            Me.jfields_PreciseConstantVelocityMovement()
        
        End Sub
    

        Public Overloads Overrides Sub init(ByVal speedBasicDecimal As BasicDecimal, ByVal angle As Integer, ByVal otherAngle As Integer)
        End Sub
    

        Public Overloads Overrides Sub process(ByVal layer_ As AllBinaryGameLayer)
        Dim mathUtil_ As MathUtil = MathUtil.getInstance()
        Dim velocityProperties As BasicVelocityProperties = Me.getVelocityProperties()
        Me.f_accumulatedX = CInt((Me.f_accumulatedX + velocityProperties.getVelocityXBasicDecimalP().getUnscaled()))
        Me.f_accumulatedY = CInt((Me.f_accumulatedY + velocityProperties.getVelocityYBasicDecimalP().getUnscaled()))
        Me.f_accumulatedZ = CInt((Me.f_accumulatedZ + velocityProperties.getVelocityZBasicDecimalP().getUnscaled()))
        layer_.moveDXYZ(Me.f_accumulatedX \ Me.f_factorValue, Me.f_accumulatedY \ Me.f_factorValue, Me.f_accumulatedZ \ Me.f_factorValue)
        If mathUtil_.abs(Me.f_accumulatedX) > Me.f_factorValue Then
            Me.f_accumulatedX = 0
        End If
        If mathUtil_.abs(Me.f_accumulatedY) > Me.f_factorValue Then
            Me.f_accumulatedY = 0
        End If
        If mathUtil_.abs(Me.f_accumulatedZ) > Me.f_factorValue Then
            Me.f_accumulatedZ = 0
        End If
        End Sub
    End Class

End Namespace

