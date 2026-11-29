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

    Public Class MainFeatureFactory
        Public f_FULL_SCREEN As Feature
        Public f_TITLE_BAR As Feature
        Public f_STATIC As Feature
        Public f_LOAD_ONDEMAND As Feature
        Public f_LOAD_ALL As Feature
        Public Shared f_instance As MainFeatureFactory

        Shared Sub New()
            MainFeatureFactory.f_instance = New MainFeatureFactory()
        End Sub

        Public Sub New()
            Me.jfields_MainFeatureFactory()
        End Sub

        Private Sub jfields_MainFeatureFactory()
            Me.f_FULL_SCREEN = New Feature("Full Screen")
            Me.f_TITLE_BAR = New Feature("Title Bar")
            Me.f_STATIC = New Feature("Static Dependent Feature")
            Me.f_LOAD_ONDEMAND = New Feature("Load OnDemand")
            Me.f_LOAD_ALL = New Feature("Load All")
        End Sub
    

        Public Shared Overloads Function getInstance() As MainFeatureFactory
        Return MainFeatureFactory.f_instance
        End Function
    End Class

End Namespace

