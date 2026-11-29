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

    Public Class VelocityProperties
        Inherits BasicVelocityProperties
        Implements VelocityInterface
        Public f_maxForwardVelocity As Integer
        Public f_maxReverseVelocity As Integer
        Public Shared f_NULL_VELOCITY_PROPERTIES As VelocityProperties

        Shared Sub New()
            VelocityProperties.f_NULL_VELOCITY_PROPERTIES = New VelocityProperties(0, 0)
        End Sub
    

        Public Sub New(ByVal maxForwardVelocity As Integer, ByVal maxReverseVelocity As Integer)
        Me.setMaxForwardVelocity(maxForwardVelocity)
        Me.setMaxReverseVelocity(maxReverseVelocity)
        End Sub
    

        Public Overridable Overloads Function getMaxForwardVelocity() As Integer
        Return Me.f_maxForwardVelocity
        End Function
    

        Public Overridable Overloads Sub setMaxForwardVelocity(ByVal maxForwardVelocity As Integer)
        Me.f_maxForwardVelocity = maxForwardVelocity
        End Sub
    

        Public Overridable Overloads Function getMaxReverseVelocity() As Integer
        Return Me.f_maxReverseVelocity
        End Function
    

        Public Overridable Overloads Sub setMaxReverseVelocity(ByVal maxReverseVelocity As Integer)
        Me.f_maxReverseVelocity = maxReverseVelocity
        End Sub
    

        Public Overridable Overloads Sub limitMaxXYForwardVelocity()
        Me.limitMaxXYVelocity(Me.getMaxForwardVelocity())
        End Sub
    

        Public Overridable Overloads Sub limitMaxXYReverseVelocity()
        Me.limitMaxXYVelocity(Me.getMaxReverseVelocity())
        End Sub
    

        Public Overridable Overloads Sub limitMaxYForwardVelocity()
        Me.limitMaxYVelocity(Me.getMaxForwardVelocity())
        End Sub
    

        Public Overridable Overloads Sub limitMaxYReverseVelocity()
        Me.limitMaxYVelocity(Me.getMaxReverseVelocity())
        End Sub
    

        Public Overridable Overloads Sub limitMaxXForwardVelocity()
        Me.limitMaxXVelocity(Me.getMaxForwardVelocity())
        End Sub
    

        Public Overridable Overloads Sub limitMaxXReverseVelocity()
        Me.limitMaxXVelocity(Me.getMaxReverseVelocity())
        End Sub
    

        Public Overridable Overloads Function isOverXYMaxForwardVelocity() As Boolean
        Return Me.isOverXYMaxVelocity(Me.getMaxForwardVelocity())
        End Function
    

        Public Overridable Overloads Function isOverXYMaxReverseVelocity() As Boolean
        Return Me.isOverXYMaxVelocity(Me.getMaxReverseVelocity())
        End Function
    

        Public Overridable Overloads Sub limitXYToForwardAndReverseMaxVelocity()
        Me.limitMaxXYForwardVelocity()
        Me.limitMaxXYReverseVelocity()
        End Sub
    

        Public Overridable Overloads Sub limitMaxXYVelocity(ByVal maxVelocity As Integer)
        Me.limitMaxXVelocity(maxVelocity)
        Me.limitMaxYVelocity(maxVelocity)
        End Sub
    

        Public Overridable Overloads Sub limitMaxPositiveYVelocity(ByVal maxVelocity As Integer)
        If Me.f_velocityYBasicDecimal.getUnscaled() > maxVelocity Then
            Me.f_velocityYBasicDecimal.setint(maxVelocity)
        End If
        End Sub
    

        Public Overridable Overloads Sub limitMaxNegativeYVelocity(ByVal maxVelocity As Integer)
        If Me.f_velocityYBasicDecimal.getUnscaled() < (-(maxVelocity)) Then
            Me.f_velocityYBasicDecimal.setint(-(maxVelocity))
        End If
        End Sub
    

        Public Overridable Overloads Sub limitMaxYVelocity(ByVal maxVelocity As Integer)
        Me.limitMaxPositiveYVelocity(maxVelocity)
        Me.limitMaxNegativeYVelocity(maxVelocity)
        End Sub
    

        Public Overridable Overloads Sub limitMaxXVelocity(ByVal maxVelocity As Integer)
        If Me.f_velocityXBasicDecimal.getUnscaled() > maxVelocity Then
            Me.f_velocityXBasicDecimal.setint(maxVelocity)
        End If
        If Me.f_velocityXBasicDecimal.getUnscaled() < (-(maxVelocity)) Then
            Me.f_velocityXBasicDecimal.setint(-(maxVelocity))
        End If
        End Sub
    

        Public Overridable Overloads Function isOverXYMaxVelocity(ByVal maxVelocity As Integer) As Boolean
        If Me.f_velocityXBasicDecimal.getUnscaled() > maxVelocity Then
            Return True
        End If
        If Me.f_velocityXBasicDecimal.getUnscaled() < (-(maxVelocity)) Then
            Return True
        End If
        If Me.f_velocityYBasicDecimal.getUnscaled() > maxVelocity Then
            Return True
        End If
        If Me.f_velocityYBasicDecimal.getUnscaled() < (-(maxVelocity)) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overloads Overrides Sub setVelocityi(ByVal magnitude As Long, ByVal angle As Integer, ByVal otherAngle As Integer)
        MyBase.setVelocityi(magnitude, angle, otherAngle)
        Me.limitXYToForwardAndReverseMaxVelocity()
        End Sub
    

        Public Overloads Overrides Sub addVelocityi(ByVal magnitude As Long, ByVal angle As Integer, ByVal otherAngle As Integer)
        MyBase.addVelocityi(magnitude, angle, otherAngle)
        Me.limitXYToForwardAndReverseMaxVelocity()
        End Sub

        Private Function jimpl_VelocityInterface_getMaxForwardVelocity_1() As Integer Implements VelocityInterface.getMaxForwardVelocity
            Return Me.getMaxForwardVelocity()
        End Function

        Private Function jimpl_VelocityInterface_getMaxReverseVelocity_2() As Integer Implements VelocityInterface.getMaxReverseVelocity
            Return Me.getMaxReverseVelocity()
        End Function

        Private Sub jimpl_VelocityInterface_limitMaxXYForwardVelocity_3() Implements VelocityInterface.limitMaxXYForwardVelocity
            Me.limitMaxXYForwardVelocity()
        End Sub

        Private Sub jimpl_VelocityInterface_limitMaxXYReverseVelocity_4() Implements VelocityInterface.limitMaxXYReverseVelocity
            Me.limitMaxXYReverseVelocity()
        End Sub

        Private Sub jimpl_VelocityInterface_limitXYToForwardAndReverseMaxVelocity_5() Implements VelocityInterface.limitXYToForwardAndReverseMaxVelocity
            Me.limitXYToForwardAndReverseMaxVelocity()
        End Sub

        Private Sub jimpl_VelocityInterface_limitMaxXYVelocity_6(ByVal jp0 As Integer) Implements VelocityInterface.limitMaxXYVelocity
            Me.limitMaxXYVelocity(jp0)
        End Sub

        Private Sub jimpl_VelocityInterface_setMaxForwardVelocity_7(ByVal jp0 As Integer) Implements VelocityInterface.setMaxForwardVelocity
            Me.setMaxForwardVelocity(jp0)
        End Sub

        Private Sub jimpl_VelocityInterface_setMaxReverseVelocity_8(ByVal jp0 As Integer) Implements VelocityInterface.setMaxReverseVelocity
            Me.setMaxReverseVelocity(jp0)
        End Sub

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

