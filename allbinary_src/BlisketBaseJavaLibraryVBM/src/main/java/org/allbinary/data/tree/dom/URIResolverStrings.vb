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

    Public Class URIResolverStrings
        Public f_IMPORT_URL As String
        Public f_ATTEMPT As String
        Public f_BASE As String
        Public f_NEW_PATH As String
        Public f_NOTE As String
        Public f_URL_GLOBAL As String
        Public f_REQUIRED_EXTENSION As String
        Public f_RESOLVE As String
        Public Shared f_instance As URIResolverStrings

        Shared Sub New()
            URIResolverStrings.f_instance = New URIResolverStrings()
        End Sub

        Public Sub New()
            Me.jfields_URIResolverStrings()
        End Sub

        Private Sub jfields_URIResolverStrings()
            Me.f_IMPORT_URL = "/{import url}"
            Me.f_ATTEMPT = "attempt to use xsl:import: href="
            Me.f_BASE = ("" & ChrW(10) & "Base= ")
            Me.f_NEW_PATH = ("" & ChrW(10) & "New path= ")
            Me.f_NOTE = ("" & ChrW(10) & "Note: ")
            Me.f_URL_GLOBAL = " is a urlglobal"
            Me.f_REQUIRED_EXTENSION = ("" & ChrW(10) & "Required Extension: ")
            Me.f_RESOLVE = "resolve"
        End Sub
    

        Public Shared Overloads Function getInstance() As URIResolverStrings
        Return URIResolverStrings.f_instance
        End Function
    End Class

End Namespace

