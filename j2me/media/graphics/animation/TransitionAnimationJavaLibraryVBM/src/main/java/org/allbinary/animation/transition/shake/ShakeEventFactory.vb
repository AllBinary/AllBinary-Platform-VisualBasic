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

    Public Class ShakeEventFactory
        Public f_MICRO As ShakeEvent
        Public f_SMALL As ShakeEvent
        Public f_MEDIUM As ShakeEvent
        Public f_LARGE As ShakeEvent
        Public Shared f_instance As ShakeEventFactory

        Shared Sub New()
            ShakeEventFactory.f_instance = New ShakeEventFactory()
        End Sub

        Public Sub New()
            Me.jfields_ShakeEventFactory()
        End Sub

        Private Sub jfields_ShakeEventFactory()
            Me.f_MICRO = New ShakeEvent()
            Me.f_SMALL = New ShakeEvent()
            Me.f_MEDIUM = New ShakeEvent()
            Me.f_LARGE = New ShakeEvent()
        End Sub
    

        Public Shared Overloads Function getInstance() As ShakeEventFactory
        Return ShakeEventFactory.f_instance
        End Function
    

        Public Overridable Overloads Sub init()
        End Sub
    End Class

End Namespace

