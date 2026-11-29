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

    Public Class CommonSeps
        Public f_NEW_LINE As String
        Public f_SEMICOLON As String
        Public f_EQUALS As String
        Public f_SPACE As String
        Public f_COMMA As String
        Public f_COLON As String
        Public f_PERIOD As String
        Public f_UNDERSCORE As String
        Public f_COLON_SEP As String
        Public f_COMMA_SEP As String
        Public f_PARENTHESIS_OPEN As String
        Public f_PARENTHESIS_CLOSE As String
        Public f_BRACE_OPEN As String
        Public f_BRACE_CLOSE As String
        Public f_BRACKET_OPEN As String
        Public f_BRACKET_CLOSE As String
        Public f_DASH As String
        Public f_PERCENT As String
        Public f_AMPERSAND As String
        Public f_FORWARD_SLASH As String
        Public f_BACK_SLASH As String
        Public f_QUESTION As String
        Public f_QUOTE As String
        Public f_QUOTE_END As String
        Public f_COMMENT As String
        Public f_INDENT As String
        Public Shared f_instance As CommonSeps

        Shared Sub New()
            CommonSeps.f_instance = New CommonSeps()
        End Sub

        Public Sub New()
            Me.jfields_CommonSeps()
        End Sub

        Private Sub jfields_CommonSeps()
            Me.f_NEW_LINE = ("" & ChrW(10) & "")
            Me.f_SEMICOLON = ";"
            Me.f_EQUALS = "="
            Me.f_SPACE = " "
            Me.f_COMMA = ","
            Me.f_COLON = ":"
            Me.f_PERIOD = "."
            Me.f_UNDERSCORE = "_"
            Me.f_COLON_SEP = JR.toString(New StringMaker().append(Me.f_COLON).append(Me.f_SPACE))
            Me.f_COMMA_SEP = JR.toString(New StringMaker().append(Me.f_COMMA).append(Me.f_SPACE))
            Me.f_PARENTHESIS_OPEN = "("
            Me.f_PARENTHESIS_CLOSE = ")"
            Me.f_BRACE_OPEN = "{"
            Me.f_BRACE_CLOSE = "}"
            Me.f_BRACKET_OPEN = "["
            Me.f_BRACKET_CLOSE = "]"
            Me.f_DASH = "-"
            Me.f_PERCENT = "%"
            Me.f_AMPERSAND = "&"
            Me.f_FORWARD_SLASH = "/"
            Me.f_BACK_SLASH = ("" & "\" & "")
            Me.f_QUESTION = "?"
            Me.f_QUOTE = ("" & """" & "")
            Me.f_QUOTE_END = ("" & """" & ",")
            Me.f_COMMENT = "//"
            Me.f_INDENT = "    "
        End Sub
    

        Public Shared Overloads Function getInstance() As CommonSeps
        Return CommonSeps.f_instance
        End Function
    End Class

End Namespace

