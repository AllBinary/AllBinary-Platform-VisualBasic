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

    Public Class HudResources
        Public f_RESOURCE_LIFE As String
        Public f_RESOURCE_HEALTH As String
        Public Shared f_instance As HudResources

        Shared Sub New()
            HudResources.f_instance = New HudResources()
        End Sub

        Private Sub jfields_HudResources()
            Me.f_RESOURCE_LIFE = "/hud_life_10_by_10.png"
            Me.f_RESOURCE_HEALTH = "/hud_health_10_by_10.png"
        End Sub
    

        Public Shared Overloads Function getInstance() As HudResources
        Return HudResources.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_HudResources()
        End Sub
    End Class

End Namespace

