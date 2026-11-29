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

    Public Class LockableFeatureFactory
        Public f_list As BasicArrayList
        Public Shared f_instance As LockableFeatureFactory

        Shared Sub New()
            LockableFeatureFactory.f_instance = New LockableFeatureFactory()
        End Sub

        Public Sub New()
            Me.jfields_LockableFeatureFactory()
        End Sub

        Private Sub jfields_LockableFeatureFactory()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As LockableFeatureFactory
        Return LockableFeatureFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getList() As BasicArrayList
        Return Me.f_list
        End Function
    End Class

End Namespace

