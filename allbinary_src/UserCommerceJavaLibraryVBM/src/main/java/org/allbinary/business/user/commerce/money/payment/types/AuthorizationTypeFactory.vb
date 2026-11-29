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

    Public Class AuthorizationTypeFactory
        Public f_NONE As AuthorizationType
        Public f_VOICE As AuthorizationType
        Public f_RETINAL As AuthorizationType
        Public f_IMAGE As AuthorizationType
        Public f_DNA As AuthorizationType
        Public f_PRINT As AuthorizationType
        Public f_CHIP As AuthorizationType
        Public Shared f_instance As AuthorizationTypeFactory

        Shared Sub New()
            AuthorizationTypeFactory.f_instance = New AuthorizationTypeFactory()
        End Sub

        Public Sub New()
            Me.jfields_AuthorizationTypeFactory()
        End Sub

        Private Sub jfields_AuthorizationTypeFactory()
            Me.f_NONE = New AuthorizationType("None")
            Me.f_VOICE = New AuthorizationType("Voice")
            Me.f_RETINAL = New AuthorizationType("Retinal")
            Me.f_IMAGE = New AuthorizationType("Image")
            Me.f_DNA = New AuthorizationType("DNA")
            Me.f_PRINT = New AuthorizationType("Print")
            Me.f_CHIP = New AuthorizationType("Chip")
        End Sub
    

        Public Shared Overloads Function getInstance() As AuthorizationTypeFactory
        Return AuthorizationTypeFactory.f_instance
        End Function
    End Class

End Namespace

