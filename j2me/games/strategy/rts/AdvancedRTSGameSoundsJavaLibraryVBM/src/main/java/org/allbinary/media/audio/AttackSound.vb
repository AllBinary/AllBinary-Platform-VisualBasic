' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2002 AllBinary 
'  
' By agreeing to this license you and any business entity you represent are 
' legally bound to the AllBinary Open License Version 1 legal agreement. 
'  
' You may obtain the AllBinary Open License Version 1 legal agreement from 
' AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
'  
' Created By: Travis Berthelot  
Namespace AllBinary

    Public Class AttackSound
        Inherits CompositeSound
        Public Shared f_soundInterface As Sound

        Shared Sub New()
            AttackSound.f_soundInterface = New AttackSound()
        End Sub
    

        Public Sub New()
            MyBase.New("resource:/wav/attack.wav")
        
        End Sub
    

        Public Shared Overloads Function getInstance() As Sound
        Return AttackSound.f_soundInterface
        End Function
    End Class

End Namespace

