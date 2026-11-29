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

    Public Class LOGGING
        Public f_name As String
        Public Shared f_logging As BasicArrayList
        Public Shared f_GRAPHICSPAINT As LOGGING
        Public Shared f_GRAPHICSCREATION As LOGGING
        Public Shared f_GRAPHICSDELETION As LOGGING
        Public Shared f_LOADINGERROR As LOGGING
        Public Shared f_MENUEVENT As LOGGING
        Public Shared f_MOUSEEVENT As LOGGING
        Public Shared f_KEYEVENT As LOGGING
        Public Shared f_ACTIONEVENT As LOGGING
        Public Shared f_ADJUSTMENTEVENT As LOGGING
        Public Shared f_COMPONENTEVENT As LOGGING
        Public Shared f_CONTAINEREVENT As LOGGING
        Public Shared f_FOCUSEVENT As LOGGING
        Public Shared f_HIERARCHYEVENT As LOGGING
        Public Shared f_INPUTEVENT As LOGGING
        Public Shared f_INVOCATIONEVENT As LOGGING
        Public Shared f_ITEMEVENT As LOGGING
        Public Shared f_PAINTEVENT As LOGGING
        Public Shared f_TEXTEVENT As LOGGING
        Public Shared f_WINDOWEVENT As LOGGING

        Shared Sub New()
            LOGGING.f_logging = New BasicArrayListD()
            LOGGING.f_GRAPHICSPAINT = New LOGGING("Graphics Paint")
            LOGGING.f_GRAPHICSCREATION = New LOGGING("Graphics Creation")
            LOGGING.f_GRAPHICSDELETION = New LOGGING("Graphics Deletion")
            LOGGING.f_LOADINGERROR = New LOGGING("Loading Error")
            LOGGING.f_MENUEVENT = New LOGGING("Menu Action Event")
            LOGGING.f_MOUSEEVENT = New LOGGING("Mouse Action Event")
            LOGGING.f_KEYEVENT = New LOGGING("Keyboard Action Event")
            LOGGING.f_ACTIONEVENT = New LOGGING("Action Event")
            LOGGING.f_ADJUSTMENTEVENT = New LOGGING("Adjustment Action Event")
            LOGGING.f_COMPONENTEVENT = New LOGGING("Component Action Event")
            LOGGING.f_CONTAINEREVENT = New LOGGING("Container Action Event")
            LOGGING.f_FOCUSEVENT = New LOGGING("Focus Action Event")
            LOGGING.f_HIERARCHYEVENT = New LOGGING("Hierarchy Action Event")
            LOGGING.f_INPUTEVENT = New LOGGING("Input Action Event")
            LOGGING.f_INVOCATIONEVENT = New LOGGING("Invocation Action Event")
            LOGGING.f_ITEMEVENT = New LOGGING("Item Action Event")
            LOGGING.f_PAINTEVENT = New LOGGING("Paint Action Event")
            LOGGING.f_TEXTEVENT = New LOGGING("Text Action Event")
            LOGGING.f_WINDOWEVENT = New LOGGING("Window Action Event")
        End Sub
    

        Public Sub New(ByVal value As String)
        Me.f_name = value
        LOGGING.f_logging.add(value)
        End Sub
    

        Public Shared Overloads Function contains(ByVal logType As LOGGING) As Boolean
        Return LOGGING.f_logging.contains(JR.toString(logType))
        End Function
    

        Public Overrides Function ToString() As String
        Return Me.f_name
        End Function
    End Class

End Namespace

