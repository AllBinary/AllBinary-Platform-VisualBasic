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

    Public Class BasicVelocityProperties
        Implements BasicVelocityInterface
        Public f_logUtil As LogUtil
        Public f_velocityXBasicDecimal As BasicDecimal
        Public f_velocityYBasicDecimal As BasicDecimal
        Public f_velocityZBasicDecimal As BasicDecimal
        Public f_axisMathVectorUtil As AxisMathVectorUtil
        Public f_directionUtil As DirectionUtil

        Private Sub jfields_BasicVelocityProperties()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_axisMathVectorUtil = AxisMathVectorUtil.getInstance()
            Me.f_directionUtil = DirectionUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_BasicVelocityProperties()
        Me.f_velocityXBasicDecimal = New BasicDecimal(0)
        Me.f_velocityYBasicDecimal = New BasicDecimal(0)
        Me.f_velocityZBasicDecimal = New BasicDecimal(0)
        End Sub
    

        Public Overridable Overloads Sub zero()
        Me.f_velocityXBasicDecimal.setint(0)
        Me.f_velocityYBasicDecimal.setint(0)
        Me.f_velocityZBasicDecimal.setint(0)
        End Sub
    

        Public Overridable Overloads Function getVelocityXBasicDecimalP() As BasicDecimal
        Return Me.f_velocityXBasicDecimal
        End Function
    

        Public Overridable Overloads Function getVelocityYBasicDecimalP() As BasicDecimal
        Return Me.f_velocityYBasicDecimal
        End Function
    

        Public Overridable Overloads Function getVelocityZBasicDecimalP() As BasicDecimal
        Return Me.f_velocityZBasicDecimal
        End Function
    

        Public Overridable Overloads Sub setVelocityWithBigDecimalAndDirection(ByVal magnitudeBasicDecimal As BasicDecimal, ByVal direction_ As Direction, ByVal otherDirection As Direction)
        Dim angle_ As Angle = Me.f_directionUtil.getAngle(direction_)
        Dim otherAngle As Angle = Me.f_directionUtil.getAngle(otherDirection)
        Me.setVelocityWithBigDecimal(magnitudeBasicDecimal, angle_, otherAngle)
        End Sub
    

        Public Overridable Overloads Sub setVelocityWithDirection(ByVal magnitude As Long, ByVal direction_ As Direction, ByVal otherDirection As Direction)
        Dim angle_ As Angle = Me.f_directionUtil.getAngle(direction_)
        Dim otherAngle As Angle = Me.f_directionUtil.getAngle(otherDirection)
        Me.setVelocity(magnitude, angle_, otherAngle)
        End Sub
    

        Public Overridable Overloads Sub addVelocityWithBigDecimalAndDirection(ByVal magnitudeBasicDecimal As BasicDecimal, ByVal direction_ As Direction, ByVal otherDirection As Direction)
        Dim angle_ As Angle = Me.f_directionUtil.getAngle(direction_)
        Dim otherAngle As Angle = Me.f_directionUtil.getAngle(otherDirection)
        Me.addVelocityWithBigDecimal(magnitudeBasicDecimal, angle_, otherAngle)
        End Sub
    

        Public Overridable Overloads Sub addVelocityWithDirection(ByVal magnitude As Long, ByVal direction_ As Direction, ByVal otherDirection As Direction)
        Dim angle_ As Angle = Me.f_directionUtil.getAngle(direction_)
        Dim otherAngle As Angle = Me.f_directionUtil.getAngle(otherDirection)
        Me.addVelocity(magnitude, angle_, otherAngle)
        End Sub
    

        Public Overridable Overloads Sub setVelocityWithBigDecimal(ByVal magnitudeBasicDecimal As BasicDecimal, ByVal angle_ As Angle, ByVal otherAngle As Angle)
        Dim magnitude As Long = magnitudeBasicDecimal.getUnscaled()
        Me.setVelocity(magnitude, angle_, otherAngle)
        End Sub
    

        Public Overridable Overloads Sub addVelocityWithBigDecimal(ByVal magnitudeBasicDecimal As BasicDecimal, ByVal angle_ As Angle, ByVal otherAngle As Angle)
        Dim magnitude As Long = magnitudeBasicDecimal.getUnscaled()
        Me.addVelocity(magnitude, angle_, otherAngle)
        End Sub
    

        Public Overridable Overloads Sub setVelocity(ByVal magnitude As Long, ByVal angle_ As Angle, ByVal otherAngle As Angle)
        Me.setVelocityi(magnitude, CInt(angle_.getValue()), CInt(otherAngle.getValue()))
        End Sub
    

        Public Overridable Overloads Sub addVelocity(ByVal magnitude As Long, ByVal angle_ As Angle, ByVal otherAngle As Angle)
        Me.addVelocityi(magnitude, CInt(angle_.getValue()), CInt(otherAngle.getValue()))
        End Sub
    

        Public Overridable Overloads Sub setVelocityi(ByVal magnitude As Long, ByVal angle_ As Integer, ByVal otherAngle As Integer)
        Dim xVector As Long = (Me.f_axisMathVectorUtil.calculateX(magnitude, angle_) \ Me.f_velocityXBasicDecimal.getScaledFactorValue())
        Dim yVector As Long = (Me.f_axisMathVectorUtil.calculateY(magnitude, angle_) \ Me.f_velocityYBasicDecimal.getScaledFactorValue())
        Dim zVector As Long = (Me.f_axisMathVectorUtil.calculateZ(magnitude, otherAngle) \ Me.f_velocityZBasicDecimal.getScaledFactorValue())
        Me.f_velocityXBasicDecimal.setlong(xVector)
        Me.f_velocityYBasicDecimal.setlong(yVector)
        Me.f_velocityZBasicDecimal.setlong(zVector)
        End Sub
    

        Public Overridable Overloads Sub addVelocityi(ByVal magnitude As Long, ByVal angle_ As Integer, ByVal otherAngle As Integer)
        Dim xVector As Long = (Me.f_axisMathVectorUtil.calculateX(magnitude, angle_) \ Me.f_velocityXBasicDecimal.getScaledFactorValue())
        Dim yVector As Long = (Me.f_axisMathVectorUtil.calculateY(magnitude, angle_) \ Me.f_velocityYBasicDecimal.getScaledFactorValue())
        Dim zVector As Long = (Me.f_axisMathVectorUtil.calculateZ(magnitude, otherAngle) \ Me.f_velocityZBasicDecimal.getScaledFactorValue())
        Me.f_velocityXBasicDecimal.addlong(xVector)
        Me.f_velocityYBasicDecimal.addlong(yVector)
        Me.f_velocityZBasicDecimal.addlong(zVector)
        End Sub
    

        Public Overrides Function ToString() As String
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim positionStrings_ As PositionStrings = PositionStrings.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        stringBuffer.append("Velocity ")
        stringBuffer.append(positionStrings_.f_X_LABEL)
        stringBuffer.append(stringUtil_.toString(Me.f_velocityXBasicDecimal))
        stringBuffer.append(commonSeps_.f_SPACE)
        stringBuffer.append(positionStrings_.f_Y_LABEL)
        stringBuffer.append(stringUtil_.toString(Me.f_velocityYBasicDecimal))
        stringBuffer.append(commonSeps_.f_SPACE)
        stringBuffer.append(positionStrings_.f_Z_LABEL)
        stringBuffer.append(stringUtil_.toString(Me.f_velocityZBasicDecimal))
        Return JR.toString(stringBuffer)
        End Function

        Private Function jimpl_BasicVelocityInterface_getVelocityXBasicDecimalP_1() As BasicDecimal Implements BasicVelocityInterface.getVelocityXBasicDecimalP
            Return Me.getVelocityXBasicDecimalP()
        End Function

        Private Function jimpl_BasicVelocityInterface_getVelocityYBasicDecimalP_2() As BasicDecimal Implements BasicVelocityInterface.getVelocityYBasicDecimalP
            Return Me.getVelocityYBasicDecimalP()
        End Function

        Private Sub jimpl_BasicVelocityInterface_zero_3() Implements BasicVelocityInterface.zero
            Me.zero()
        End Sub

        Private Sub jimpl_BasicVelocityInterface_setVelocityWithBigDecimalAndDirection_4(ByVal jp0 As BasicDecimal, ByVal jp1 As Direction, ByVal jp2 As Direction) Implements BasicVelocityInterface.setVelocityWithBigDecimalAndDirection
            Me.setVelocityWithBigDecimalAndDirection(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_BasicVelocityInterface_addVelocityWithBigDecimalAndDirection_5(ByVal jp0 As BasicDecimal, ByVal jp1 As Direction, ByVal jp2 As Direction) Implements BasicVelocityInterface.addVelocityWithBigDecimalAndDirection
            Me.addVelocityWithBigDecimalAndDirection(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_BasicVelocityInterface_setVelocityWithDirection_6(ByVal jp0 As Long, ByVal jp1 As Direction, ByVal jp2 As Direction) Implements BasicVelocityInterface.setVelocityWithDirection
            Me.setVelocityWithDirection(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_BasicVelocityInterface_addVelocityWithDirection_7(ByVal jp0 As Long, ByVal jp1 As Direction, ByVal jp2 As Direction) Implements BasicVelocityInterface.addVelocityWithDirection
            Me.addVelocityWithDirection(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_BasicVelocityInterface_setVelocityWithBigDecimal_8(ByVal jp0 As BasicDecimal, ByVal jp1 As Angle, ByVal jp2 As Angle) Implements BasicVelocityInterface.setVelocityWithBigDecimal
            Me.setVelocityWithBigDecimal(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_BasicVelocityInterface_addVelocityWithBigDecimal_9(ByVal jp0 As BasicDecimal, ByVal jp1 As Angle, ByVal jp2 As Angle) Implements BasicVelocityInterface.addVelocityWithBigDecimal
            Me.addVelocityWithBigDecimal(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_BasicVelocityInterface_setVelocity_10(ByVal jp0 As Long, ByVal jp1 As Angle, ByVal jp2 As Angle) Implements BasicVelocityInterface.setVelocity
            Me.setVelocity(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_BasicVelocityInterface_addVelocity_11(ByVal jp0 As Long, ByVal jp1 As Angle, ByVal jp2 As Angle) Implements BasicVelocityInterface.addVelocity
            Me.addVelocity(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_BasicVelocityInterface_addVelocityi_12(ByVal jp0 As Long, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements BasicVelocityInterface.addVelocityi
            Me.addVelocityi(jp0, jp1, jp2)
        End Sub
    End Class

End Namespace

