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

    Public Class FireworksSound
        Inherits CompositeSound
        Public Shared f_soundInterface As Sound

        Shared Sub New()
            FireworksSound.f_soundInterface = New FireworksSound()
        End Sub
    

        Public Sub New()
            MyBase.New("resource:/wav/fireworks.wav")
        
        End Sub
    

        Public Shared Overloads Function getInstance() As Sound
        Return FireworksSound.f_soundInterface
        End Function
    End Class

End Namespace

