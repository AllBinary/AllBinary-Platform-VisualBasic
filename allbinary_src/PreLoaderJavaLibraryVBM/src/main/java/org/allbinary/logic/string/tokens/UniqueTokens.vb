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

    Public Class UniqueTokens
        Public f_specialCharacters As BasicArrayList

        Private Sub jfields_UniqueTokens()
            Me.f_specialCharacters = New BasicArrayListD()
        End Sub
    

        Public Sub New()
            Me.jfields_UniqueTokens()
        Me.f_specialCharacters.add("!")
        Me.f_specialCharacters.add("@")
        Me.f_specialCharacters.add(CommonPhoneStrings.getInstance().f_POUND)
        Me.f_specialCharacters.add("$")
        Me.f_specialCharacters.add("%")
        Me.f_specialCharacters.add("^")
        Me.f_specialCharacters.add(CommonSeps.getInstance().f_AMPERSAND)
        Me.f_specialCharacters.add(CommonPhoneStrings.getInstance().f_STAR)
        Me.f_specialCharacters.add("(")
        Me.f_specialCharacters.add(")")
        Me.f_specialCharacters.add("-")
        Me.f_specialCharacters.add("_")
        Me.f_specialCharacters.add("+")
        Me.f_specialCharacters.add("=")
        Me.f_specialCharacters.add(("" & "\" & ""))
        Me.f_specialCharacters.add("|")
        Me.f_specialCharacters.add(AbPathData.getInstance().f_EXTENSION_SEP)
        Me.f_specialCharacters.add(",")
        Me.f_specialCharacters.add("<")
        Me.f_specialCharacters.add(">")
        Me.f_specialCharacters.add("?")
        Me.f_specialCharacters.add("/")
        Me.f_specialCharacters.add("~")
        Me.f_specialCharacters.add("`")
        End Sub
    

        Public Overridable Overloads Function getWhithoutDashesAndSkipNumberOnlyTokens(ByVal stringVector As BasicArrayList) As HashSet
        Try
            Dim hashSet As HashSet = New HashSet()
            Dim index As Integer = 0
            Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
            Do While index < stringVector.size()
                Dim keywords As String = CType(stringVector.[get](index), String)
                Dim tokenizer_ As Tokenizer = New Tokenizer(commonSeps_.f_COMMA)
                Dim keywordVector As BasicArrayList = tokenizer_.getTokensFromString(keywords, New BasicArrayListD())
                If True Then
                Dim forIndex As Integer = 0
                Do While forIndex < keywordVector.size()
                    Dim cleanString As String = CType(keywordVector.[get](forIndex), String)
                    cleanString = JString.trim(cleanString)
                    If JString.indexOf(cleanString, "-"c) <> (-1) Then
                    cleanString = New Replace("-", commonSeps_.f_SPACE).all(cleanString)
                    End If
                    hashSet.add(cleanString)
                    If JString.indexOf(cleanString, " "c) <> (-1) Then
                        Dim spaceTokenizer As Tokenizer = New Tokenizer(commonSeps_.f_SPACE)
                        Dim subKeywordVector As BasicArrayList = spaceTokenizer.getTokensFromString(cleanString, New BasicArrayListD())
                        If True Then
                        Dim spaceIndex As Integer = 0
                        Do While spaceIndex < subKeywordVector.size()
                            Dim subCleanString As String = CType(subKeywordVector.[get](spaceIndex), String)
                            If (Not (Me.isSpecialCharacter(subCleanString))) AndAlso (Not (Me.numberOnly(subCleanString))) Then
                                hashSet.add(subCleanString)
                            End If
                        jcontinue3:
                            spaceIndex += 1
                        Loop
                        End If
                        jbreak3:
                    End If
                jcontinue2:
                    forIndex += 1
                Loop
                End If
                jbreak2:
                index += 1
            jcontinue1:
            Loop
            jbreak1:
            Return hashSet
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function numberOnly(ByVal subCleaningString As String) As Boolean
        Try
            JInteger.parseInt(subCleaningString)
            Return True
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JNumberFormatException Then
                Dim e As JNumberFormatException = jt2
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function isSpecialCharacter(ByVal subCleaningString As String) As Boolean
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_specialCharacters.size()
            If JString.compareTo(subCleaningString, CType(Me.f_specialCharacters.[get](index), String)) = 0 Then
            Return True
            End If
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return False
        End Function
    End Class

End Namespace

