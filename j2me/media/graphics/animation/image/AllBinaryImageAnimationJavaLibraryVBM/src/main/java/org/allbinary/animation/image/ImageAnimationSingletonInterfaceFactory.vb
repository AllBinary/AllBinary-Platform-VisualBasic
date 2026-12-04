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

    Public Class ImageAnimationSingletonInterfaceFactory
        Inherits SingletonAnimationInterfaceFactory
    

        Public Sub New(ByVal animationInterface_ As Animation, ByVal width As Integer, ByVal height As Integer)
            MyBase.New(New ImageAnimation(AnimationFrameToImageUtil.getInstance().getInstanceWH(width, height, animationInterface_), AnimationBehavior.getInstance()))
        
        End Sub
    End Class

End Namespace

