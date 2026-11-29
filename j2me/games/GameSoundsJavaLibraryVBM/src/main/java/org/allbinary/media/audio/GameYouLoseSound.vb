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

    Public Class GameYouLoseSound
        Inherits CompositeSound
        Public Shared f_soundInterface As Sound

        Shared Sub New()
            GameYouLoseSound.f_soundInterface = New GameYouLoseSound()
        End Sub
    

        Public Sub New()
            MyBase.New("resource:/wav/youlose.wav")
        
        End Sub
    

        Public Shared Overloads Function getInstance() As Sound
        Return GameYouLoseSound.f_soundInterface
        End Function
    End Class

End Namespace

