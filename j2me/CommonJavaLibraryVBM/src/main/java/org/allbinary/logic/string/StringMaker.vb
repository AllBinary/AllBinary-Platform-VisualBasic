' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class StringMaker
        Public f_charArray As Char()
        Public f_currentLength As Integer
    

        Public Sub New()
        Me.f_charArray = New Char((20) - 1) {}
        End Sub
    

        Public Overridable Overloads Function append(ByVal [string] As String) As StringMaker
        Dim stringLength As Integer = JString.length([string])
        Me.ensureCapacity(Me.f_currentLength + stringLength)
        JString.getChars([string], 0, stringLength, Me.f_charArray, Me.f_currentLength)
        Me.f_currentLength = Me.f_currentLength + stringLength
        Return Me
        End Function
    

        Public Overridable Overloads Function appendchar(ByVal c As Char) As StringMaker
        Me.ensureCapacity(Me.f_currentLength + 1)
        Me.f_charArray(JR.postInc(Me.f_currentLength)) = c
        Return Me
        End Function
    

        Public Overridable Overloads Function appendCharArray(ByVal charArray As Char(), ByVal start As Integer, ByVal [end] As Integer) As StringMaker
        Me.ensureCapacity(Me.f_currentLength + ([end] - start))
        If True Then
        Dim index As Integer = start
        Do While index < [end]
            Me.f_charArray(JR.postInc(Me.f_currentLength)) = charArray(index)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return Me
        End Function
    

        Public Overridable Overloads Function appendbyte(ByVal b As SByte) As StringMaker
        Me.append(JInteger.toString(b))
        Return Me
        End Function
    

        Public Overridable Overloads Function appendshort(ByVal b As Short) As StringMaker
        Me.append(JInteger.toString(b))
        Return Me
        End Function
    

        Public Overridable Overloads Function appendint(ByVal i As Integer) As StringMaker
        Me.append(JInteger.toString(i))
        Return Me
        End Function
    

        Public Overridable Overloads Function appendlong(ByVal l As Long) As StringMaker
        Me.append(JLong.toString(l))
        Return Me
        End Function
    

        Public Overridable Overloads Function appendfloat(ByVal f As Single) As StringMaker
        Me.append(JFloat.toString(f))
        Return Me
        End Function
    

        Public Overridable Overloads Function appendboolean(ByVal bool As Boolean) As StringMaker
        If bool Then
            Me.ensureCapacity(Me.f_currentLength + 4)
            Me.f_charArray(JR.postInc(Me.f_currentLength)) = "t"c
            Me.f_charArray(JR.postInc(Me.f_currentLength)) = "r"c
            Me.f_charArray(JR.postInc(Me.f_currentLength)) = "u"c
            Me.f_charArray(JR.postInc(Me.f_currentLength)) = "e"c
        Else
            Me.ensureCapacity(Me.f_currentLength + 5)
            Me.f_charArray(JR.postInc(Me.f_currentLength)) = "f"c
            Me.f_charArray(JR.postInc(Me.f_currentLength)) = "a"c
            Me.f_charArray(JR.postInc(Me.f_currentLength)) = "l"c
            Me.f_charArray(JR.postInc(Me.f_currentLength)) = "s"c
            Me.f_charArray(JR.postInc(Me.f_currentLength)) = "e"c
        End If
        Return Me
        End Function
    

        Public Overridable Overloads Sub ensureCapacity(ByVal minSize As Integer)
        Dim oldCapacity As Integer = Me.f_charArray.Length
        If minSize > oldCapacity Then
            Dim newCapacity As Integer = oldCapacity * 3
            If newCapacity < minSize Then
            newCapacity = minSize
            End If
            Dim copy As Char() = New Char((newCapacity) - 1) {}
            Dim min As Integer = Me.min(Me.f_charArray.Length, newCapacity)
            JSystem.arraycopy(Me.f_charArray, 0, copy, 0, min)
            Me.f_charArray = copy
        End If
        End Sub
    

        Public Overridable Overloads Function min(ByVal value As Integer, ByVal value2 As Integer) As Integer
        Return If((value <= value2), value, value2)
        End Function
    

        Public Overridable Overloads Function delete(ByVal start As Integer, ByVal [end] As Integer) As StringMaker
        Me.f_currentLength = Me.f_currentLength - ([end] - start)
        Return Me
        End Function
    

        Public Overridable Overloads Function length() As Integer
        Return Me.f_currentLength
        End Function
    

        Public Overrides Function ToString() As String
        Return JString.newString(Me.f_charArray, 0, Me.f_currentLength)
        End Function
    End Class

End Namespace

