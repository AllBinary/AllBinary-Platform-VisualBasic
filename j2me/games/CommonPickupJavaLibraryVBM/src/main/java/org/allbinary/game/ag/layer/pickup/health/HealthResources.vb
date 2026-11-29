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

    Public Class HealthResources
        Public f_RESOURCE As String
        Public Shared f_SINGLETON As HealthResources

        Shared Sub New()
            HealthResources.f_SINGLETON = New HealthResources()
        End Sub

        Private Sub jfields_HealthResources()
            Me.f_RESOURCE = "health_drop_20_by_20.png"
        End Sub
    

        Public Sub New()
            Me.jfields_HealthResources()
        End Sub
    

        Public Shared Overloads Function getInstance() As HealthResources
        Return HealthResources.f_SINGLETON
        End Function
    End Class

End Namespace

