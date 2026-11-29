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

    Public Class LockedResources
        Public f_LOCKED_DEMO_GAME_FEATURE_RESOURCE As String
        Public Shared f_instance As LockedResources

        Shared Sub New()
            LockedResources.f_instance = New LockedResources()
        End Sub

        Public Sub New()
            Me.jfields_LockedResources()
        End Sub

        Private Sub jfields_LockedResources()
            Me.f_LOCKED_DEMO_GAME_FEATURE_RESOURCE = "/locked_demo_game_feature_64_by_64.png"
        End Sub
    

        Public Shared Overloads Function getInstance() As LockedResources
        Return LockedResources.f_instance
        End Function
    End Class

End Namespace

