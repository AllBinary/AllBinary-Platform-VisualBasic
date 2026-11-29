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

    Public Class GDLazyResources
        Public f_imageResourceWidthArray As Integer()
        Public f_imageResourceHeightArray As Integer()
        Public f_requiredResourcesBeforeLoadingArray As String()
        Public Shared f_instance As GDLazyResources

        Shared Sub New()
            GDLazyResources.f_instance = New GDLazyResources()
        End Sub

        Public Sub New()
            Me.jfields_GDLazyResources()
        End Sub

        Private Sub jfields_GDLazyResources()
            Me.f_imageResourceWidthArray = New Integer() {}
            Me.f_imageResourceHeightArray = New Integer() {}
            Me.f_requiredResourcesBeforeLoadingArray = New String() {}
        End Sub
    

        Public Shared Overloads Function getInstance() As GDLazyResources
        Return GDLazyResources.f_instance
        End Function
    End Class

End Namespace

