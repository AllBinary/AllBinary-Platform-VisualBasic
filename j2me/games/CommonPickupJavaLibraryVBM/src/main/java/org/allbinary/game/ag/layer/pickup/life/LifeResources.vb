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

    Public Class LifeResources
        Public f_RESOURCE As String
        Public Shared f_SINGLETON As LifeResources

        Shared Sub New()
            LifeResources.f_SINGLETON = New LifeResources()
        End Sub

        Private Sub jfields_LifeResources()
            Me.f_RESOURCE = "life_drop_20_by_20.png"
        End Sub
    

        Public Sub New()
            Me.jfields_LifeResources()
        End Sub
    

        Public Shared Overloads Function getInstance() As LifeResources
        Return LifeResources.f_SINGLETON
        End Function
    End Class

End Namespace

