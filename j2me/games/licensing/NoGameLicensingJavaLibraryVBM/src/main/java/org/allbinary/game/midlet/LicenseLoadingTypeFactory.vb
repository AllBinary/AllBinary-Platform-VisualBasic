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

    Public Class LicenseLoadingTypeFactory
        Public f_INITIAL_LOADING As LicenseLoadingType
        Public f_GAME_START As LicenseLoadingType
        Public f_LOGIN As LicenseLoadingType
        Public f_OTHER As LicenseLoadingType
        Public Shared f_instance As LicenseLoadingTypeFactory

        Shared Sub New()
            LicenseLoadingTypeFactory.f_instance = New LicenseLoadingTypeFactory()
        End Sub

        Public Sub New()
            Me.jfields_LicenseLoadingTypeFactory()
        End Sub

        Private Sub jfields_LicenseLoadingTypeFactory()
            Me.f_INITIAL_LOADING = New LicenseLoadingType("Initial Loading")
            Me.f_GAME_START = New LicenseLoadingType("Game Start")
            Me.f_LOGIN = New LicenseLoadingType("Login")
            Me.f_OTHER = New LicenseLoadingType("Other/Usually The First Non Demo Level")
        End Sub
    

        Public Shared Overloads Function getIntance() As LicenseLoadingTypeFactory
        Return LicenseLoadingTypeFactory.f_instance
        End Function
    End Class

End Namespace

