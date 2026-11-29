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

    Public Class ByteUtil
        Public Shared f_instance As ByteUtil

        Shared Sub New()
            ByteUtil.f_instance = New ByteUtil()
        End Sub
    

        Public Shared Overloads Function getInstance() As ByteUtil
        Return ByteUtil.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function [xor](ByVal array As SByte(), ByVal mask As SByte) As SByte()
        Dim bytes As SByte() = New SByte((array.Length) - 1) {}
        Dim size As Integer = array.Length
        Dim index As Integer = 0
        Dim currentByte As SByte = CSByte(0)
        Do While index < size
            currentByte = array(index)
            bytes(index) = CSByte((CInt(currentByte) Xor CInt(mask)))
            index += 1
        jcontinue1:
        Loop
        jbreak1:
        Return bytes
        End Function
    

        Public Overridable Overloads Function [not](ByVal array As SByte()) As SByte()
        Dim bytes As SByte() = New SByte((array.Length) - 1) {}
        Dim size As Integer = array.Length
        Dim index As Integer = 0
        Do While index < size
            bytes(index) = CSByte(Not (array(index)))
            index += 1
        jcontinue2:
        Loop
        jbreak2:
        Return bytes
        End Function
    

        Public Overridable Overloads Function xorByte(ByVal array As SByte(), ByVal index As Integer) As SByte()
        Dim mask As SByte = 0
        If index = 0 Then
        mask = 1
        End If
        If index = 1 Then
        mask = 2
        End If
        If index = 2 Then
        mask = 4
        End If
        If index = 3 Then
        mask = 8
        End If
        If index = 4 Then
        mask = 16
        End If
        If index = 5 Then
        mask = 32
        End If
        If index = 6 Then
        mask = 64
        End If
        If index = 7 Then
        mask = -127
        End If
        Return Me.[xor](array, mask)
        End Function
    

        Public Overridable Overloads Function compare(ByVal newByteArray As SByte(), ByVal oldByteArray As SByte()) As Boolean
        If newByteArray.Length <> oldByteArray.Length Then
            Return False
        Else
        End If
        Dim size As Integer = newByteArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            If newByteArray(index) <> oldByteArray(index) Then
                Return False
            End If
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return True
        End Function
    

        Public Overridable Overloads Function compareWithStats(ByVal newByteArray As SByte(), ByVal newSize As Integer, ByVal oldByteArray As SByte(), ByVal stats As Integer()) As Boolean
        If newSize <> oldByteArray.Length Then
            stats(0) = -1
            stats(2) = newSize
            stats(3) = oldByteArray.Length
            Return False
        Else
            stats(0) = newSize
        End If
        stats(1) = 0
        Dim size As Integer = newSize
        If True Then
        Dim index As Integer = 0
        Do While index < size
            If newByteArray(index) <> oldByteArray(index) Then
                Return False
            End If
            stats(1) += 1
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return True
        End Function
    End Class

End Namespace

