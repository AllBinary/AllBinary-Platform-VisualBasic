' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class GamePersistanceStrings
        Public f_SAVED_GAME_RECORD_ID As String
        Public f_SAVED_GAME_CONFIGURATION_RECORD_ID As String
        Public f_DEFAULT_INPUT_MAPPING_RECORD_ID As String
        Public f_SAVED_INPUT_CONFIGURATION_RECORD_ID As String
        Public Shared f_instance As GamePersistanceStrings

        Shared Sub New()
            GamePersistanceStrings.f_instance = New GamePersistanceStrings()
        End Sub

        Public Sub New()
            Me.jfields_GamePersistanceStrings()
        End Sub

        Private Sub jfields_GamePersistanceStrings()
            Me.f_SAVED_GAME_RECORD_ID = "_SG"
            Me.f_SAVED_GAME_CONFIGURATION_RECORD_ID = "_SGC"
            Me.f_DEFAULT_INPUT_MAPPING_RECORD_ID = "_DIM"
            Me.f_SAVED_INPUT_CONFIGURATION_RECORD_ID = "_SIC"
        End Sub
    

        Public Shared Overloads Function getInstance() As GamePersistanceStrings
        Return GamePersistanceStrings.f_instance
        End Function
    End Class

End Namespace

