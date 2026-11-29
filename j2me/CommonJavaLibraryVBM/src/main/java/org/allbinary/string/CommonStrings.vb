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

    Public Class CommonStrings
        Public f_EMPTY As String
        Public f_CREATE_IMAGE As String
        Public f_PLEASE_WAIT As String
        Public f_PLEASE_WAIT_FOR_SERVER As String
        Public f_PERIODS As String
        Public f_LOADING As String
        Public f_CONSTRUCTOR As String
        Public f_START As String
        Public f_END As String
        Public f_EXCEPTION As String
        Public f_EXCEPTION_LABEL As String
        Public f_CLEANUP As String
        Public f_INIT As String
        Public f_CLOSE As String
        Public f_UP As String
        Public f_DOWN As String
        Public f_LEFT As String
        Public f_RIGHT As String
        Public f_DIRECTION_NAME As String()
        Public f_CREATE As String
        Public f_REMOVE As String
        Public f_UPDATE As String
        Public f_DELETE_u6 As String
        Public f_delete_u0 As String
        Public f_LOAD As String
        Public f_SAVE As String
        Public f_ADD As String
        Public f_DROP As String
        Public f_INSERT As String
        Public f_VISIT As String
        Public f_START_METHOD_NAME As String
        Public f_END_METHOD_NAME As String
        Public f_GET As String
        Public f_PROCESS As String
        Public f_GET_INSTANCE As String
        Public f_GET_LIST As String
        Public f_RUN As String
        Public f_START_RUNNABLE As String
        Public f_RUNNING As String
        Public f_END_RUNNABLE As String
        Public f_DISABLE As String
        Public f_ENABLE As String
        Public f_SUCCESS As String
        Public f_FAILURE As String
        Public f_NOT_IMPLEMENTED As String
        Public f_UNKNOWN As String
        Public f_ON_EVENT As String
        Public f_IS_VALID As String
        Public f_TOSTRING As String
        Public f_ADD_LISTENER As String
        Public f_REMOVE_LISTENER As String
        Public f_SIZE As String
        Public Shared f_instance As CommonStrings

        Shared Sub New()
            CommonStrings.f_instance = New CommonStrings()
        End Sub

        Public Sub New()
            Me.jfields_CommonStrings()
        End Sub

        Private Sub jfields_CommonStrings()
            Me.f_EMPTY = "Empty"
            Me.f_CREATE_IMAGE = "createImage"
            Me.f_PLEASE_WAIT = "Please Wait"
            Me.f_PLEASE_WAIT_FOR_SERVER = "Please Wait Getting Data From Server..."
            Me.f_PERIODS = "..."
            Me.f_LOADING = "Loading..."
            Me.f_CONSTRUCTOR = "Constructor"
            Me.f_START = "Start"
            Me.f_END = "End"
            Me.f_EXCEPTION = "Exception"
            Me.f_EXCEPTION_LABEL = "Exception: "
            Me.f_CLEANUP = "cleanup"
            Me.f_INIT = "init"
            Me.f_CLOSE = "close"
            Me.f_UP = "up"
            Me.f_DOWN = "down"
            Me.f_LEFT = "left"
            Me.f_RIGHT = "right"
            Me.f_DIRECTION_NAME = New String() {Me.f_DOWN, Me.f_LEFT, Me.f_RIGHT, Me.f_UP}
            Me.f_CREATE = "Create"
            Me.f_REMOVE = "Remove"
            Me.f_UPDATE = "Update"
            Me.f_DELETE_u6 = "Delete"
            Me.f_delete_u0 = "delete"
            Me.f_LOAD = "load"
            Me.f_SAVE = "save"
            Me.f_ADD = "Add"
            Me.f_DROP = "Drop"
            Me.f_INSERT = "Insert"
            Me.f_VISIT = "visit"
            Me.f_START_METHOD_NAME = Me.f_START
            Me.f_END_METHOD_NAME = "end"
            Me.f_GET = "get"
            Me.f_PROCESS = "process"
            Me.f_GET_INSTANCE = "getInstance"
            Me.f_GET_LIST = "getList"
            Me.f_RUN = "run"
            Me.f_START_RUNNABLE = "Start Runnable"
            Me.f_RUNNING = "Running"
            Me.f_END_RUNNABLE = "End Runnable"
            Me.f_DISABLE = "disable"
            Me.f_ENABLE = "enable"
            Me.f_SUCCESS = "Command Success"
            Me.f_FAILURE = "Command Failed"
            Me.f_NOT_IMPLEMENTED = "Not Implemented"
            Me.f_UNKNOWN = "Unknown"
            Me.f_ON_EVENT = "onEvent"
            Me.f_IS_VALID = "isValid"
            Me.f_TOSTRING = "toString"
            Me.f_ADD_LISTENER = "addListener"
            Me.f_REMOVE_LISTENER = "removeListener"
            Me.f_SIZE = "size"
        End Sub
    

        Public Shared Overloads Function getInstance() As CommonStrings
        Return CommonStrings.f_instance
        End Function
    End Class

End Namespace

