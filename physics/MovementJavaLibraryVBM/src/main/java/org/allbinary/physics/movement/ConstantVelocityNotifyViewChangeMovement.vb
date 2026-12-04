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

    Public Class ConstantVelocityNotifyViewChangeMovement
        Inherits Movement
        Public f_basicVelocityProperties As BasicVelocityProperties
        Public f_speedBasicDecimal As BasicDecimal
        Public f_axisMathVectorUtil As AxisMathVectorUtil

        Private Sub jfields_ConstantVelocityNotifyViewChangeMovement()
            Me.f_axisMathVectorUtil = AxisMathVectorUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_ConstantVelocityNotifyViewChangeMovement()
        Me.f_speedBasicDecimal = BasicDecimal.f_ZERO_BIGDECIMAL
        Me.f_basicVelocityProperties = New BasicVelocityProperties()
        End Sub
    

        Public Overloads Overrides Sub init(ByVal speedBasicDecimal As BasicDecimal, ByVal angle_ As Integer, ByVal otherAngle As Integer)
        Me.f_speedBasicDecimal = speedBasicDecimal
        Dim angleFactory_ As AngleFactory = AngleFactory.getInstance()
        Me.f_basicVelocityProperties.setVelocityWithBigDecimal(speedBasicDecimal, angleFactory_.getAt(angle_), angleFactory_.getAt(otherAngle))
        End Sub
    

        Public Overridable Overloads Sub moveOutsideRadius(ByVal layer_ As AllBinaryLayer, ByVal radius As Long, ByVal angle_ As Integer, ByVal otherAngle As Integer)
        Dim scaleFactorValue As Integer = Me.f_speedBasicDecimal.getScaledFactorValue()
        Dim xVector As Integer = CInt((Me.f_axisMathVectorUtil.calculateX(radius, angle_) \ scaleFactorValue))
        Dim yVector As Integer = CInt((Me.f_axisMathVectorUtil.calculateY(radius, angle_) \ scaleFactorValue))
        Dim zVector As Integer = CInt((Me.f_axisMathVectorUtil.calculateZ(radius, otherAngle) \ scaleFactorValue))
        layer_.moveDXYZ(xVector, yVector, zVector)
        End Sub
    

        Public Overloads Overrides Sub process(ByVal layer_ As AllBinaryGameLayer)
        Dim x As Integer = Me.f_basicVelocityProperties.getVelocityXBasicDecimalP().getScaled()
        Dim y As Integer = Me.f_basicVelocityProperties.getVelocityYBasicDecimalP().getScaled()
        Dim z As Integer = Me.f_basicVelocityProperties.getVelocityZBasicDecimalP().getScaled()
        layer_.moveDXYZ(x, y, z)
        If ((x <> 0) OrElse (y <> 0)) OrElse (z <> 0) Then
            layer_.onViewPositionChangeEvent()
        End If
        End Sub
    

        Public Overloads Overrides Sub [stop]()
        Me.f_basicVelocityProperties.zero()
        End Sub
    End Class

End Namespace

