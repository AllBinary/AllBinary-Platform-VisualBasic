' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class IndexedAnimationBehaviorFactory
        Inherits AnimationBehaviorFactory
        Public f_frameDelayTime As Long
        Public f_loopTotal As Integer
    

        Public Sub New(ByVal loopTotal As Integer, ByVal frameDelayTime As Long)
        Me.f_loopTotal = loopTotal
        Me.f_frameDelayTime = frameDelayTime
        End Sub
    

        Public Overloads Overrides Function getOrCreateInstance() As AnimationBehavior
        Return New IndexedAnimationBehavior(Me.f_loopTotal, Me.f_frameDelayTime)
        End Function
    End Class

End Namespace

