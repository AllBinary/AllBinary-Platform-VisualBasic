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

    Public Class JavaHelpSetNotifier
        Public Shared f_vector As BasicArrayList

        Shared Sub New()
            JavaHelpSetNotifier.f_vector = New BasicArrayListD()
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function [get]() As BasicArrayList
        Return JavaHelpSetNotifier.f_vector
        End Function
    

        Public Shared Overloads Function isNotified(ByVal helpSet As HelpSet) As Boolean
        Dim isNotified_ As Boolean = False
        Dim url_ As URL = helpSet.getHelpSetURL()
        Dim size As Integer = JavaHelpSetNotifier.f_vector.size()
        Dim urlArray As Object() = JavaHelpSetNotifier.f_vector.toArray()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim nextURL As URL = CType(urlArray(i), URL)
            If JString.compareTo(JR.toString(url_), JR.toString(nextURL)) = 0 Then
                isNotified_ = True
            End If
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        JavaHelpSetNotifier.f_vector.add(url_)
        Return isNotified_
        End Function
    End Class

End Namespace

