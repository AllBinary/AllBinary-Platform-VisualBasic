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

    Public Class PersistanceStrings
        Public f_SAVING As String
        Public f_NUMBER_OF_RECORDS As String
        Public f_LOADING_ID As String
        Public f_LOAD_ALL As String
        Public f_DELETING_WITH_ID As String
        Public f_CLOSING_RECORDSTORE As String
        Public f_NOT_SAVING As String
        Public f_ERROR_LOADING As String
        Public f_ERROR_LOADING_ID As String
        Public f_ID As String
        Public f_GAME_ACTION_INPUT As String
        Public Shared f_instance As PersistanceStrings

        Shared Sub New()
            PersistanceStrings.f_instance = New PersistanceStrings()
        End Sub

        Public Sub New()
            Me.jfields_PersistanceStrings()
        End Sub

        Private Sub jfields_PersistanceStrings()
            Me.f_SAVING = "Saving: "
            Me.f_NUMBER_OF_RECORDS = "Number of records: "
            Me.f_LOADING_ID = "Loading data with id: "
            Me.f_LOAD_ALL = "loadAll"
            Me.f_DELETING_WITH_ID = "Deleting data with id: "
            Me.f_CLOSING_RECORDSTORE = "Closing RecordStore"
            Me.f_NOT_SAVING = "Not Saving: "
            Me.f_ERROR_LOADING = "Error Loading gameActionInput: "
            Me.f_ERROR_LOADING_ID = "Error Loading id: "
            Me.f_ID = " id: "
            Me.f_GAME_ACTION_INPUT = " GameActionInput: "
        End Sub
    

        Public Shared Overloads Function getInstance() As PersistanceStrings
        Return PersistanceStrings.f_instance
        End Function
    End Class

End Namespace

