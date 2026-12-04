' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class DamageTechnology
        Implements RTSInterface
        Public f_level As Integer
        Public f_maxLevel As Integer
    

        Public Sub New(ByVal maxLevel As Integer)
        Me.f_maxLevel = maxLevel
        End Sub
    

        Public Overridable Overloads Function isCompleted() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function getPercentComplete() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Function getLevel() As Integer
        Return Me.f_level
        End Function
    

        Public Overridable Overloads Function getMaxLevel() As Integer
        Return Me.f_maxLevel
        End Function
    

        Public Overridable Overloads Function getCost() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Sub downgrade()
        End Sub
    

        Public Overridable Overloads Function getDowngradeCost() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Function isDowngradeable() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function getUpgradeCost() As Integer
        Return (Me.getLevel() * Me.getLevel()) * 1000
        End Function
    

        Public Overridable Overloads Function isUpgradeable() As Boolean
        If Me.getLevel() < Me.getMaxLevel() Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Sub upgrade()
        Me.f_level += 1
        Dim unitTechnologySingletonFactory_ As UnitTechnologySingletonFactory = UnitTechnologySingletonFactory.getInstance()
        unitTechnologySingletonFactory_.setDamage(unitTechnologySingletonFactory_.getDamage() + (Me.getLevel() * 100))
        End Sub
    

        Public Overridable Overloads Function isSelfUpgradeable() As Boolean
        Return False
        End Function

        Private Function jimpl_RTSInterface_isSelfUpgradeable_1() As Boolean Implements RTSInterface.isSelfUpgradeable
            Return Me.isSelfUpgradeable()
        End Function

        Private Function jimpl_RTSInterface_isCompleted_2() As Boolean Implements RTSInterface.isCompleted
            Return Me.isCompleted()
        End Function

        Private Function jimpl_RTSInterface_getPercentComplete_3() As Integer Implements RTSInterface.getPercentComplete
            Return Me.getPercentComplete()
        End Function

        Private Function jimpl_RTSInterface_getLevel_4() As Integer Implements RTSInterface.getLevel
            Return Me.getLevel()
        End Function

        Private Function jimpl_RTSInterface_getMaxLevel_5() As Integer Implements RTSInterface.getMaxLevel
            Return Me.getMaxLevel()
        End Function

        Private Function jimpl_RTSInterface_getCost_6() As Integer Implements RTSInterface.getCost
            Return Me.getCost()
        End Function

        Private Sub jimpl_RTSInterface_downgrade_7() Implements RTSInterface.downgrade
            Me.downgrade()
        End Sub

        Private Function jimpl_RTSInterface_getDowngradeCost_8() As Integer Implements RTSInterface.getDowngradeCost
            Return Me.getDowngradeCost()
        End Function

        Private Function jimpl_RTSInterface_isDowngradeable_9() As Boolean Implements RTSInterface.isDowngradeable
            Return Me.isDowngradeable()
        End Function

        Private Function jimpl_RTSInterface_getUpgradeCost_10() As Integer Implements RTSInterface.getUpgradeCost
            Return Me.getUpgradeCost()
        End Function

        Private Function jimpl_RTSInterface_isUpgradeable_11() As Boolean Implements RTSInterface.isUpgradeable
            Return Me.isUpgradeable()
        End Function

        Private Sub jimpl_RTSInterface_upgrade_12() Implements RTSInterface.upgrade
            Me.upgrade()
        End Sub
    End Class

End Namespace

