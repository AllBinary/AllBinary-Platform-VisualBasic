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

    Public Class NumberTextFieldItemValidator
        Inherits ValidatorBase
        Public f_textFieldItem As ABTextFieldItem
        Public f_min As Integer
        Public f_max As Integer
        Public f_maxChars As Integer
    

        Public Sub New(ByVal textFieldItem As ABTextFieldItem, ByVal maxChars As Integer, ByVal min As Integer, ByVal max As Integer)
        Me.f_textFieldItem = textFieldItem
        Me.f_min = min
        Me.f_max = max
        Me.f_maxChars = maxChars
        End Sub
    

        Public Overridable Overloads Function isNumberValid(ByVal value As Object) As Object
        Return BooleanFactory.getInstance().f_TRUE
        End Function
    

        Public Overridable Overloads Function toNumberVector(ByVal value As Object) As BasicArrayList
        Return New BasicArrayListD()
        End Function
    

        Public Overloads Overrides Function isValid() As Object
        Dim result As Object = BooleanFactory.getInstance().f_TRUE
        Dim string_ As String = Me.f_textFieldItem.getString()
        Dim textLength As Integer = JString.length(string_)
        If (textLength > 0) AndAlso (textLength < Me.f_maxChars) Then
            Try
                JInteger.parseInt(Me.f_textFieldItem.getString())
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JNumberFormatException Then
                    Dim e As JNumberFormatException = jt1
                result = BooleanFactory.getInstance().f_FALSE
                Else
                    Throw
                End If
            End Try
        Else
            If textLength < 1 Then
                result = BooleanFactory.getInstance().f_FALSE
            ElseIf textLength > Me.f_maxChars Then
                result = BooleanFactory.getInstance().f_FALSE
            End If
        End If
        Return result
        End Function
    

        Public Overloads Overrides Function toList() As BasicArrayList
        Dim list As BasicArrayList = New BasicArrayListD()
        Dim string_ As String = Me.f_textFieldItem.getString()
        Dim textLength As Integer = JString.length(string_)
        Dim label As String = Me.f_textFieldItem.getLabel()
        Dim name As String = JString.substring(label, 0, JString.length(label) - 2)
        Dim smallIntegerSingletonFactory_ As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        Dim stringMaker_ As StringMaker = New StringMaker()
        If (textLength > 0) AndAlso (textLength < Me.f_maxChars) Then
            Try
                Dim number As Object = smallIntegerSingletonFactory_.createInstance(JInteger.parseInt(Me.f_textFieldItem.getString()))
                If JR.intValue(number) > Me.f_min Then
                    stringMaker_.delete(0, stringMaker_.length())
                    list.add(JR.toString(stringMaker_.append(name).append(" is to small")))
                ElseIf JR.intValue(number) > Me.f_max Then
                    stringMaker_.delete(0, stringMaker_.length())
                    list.add(JR.toString(stringMaker_.append(name).append(" is to large")))
                End If
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is JNumberFormatException Then
                    Dim e As JNumberFormatException = jt2
                stringMaker_.delete(0, stringMaker_.length())
                list.add(JR.toString(stringMaker_.append(name).append(" is not a number")))
                Else
                    Throw
                End If
            End Try
        Else
            If textLength < 1 Then
                stringMaker_.delete(0, stringMaker_.length())
                list.add(JR.toString(stringMaker_.append(name).append(" is to short")))
            ElseIf textLength > Me.f_maxChars Then
                stringMaker_.delete(0, stringMaker_.length())
                list.add(JR.toString(stringMaker_.append(name).append(" is to long")))
            End If
        End If
        Return list
        End Function
    End Class

End Namespace

