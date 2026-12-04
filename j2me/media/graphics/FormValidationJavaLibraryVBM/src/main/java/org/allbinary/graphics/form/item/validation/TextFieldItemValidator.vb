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

    Public Class TextFieldItemValidator
        Inherits ValidatorBase
        Public f_textFieldItem As ABTextFieldItem
        Public f_min As Integer
        Public f_max As Integer
        Public f_allowOnEmpty As Boolean
    

        Public Sub New(ByVal textFieldItem As ABTextFieldItem, ByVal min As Integer, ByVal max As Integer, ByVal allowOnEmpty As Boolean)
        Me.f_textFieldItem = textFieldItem
        Me.f_min = min
        Me.f_max = max
        Me.f_allowOnEmpty = allowOnEmpty
        End Sub
    

        Public Overloads Overrides Function isValid() As Object
        Dim booleanFactory_ As BooleanFactory = BooleanFactory.getInstance()
        Dim result As Object = booleanFactory_.f_TRUE
        Dim string_ As String = Me.f_textFieldItem.getString()
        Dim textLength As Integer = JString.length(string_)
        If ((textLength = 0) AndAlso Me.f_allowOnEmpty) OrElse ((textLength > Me.f_min) AndAlso (textLength < Me.f_max)) Then
        Else
            If textLength < Me.f_min Then
                result = booleanFactory_.f_FALSE
            ElseIf textLength > Me.f_max Then
                result = booleanFactory_.f_FALSE
            End If
        End If
        Return result
        End Function
    

        Public Overloads Overrides Function toList() As BasicArrayList
        Dim list As BasicArrayList = New BasicArrayListD()
        Dim string_ As String = Me.f_textFieldItem.getString()
        Dim textLength As Integer = JString.length(string_)
        If (textLength > Me.f_min) AndAlso (textLength < Me.f_max) Then
        Else
            Dim label As String = Me.f_textFieldItem.getLabel()
            Dim name As String = JString.substring(label, 0, JString.length(label) - 2)
            If textLength < Me.f_min Then
                list.add(JR.toString(New StringMaker().append(name).append(" is to short")))
            ElseIf textLength > Me.f_max Then
                list.add(JR.toString(New StringMaker().append(name).append(" is to long")))
            End If
        End If
        Return list
        End Function
    End Class

End Namespace

