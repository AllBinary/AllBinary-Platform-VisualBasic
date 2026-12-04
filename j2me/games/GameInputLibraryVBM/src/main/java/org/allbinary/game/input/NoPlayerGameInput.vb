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

    Public Class NoPlayerGameInput
        Inherits PlayerGameInput
        Public Shared f_SINGLETON As NoPlayerGameInput

        Shared Sub New()
            NoPlayerGameInput.f_SINGLETON = New NoPlayerGameInput()
        End Sub
    

        Public Shared Overloads Function getInstance() As NoPlayerGameInput
        Return NoPlayerGameInput.f_SINGLETON
        End Function
    

        Public Sub New()
            MyBase.New(New BasicArrayListD(), New BasicArrayListD(), -1)
        
        End Sub
    

        Public Overloads Overrides Sub onDownGameKeyEvent(ByVal gameKeyEvent_ As GameKeyEvent)
        End Sub
    

        Public Overloads Overrides Sub onUpGameKeyEvent(ByVal gameKeyEvent_ As GameKeyEvent)
        End Sub
    End Class

End Namespace

