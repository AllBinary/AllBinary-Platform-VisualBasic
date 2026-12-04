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

    Public Class MyRandomFactory
        Public f_mathUtil As MathUtil
        Public f_rand As Random
        Public Shared f_instance As MyRandomFactory

        Shared Sub New()
            MyRandomFactory.f_instance = New MyRandomFactory()
        End Sub

        Private Sub jfields_MyRandomFactory()
            Me.f_mathUtil = MathUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As MyRandomFactory
        Return MyRandomFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_MyRandomFactory()
        Me.f_rand = New Random(JSystem.currentTimeMillis())
        End Sub
    

        Public Overridable Overloads Sub setSeed(ByVal seed As Long)
        Me.f_rand = New Random(seed)
        End Sub
    

        Public Overridable Overloads Function getNextInt(ByVal range As Integer) As Integer
        Dim div As Integer = (JInteger.f_MAX_VALUE \ range) + 1
        Return (Me.f_rand.nextInt() \ div)
        End Function
    

        Public Overridable Overloads Function getAbsoluteNextInt(ByVal range As Integer) As Integer
        Return Me.f_mathUtil.abs(Me.getNextInt(range))
        End Function
    

        Public Overridable Overloads Function getAbsoluteNextIntAllowZero(ByVal range As Integer) As Integer
        If range = 0 Then
            Return 0
        Else
            Return Me.f_mathUtil.abs(Me.getNextInt(range))
        End If
        End Function
    

        Public Overridable Overloads Sub shuffle(ByVal intArray As Integer())
        Me.shuffleTotal(intArray, intArray.Length * 7)
        End Sub
    

        Public Overridable Overloads Sub shuffleTotal(ByVal intArray As Integer(), ByVal shuffleTotal_ As Integer)
        Dim size As Integer = intArray.Length
        Dim randomIndex As Integer = 0
        Dim randomIndex2 As Integer = 0
        Dim value As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < shuffleTotal_
            randomIndex = Me.getAbsoluteNextIntAllowZero(size)
            randomIndex2 = Me.getAbsoluteNextIntAllowZero(size)
            value = intArray(randomIndex)
            intArray(randomIndex) = intArray(randomIndex2)
            intArray(randomIndex2) = value
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub shuffle2(ByVal intArray As Integer(), ByVal intArray2 As Integer())
        Me.shuffle2Total(intArray, intArray2, intArray.Length * 7)
        End Sub
    

        Public Overridable Overloads Sub shuffle2Total(ByVal intArray As Integer(), ByVal intArray2 As Integer(), ByVal shuffleTotal As Integer)
        Dim size As Integer = intArray.Length
        Dim randomIndex As Integer = 0
        Dim randomIndex2 As Integer = 0
        Dim value As Integer = 0
        Dim value2 As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < shuffleTotal
            randomIndex = Me.getAbsoluteNextIntAllowZero(size)
            randomIndex2 = Me.getAbsoluteNextIntAllowZero(size)
            value = intArray(randomIndex)
            value2 = intArray2(randomIndex)
            intArray(randomIndex) = intArray(randomIndex2)
            intArray(randomIndex2) = value
            intArray2(randomIndex) = intArray2(randomIndex2)
            intArray2(randomIndex2) = value2
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Shared Overloads Sub main(ByVal args As String())
        Dim randomFactory As MyRandomFactory = MyRandomFactory.getInstance()
        Dim stringBuilder As StringMaker = New StringMaker()
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim size2 As Integer = 100
        If True Then
        Dim index As Integer = 0
        Do While index < size2
            stringBuilder.appendint(randomFactory.getAbsoluteNextInt(3)).append(commonSeps_.f_COMMA)
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        JSystem.f_out.println(JR.toString(stringBuilder))
        stringBuilder.delete(0, stringBuilder.length())
        Dim intArray As Integer() = New Integer((52) - 1) {}
        Dim intArray2 As Integer() = New Integer((52) - 1) {}
        Dim size As Integer = intArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            intArray(index) = index
            intArray2(index) = index
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        randomFactory.shuffle2(intArray, intArray2)
        If True Then
        Dim index As Integer = 0
        Do While index < size
            stringBuilder.appendint(intArray(index)).append(commonSeps_.f_COMMA)
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        JSystem.f_out.println(JR.toString(stringBuilder))
        stringBuilder.delete(0, stringBuilder.length())
        If True Then
        Dim index As Integer = 0
        Do While index < size
            stringBuilder.appendint(intArray2(index)).append(commonSeps_.f_COMMA)
        jcontinue6:
            index += 1
        Loop
        End If
        jbreak6:
        JSystem.f_out.println(JR.toString(stringBuilder))
        Dim found As Boolean = False
        If True Then
        Dim index As Integer = 0
        Do While index < size
            found = False
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < size
                If intArray(index2) = index Then
                    found = True
                End If
            jcontinue8:
                index2 += 1
            Loop
            End If
            jbreak8:
            If Not (found) Then
            Throw JR.toThrow(New JRuntimeException())
            End If
        jcontinue7:
            index += 1
        Loop
        End If
        jbreak7:
        End Sub
    End Class

End Namespace

