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

    Public Class DamageWeaponLayer
        Inherits WeaponLayer
    

        Public Sub New(ByVal name As String, ByVal remoteInfo As RemoteInfo, ByVal movement As Movement, ByVal animationInterface As Animation, ByVal destroyedAnimationInterface As Animation, ByVal rectangle As Rectangle, ByVal viewPosition As ViewPositionBase, ByVal username As String, ByVal actorSessionId As Integer, ByVal id As Integer, ByVal multiPlayerType As Integer)
            MyBase.New(name, remoteInfo, multiPlayerType, movement, animationInterface, destroyedAnimationInterface, rectangle, viewPosition)
        
        Me.setCollidableInferface(New CollidableDamageWeaponBehavior(True))
        End Sub
    End Class

End Namespace

