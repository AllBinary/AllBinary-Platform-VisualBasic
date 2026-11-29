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

    Public Class DocumentToNode
        Public Const f_XMLROOT As String = ("<?xml version=" & """" & "1.0" & """" & " encoding=" & """" & "UTF-8" & """" & "?>")
        Public Const f_XMLROOTSTART As String = "<?xml"
        Public Const f_XMLROOTEND As String = "?>"
        Public Const f_XMLJSPROOTSTART As String = "<jsp:root"
        Public Const f_XMLEND As String = ">"
        Public Const f_XMLJSPROOTENDSTART As String = "</jsp:root"
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function convertDocumentToNodeString(ByVal documentString As String) As String
        documentString = DocumentToNode.remove(documentString, DocumentToNode.f_XMLJSPROOTSTART, DocumentToNode.f_XMLEND)
        documentString = DocumentToNode.remove(documentString, DocumentToNode.f_XMLJSPROOTENDSTART, DocumentToNode.f_XMLEND)
        Dim replaceXmlRoot As Replace = New Replace(DocumentToNode.f_XMLROOT, StringUtil.getInstance().f_EMPTY_STRING)
        Return replaceXmlRoot.all(documentString)
        End Function
    

        Public Shared Overloads Function removeXmlDefinitionFromDocumentString(ByVal documentString As String) As String
        Return DocumentToNode.remove(documentString, DocumentToNode.f_XMLROOTSTART, DocumentToNode.f_XMLROOTEND)
        End Function
    

        Public Shared Overloads Function remove(ByVal documentString As String, ByVal start As String, ByVal [end] As String) As String
        Dim startIndex As Integer = 0
        Do While (JR.assign(startIndex, JString.indexOf(documentString, start))) <> (-1)
            If startIndex >= 0 Then
                Dim endIndex As Integer = JString.indexOf(documentString, [end], startIndex)
                If endIndex >= 0 Then
                    Dim startString As String = JString.substring(documentString, 0, startIndex)
                    Dim resultString As String = JString.substring(documentString, endIndex + 1)
                    Return JR.str(startString) & JR.str(resultString)
                End If
            End If
        jcontinue1:
        Loop
        jbreak1:
        Return documentString
        End Function
    End Class

End Namespace

