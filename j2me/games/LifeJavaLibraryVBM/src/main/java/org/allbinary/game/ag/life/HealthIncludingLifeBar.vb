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
    

        Public Shared Overloads Function createHealthIncludingLifeBar(ByVal layerInterface_ As AllBinaryLayer, ByVal life_ As Life, ByVal healthInterface_ As Health, ByVal location As Integer, ByVal direction As Integer) As HealthIncludingLifeBar
        Return New HealthIncludingLifeBar(layerInterface_, life_, healthInterface_, New HealthBarTwodAnimation(layerInterface_, location), direction)
        End Function
    

        Public Sub New(ByVal layerInterface_ As AllBinaryLayer, ByVal life_ As Life, ByVal healthInterface_ As Health, ByVal animationInterface_ As HealthBarAnimation, ByVal direction As Integer)
        Me.f_allbinaryLayer = layerInterface_
        Me.f_animationInterface = animationInterface_
        Me.f_life = life_
        Me.f_healthInterface = healthInterface_
        Me.f_healthInterface.addListener(Me)
        Me.onHealthChange()
        End Sub
    

        Public Overridable Overloads Sub onHealthChange()
        Me.f_animationInterface.onHealthChange(((Me.f_healthInterface.getHealth() + (Me.f_healthInterface.getMaxHealth() * CInt(Me.f_life.[get]()))) * Me.f_allbinaryLayer.getWidth()) \ (Me.f_healthInterface.getMaxHealth() + (Me.f_healthInterface.getMaxHealth() * CInt(Me.f_life.getStartLives()))))
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_animationInterface.paintXY(graphics_, 0, 0)
        End Sub
    

        Public Overloads Overrides Sub paintThreed(ByVal graphics_ As Graphics)
        Me.f_animationInterface.paintThreedXYZ(graphics_, 0, 0, 0)
        End Sub

        Private Sub jimpl_HealthListenerInterface_onHealthChange_1() Implements HealthListenerInterface.onHealthChange
            Me.onHealthChange()
        End Sub
    End Class

End Namespace

