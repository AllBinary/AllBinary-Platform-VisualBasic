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

    Public Class PrimitiveLongSingleton
        Public f_UNK As Char()
        Public f_NUMBER_ARRAY As SByte()
        Public f_NUMBER_CHAR_ARRAY As Char()
        Public f_NUMBER_CHAR_ARRAYS As Char()()
        Public f_ZERO As Char()
        Public Shared f_instance As PrimitiveLongSingleton

        Shared Sub New()
            PrimitiveLongSingleton.f_instance = New PrimitiveLongSingleton()
        End Sub

        Public Sub New()
            Me.jfields_PrimitiveLongSingleton()
        End Sub

        Private Sub jfields_PrimitiveLongSingleton()
            Me.f_UNK = New Char() {"U"c, "n"c, "k"c}
            Me.f_NUMBER_ARRAY = New SByte() {0, 1, 2, 3, 4, 5, 6, 7, 8, 9}
            Me.f_NUMBER_CHAR_ARRAY = New Char() {"0"c, "1"c, "2"c, "3"c, "4"c, "5"c, "6"c, "7"c, "8"c, "9"c}
            Me.f_NUMBER_CHAR_ARRAYS = New Char()() {New Char() {"0"c}, New Char() {"1"c}, New Char() {"2"c}, New Char() {"3"c}, New Char() {"4"c}, New Char() {"5"c}, New Char() {"6"c}, New Char() {"7"c}, New Char() {"8"c}, New Char() {"9"c}}
            Me.f_ZERO = New Char() {Me.f_NUMBER_CHAR_ARRAY(0)}
        End Sub
    

        Public Shared Overloads Function getInstance() As PrimitiveLongSingleton
        Return PrimitiveLongSingleton.f_instance
        End Function
    

        Public Overridable Overloads Function getNumberFromChar(ByVal numberAsChar As Char) As SByte
        Dim size As Integer = Me.f_NUMBER_CHAR_ARRAY.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            If Me.f_NUMBER_CHAR_ARRAY(index) = numberAsChar Then
                Return Me.f_NUMBER_ARRAY(index)
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Throw JR.toThrow(New JException(JR.toString(New StringMaker().append("numberAsChar was not in array: ").appendchar(numberAsChar))))
        End Function
    End Class

End Namespace

