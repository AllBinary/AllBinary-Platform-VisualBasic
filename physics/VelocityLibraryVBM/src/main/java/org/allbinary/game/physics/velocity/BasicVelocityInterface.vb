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

    Public Interface BasicVelocityInterface
        Overloads Function getVelocityXBasicDecimalP() As BasicDecimal
        Overloads Function getVelocityYBasicDecimalP() As BasicDecimal
        Overloads Sub zero()
        Overloads Sub setVelocityWithBigDecimalAndDirection(ByVal magnitudeBasicDecimal As BasicDecimal, ByVal direction_ As Direction, ByVal otherDirection As Direction)
        Overloads Sub addVelocityWithBigDecimalAndDirection(ByVal magnitudeBasicDecimal As BasicDecimal, ByVal direction_ As Direction, ByVal otherDirection As Direction)
        Overloads Sub setVelocityWithDirection(ByVal magnitude As Long, ByVal direction_ As Direction, ByVal otherDirection As Direction)
        Overloads Sub addVelocityWithDirection(ByVal magnitude As Long, ByVal direction_ As Direction, ByVal otherDirection As Direction)
        Overloads Sub setVelocityWithBigDecimal(ByVal magnitudeBasicDecimal As BasicDecimal, ByVal angle_ As Angle, ByVal otherAngle As Angle)
        Overloads Sub addVelocityWithBigDecimal(ByVal magnitudeBasicDecimal As BasicDecimal, ByVal angle_ As Angle, ByVal otherAngle As Angle)
        Overloads Sub setVelocity(ByVal magnitude As Long, ByVal angle_ As Angle, ByVal otherAngle As Angle)
        Overloads Sub addVelocity(ByVal magnitude As Long, ByVal angle_ As Angle, ByVal otherAngle As Angle)
        Overloads Sub addVelocityi(ByVal magnitude As Long, ByVal angle_ As Integer, ByVal otherAngle As Integer)
    End Interface

End Namespace

