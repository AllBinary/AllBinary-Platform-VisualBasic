' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class AllBinaryPlatformImageRotationAnimationFactory
        Inherits AllBinaryAndroidImageRotationAnimationFactory
    

        Public Sub New(ByVal image_ As Image, ByVal width As Integer, ByVal height As Integer, ByVal angleIncrement As Short, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory, ByVal resizeCanvasForRotation As Boolean)
            MyBase.New(image_, width, height, angleIncrement, animationBehaviorFactory_, resizeCanvasForRotation)
        
        End Sub
    End Class

End Namespace

