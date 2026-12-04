' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class ArrayUtil
        Public f_mathUtil As MathUtil
        Public Shared f_instance As ArrayUtil

        Shared Sub New()
            ArrayUtil.f_instance = New ArrayUtil()
        End Sub

        Public Sub New()
            Me.jfields_ArrayUtil()
        End Sub

        Private Sub jfields_ArrayUtil()
            Me.f_mathUtil = MathUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ArrayUtil
        Return ArrayUtil.f_instance
        End Function
    

        Public Overridable Overloads Function copyOf(ByVal original As Object(), ByVal newLength As Integer) As Object()
        Return Me.copyOfType(original, newLength, JR.getClass(original))
        End Function
    

        Public Overridable Overloads Function copyOfType(ByVal original As Object(), ByVal newLength As Integer, ByVal newType As String) As Object()
        Dim copy As Object() = New Object((newLength) - 1) {}
        JSystem.arraycopy(original, 0, copy, 0, Me.f_mathUtil.min(original.Length, newLength))
        Return copy
        End Function
    

        Public Overridable Overloads Function copyOfbyte(ByVal original As SByte(), ByVal newLength As Integer) As SByte()
        Dim copy As SByte() = New SByte((newLength) - 1) {}
        JSystem.arraycopy(original, 0, copy, 0, Me.f_mathUtil.min(original.Length, newLength))
        Return copy
        End Function
    

        Public Overridable Overloads Function copyOfshort(ByVal original As Short(), ByVal newLength As Integer) As Short()
        Dim copy As Short() = New Short((newLength) - 1) {}
        JSystem.arraycopy(original, 0, copy, 0, Me.f_mathUtil.min(original.Length, newLength))
        Return copy
        End Function
    

        Public Overridable Overloads Function copyOfint(ByVal original As Integer(), ByVal newLength As Integer) As Integer()
        Dim copy As Integer() = New Integer((newLength) - 1) {}
        JSystem.arraycopy(original, 0, copy, 0, Me.f_mathUtil.min(original.Length, newLength))
        Return copy
        End Function
    

        Public Overridable Overloads Function copyOflong(ByVal original As Long(), ByVal newLength As Integer) As Long()
        Dim copy As Long() = New Long((newLength) - 1) {}
        JSystem.arraycopy(original, 0, copy, 0, Me.f_mathUtil.min(original.Length, newLength))
        Return copy
        End Function
    

        Public Overridable Overloads Function copyOfchar(ByVal original As Char(), ByVal newLength As Integer) As Char()
        Dim copy As Char() = New Char((newLength) - 1) {}
        JSystem.arraycopy(original, 0, copy, 0, Me.f_mathUtil.min(original.Length, newLength))
        Return copy
        End Function
    

        Public Overridable Overloads Function copyOffloat(ByVal original As Single(), ByVal newLength As Integer) As Single()
        Dim copy As Single() = New Single((newLength) - 1) {}
        JSystem.arraycopy(original, 0, copy, 0, Me.f_mathUtil.min(original.Length, newLength))
        Return copy
        End Function
    

        Public Overridable Overloads Function copyOfdouble(ByVal original As Double(), ByVal newLength As Integer) As Double()
        Dim copy As Double() = New Double((newLength) - 1) {}
        JSystem.arraycopy(original, 0, copy, 0, Me.f_mathUtil.min(original.Length, newLength))
        Return copy
        End Function
    

        Public Overridable Overloads Function copyOfboolean(ByVal original As Boolean(), ByVal newLength As Integer) As Boolean()
        Dim copy As Boolean() = New Boolean((newLength) - 1) {}
        JSystem.arraycopy(original, 0, copy, 0, Me.f_mathUtil.min(original.Length, newLength))
        Return copy
        End Function
    

        Public Overridable Overloads Sub reverse(ByVal intArray As Integer())
        Dim length As Integer = intArray.Length - 1
        Dim temp As Integer = 0
        Dim size As Integer = length \ 2
        If True Then
        Dim index As Integer = 0
        Do While index <= size
            temp = intArray(index)
            intArray(index) = intArray(length - index)
            intArray(length - index) = temp
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub flip(ByVal intArray As Integer(), ByVal width As Integer, ByVal height As Integer)
        Dim length As Integer = height - 1
        Dim temp As Integer = 0
        Dim index As Integer = 0
        Dim rowIndex As Integer = 0
        If True Then
        Dim y As Integer = 0
        Do While y <= (length \ 2)
            If True Then
            Dim x As Integer = 0
            Do While x < width
                rowIndex = ((length - y) * width)
                index = x + (y * width)
                temp = intArray(index)
                intArray(index) = intArray(rowIndex + x)
                intArray(rowIndex + x) = temp
            jcontinue3:
                x += 1
            Loop
            End If
            jbreak3:
        jcontinue2:
            y += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overridable Overloads Function toStringFromTwoDimensionaArray(ByVal twoDimensionalIntArray As Integer()()) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim endIndex As Integer = twoDimensionalIntArray.Length
        Dim endIndex2 As Integer = twoDimensionalIntArray(0).Length
        If True Then
        Dim index As Integer = 0
        Do While index < endIndex
            stringBuffer.append(commonSeps_.f_BRACE_OPEN)
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < endIndex2
                stringBuffer.appendint(CInt(twoDimensionalIntArray(index)(index2)))
                stringBuffer.append(commonSeps_.f_COMMA_SEP)
            jcontinue5:
                index2 += 1
            Loop
            End If
            jbreak5:
            stringBuffer.append(commonSeps_.f_BRACE_CLOSE)
            stringBuffer.append(commonSeps_.f_NEW_LINE)
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function toStringFromObjectArray(ByVal objectArray As Object()) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        If True Then
        Dim index As Integer = 0
        Do While index < objectArray.Length
            stringBuffer.append(StringUtil.getInstance().toString(objectArray(index)))
            stringBuffer.append(commonSeps_.f_COMMA_SEP)
        jcontinue6:
            index += 1
        Loop
        End If
        jbreak6:
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function toStringFromByteArray(ByVal byteArray As SByte()) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        If True Then
        Dim index As Integer = 0
        Do While index < byteArray.Length
            stringBuffer.appendbyte(byteArray(index))
            stringBuffer.append(commonSeps_.f_COMMA_SEP)
        jcontinue7:
            index += 1
        Loop
        End If
        jbreak7:
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

