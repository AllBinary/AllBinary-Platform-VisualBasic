' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class TempExplosionWeaponLayer
        Inherits SimpleWeaponLayer
        Public f_weaponProperties As WeaponProperties
        Public f_timeDelayHelper As TimeDelayHelper

        Private Sub jfields_TempExplosionWeaponLayer()
            Me.f_weaponProperties = New WeaponProperties(-1L, -1L, 0, 1000, CShort(0))
            Me.f_timeDelayHelper = New TimeDelayHelper(0)
        End Sub
    

        Public Sub New(ByVal name As String, ByVal movement_ As Movement, ByVal animationInterface_ As Animation, ByVal rectangle_ As Rectangle, ByVal viewPosition As ViewPositionBase, ByVal timeDelay As Integer)
            MyBase.New(name, RemoteInfo.f_REMOTE_INFO, -1, movement_, animationInterface_, SimpleWeaponLayer.createDestroyed(), rectangle_, viewPosition)
            Me.jfields_TempExplosionWeaponLayer()
        
        Me.f_timeDelayHelper.f_delay = timeDelay
        End Sub
    

        Public Overloads Overrides Sub processTick(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        If Me.f_timeDelayHelper.isTime(GameTickTimeDelayHelperFactory.getInstance().f_startTime) Then
            Me.getCollidableInferface().collide(Me, Me)
            Me.f_totalDamage = Me.getInitDamage() + 1
        End If
        MyBase.processTick(allBinaryLayerManager_)
        End Sub
    End Class

End Namespace

