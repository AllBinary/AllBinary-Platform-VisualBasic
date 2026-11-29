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

    Public Class MultiplayerBehavior
        Public Shared f_NULL_MULTIPLAYER_BEHAVIOR As MultiplayerBehavior

        Shared Sub New()
            MultiplayerBehavior.f_NULL_MULTIPLAYER_BEHAVIOR = New MultiplayerBehavior(StringUtil.getInstance().f_EMPTY_STRING)
        End Sub
    

        Public Sub New(ByVal username As String)
        End Sub
    

        Public Overridable Overloads Sub startTick()
        End Sub
    

        Public Overridable Overloads Sub endTick()
        End Sub
    

        Public Overridable Overloads Function getApproximateElapsed() As Long
        Return 0
        End Function
    End Class

End Namespace

