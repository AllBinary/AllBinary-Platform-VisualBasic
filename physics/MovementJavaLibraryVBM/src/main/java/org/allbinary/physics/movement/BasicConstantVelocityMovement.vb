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

    Public Class BasicConstantVelocityMovement
        Inherits Movement
        Implements VelocityInterfaceCompositeInterface
        Public f_velocityProperties As BasicVelocityProperties
        Public f_speedBasicDecimal As BasicDecimal
        Public f_axisMathVectorUtil As AxisMathVectorUtil

        Private Sub jfields_BasicConstantVelocityMovement()
            Me.f_speedBasicDecimal = BasicDecimal.f_ZERO_BIGDECIMAL
            Me.f_axisMathVectorUtil = AxisMathVectorUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal basicDecimal_ As BasicDecimal, ByVal velocityProperties As BasicVelocityProperties)
            Me.jfields_BasicConstantVelocityMovement()
        Me.setSpeedBasicDecimal(basicDecimal_)
        Me.f_velocityProperties = velocityProperties
        End Sub
    

        Public Overloads Overrides Sub init(ByVal speedBasicDecimal As BasicDecimal, ByVal angle_ As Integer, ByVal otherAngle As Integer)
        Me.f_speedBasicDecimal = speedBasicDecimal
        Dim angleFactory_ As AngleFactory = AngleFactory.getInstance()
        Me.f_velocityProperties.setVelocityWithBigDecimal(speedBasicDecimal, angleFactory_.getAt(angle_), angleFactory_.getAt(otherAngle))
        End Sub
    

        Public Overridable Overloads Sub moveOutsideRadius(ByVal layer_ As AllBinaryLayer, ByVal radius As Long, ByVal angle_ As Integer, ByVal otherAngle As Integer)
        Dim scaleFactorValue As Integer = Me.f_speedBasicDecimal.getScaledFactorValue()
        Dim xVector As Integer = CInt((Me.f_axisMathVectorUtil.calculateX(radius, angle_) \ scaleFactorValue))
        Dim yVector As Integer = CInt((Me.f_axisMathVectorUtil.calculateY(radius, angle_) \ scaleFactorValue))
        Dim zVector As Integer = CInt((Me.f_axisMathVectorUtil.calculateZ(radius, otherAngle) \ scaleFactorValue))
        layer_.moveDXYZ(xVector, yVector, zVector)
        End Sub
    

        Public Overloads Overrides Sub process(ByVal layer_ As AllBinaryGameLayer)
        layer_.moveDXYZ(Me.f_velocityProperties.getVelocityXBasicDecimalP().getScaled(), Me.f_velocityProperties.getVelocityYBasicDecimalP().getScaled(), Me.f_velocityProperties.getVelocityZBasicDecimalP().getScaled())
        End Sub
    

        Public Overrides Function ToString() As String
        Return JR.toString(Me.f_velocityProperties)
        End Function
    

        Public Overloads Overrides Sub [stop]()
        Me.f_velocityProperties.zero()
        End Sub
    

        Public Overridable Overloads Function getVelocityProperties() As BasicVelocityProperties
        Return Me.f_velocityProperties
        End Function
    

        Public Overridable Overloads Sub setVelocityProperties(ByVal velocityProperties As BasicVelocityProperties)
        Me.f_velocityProperties = velocityProperties
        End Sub
    

        Public Overridable Overloads Sub setSpeedBasicDecimal(ByVal speedBasicDecimal As BasicDecimal)
        Me.f_speedBasicDecimal = speedBasicDecimal
        End Sub
    

        Public Overridable Overloads Function getSpeedBasicDecimal() As BasicDecimal
        Return Me.f_speedBasicDecimal
        End Function

        Private Function jimpl_VelocityInterfaceCompositeInterface_getVelocityProperties_1() As BasicVelocityProperties Implements VelocityInterfaceCompositeInterface.getVelocityProperties
            Return Me.getVelocityProperties()
        End Function
    End Class

End Namespace

