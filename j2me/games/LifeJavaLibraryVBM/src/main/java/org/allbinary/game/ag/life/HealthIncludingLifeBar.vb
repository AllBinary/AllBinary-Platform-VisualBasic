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

    Public Class HealthIncludingLifeBar
        Inherits Paintable
        Implements HealthListenerInterface
        Public f_animationInterface As HealthBarAnimation
        Public f_life As Life
        Public f_healthInterface As HealthInterface
        Public f_allbinaryLayer As AllBinaryLayer
    

        Public Shared Overloads Function createHealthIncludingLifeBar(ByVal layerInterface As AllBinaryLayer, ByVal life As Life, ByVal healthInterface As Health, ByVal location As Integer, ByVal direction As Integer) As HealthIncludingLifeBar
        Return New HealthIncludingLifeBar(layerInterface, life, healthInterface, New HealthBarTwodAnimation(layerInterface, location), direction)
        End Function
    

        Public Sub New(ByVal layerInterface As AllBinaryLayer, ByVal life As Life, ByVal healthInterface As Health, ByVal animationInterface As HealthBarAnimation, ByVal direction As Integer)
        Me.f_allbinaryLayer = layerInterface
        Me.f_animationInterface = animationInterface
        Me.f_life = life
        Me.f_healthInterface = healthInterface
        Me.f_healthInterface.addListener(Me)
        Me.onHealthChange()
        End Sub
    

        Public Overridable Overloads Sub onHealthChange()
        Me.f_animationInterface.onHealthChange(((Me.f_healthInterface.getHealth() + (Me.f_healthInterface.getMaxHealth() * CInt(Me.f_life.[get]()))) * Me.f_allbinaryLayer.getWidth()) \ (Me.f_healthInterface.getMaxHealth() + (Me.f_healthInterface.getMaxHealth() * CInt(Me.f_life.getStartLives()))))
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics As Graphics)
        Me.f_animationInterface.paintXY(graphics, 0, 0)
        End Sub
    

        Public Overloads Overrides Sub paintThreed(ByVal graphics As Graphics)
        Me.f_animationInterface.paintThreedXYZ(graphics, 0, 0, 0)
        End Sub

        Private Sub jimpl_HealthListenerInterface_onHealthChange_1() Implements HealthListenerInterface.onHealthChange
            Me.onHealthChange()
        End Sub
    End Class

End Namespace

