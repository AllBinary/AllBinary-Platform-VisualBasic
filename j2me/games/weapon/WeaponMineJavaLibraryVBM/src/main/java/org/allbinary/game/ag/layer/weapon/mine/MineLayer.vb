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

    Public Class MineLayer
        Inherits SimpleWeaponLayer
        Public f_viewPositionEventHandler As ViewPositionEventHandler
        Public Const f_NAME As String = "MineLayer"

        Private Sub jfields_MineLayer()
            Me.f_viewPositionEventHandler = ViewPositionEventHandler.getInstance()
        End Sub
    

        Public Sub New(ByVal viewPosition As ViewPositionBase)
            MyBase.New(MineLayer.f_NAME, RemoteInfo.f_REMOTE_INFO, -1, NoMovementFactory.getInstance().getMovmentInstance(), FeaturedAnimationInterfaceFactoryInterfaceFactory.getInstance().[get](MineWeaponResources.getInstance().f_RESOURCE).getInstance(0), SimpleWeaponLayer.createDestroyed(), New Rectangle(PointFactory.getInstance().f_ZERO_ZERO, 10, 10), viewPosition)
            Me.jfields_MineLayer()
        
        End Sub
    

        Public Overloads Overrides Sub initXYZ(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Me.setPosition(x + 5, y + 5, z)
        Me.f_viewPositionEventHandler.addListener(CType(Me, AllBinaryLayer))
        SecondaryPlayerQueueFactory.getInstance().add(DropWeaponSound.getInstance())
        End Sub
    

        Public Overloads Overrides Sub damage(ByVal damage_ As Integer, ByVal damageType As Integer)
        Me.f_totalDamage = Me.getInitDamage() + 1
        End Sub
    

        Public Overloads Overrides Function getDamage(ByVal damageType As Integer) As Integer
        MyBase.getDamage(damageType)
        Return Me.getInitDamage()
        End Function
    

        Public Overloads Overrides Sub setDestroyed(ByVal destroyed As Boolean)
        MyBase.setDestroyed(destroyed)
        If Me.isDestroyed() Then
            Me.f_viewPositionEventHandler.removeListener(Me)
        End If
        End Sub
    End Class

End Namespace

