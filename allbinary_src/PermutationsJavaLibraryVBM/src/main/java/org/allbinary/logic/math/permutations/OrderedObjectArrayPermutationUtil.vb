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

    Public Class OrderedObjectArrayPermutationUtil
        Public f_TOTAL_ITERATIONS_TABLE As String
        Public f_FINISHED As String
        Public Shared f_instance As OrderedObjectArrayPermutationUtil

        Shared Sub New()
            OrderedObjectArrayPermutationUtil.f_instance = New OrderedObjectArrayPermutationUtil()
        End Sub

        Private Sub jfields_OrderedObjectArrayPermutationUtil()
            Me.f_TOTAL_ITERATIONS_TABLE = "Total Iterations: "
            Me.f_FINISHED = ("" & ChrW(10) & "FINISHED")
        End Sub
    

        Public Shared Overloads Function getInstance() As OrderedObjectArrayPermutationUtil
        Return OrderedObjectArrayPermutationUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_OrderedObjectArrayPermutationUtil()
        End Sub
    

        Public Overridable Overloads Sub getNext(ByVal data As Object())
        Dim length As Integer = data.Length
        Dim i As Integer = length - 1
        Dim tsUtil_ As TsUtil = TsUtil.getInstance()
        Do While tsUtil_.hashCode(data(i - 1)) >= tsUtil_.hashCode(data(i))
            i = i - 1
        jcontinue1:
        Loop
        jbreak1:
        Dim j As Integer = length
        Do While tsUtil_.hashCode(data(j - 1)) <= tsUtil_.hashCode(data(i - 1))
            j = j - 1
        jcontinue2:
        Loop
        jbreak2:
        Me.swap(data, i - 1, j - 1)
        i += 1
        j = length
        Do While i < j
            Me.swap(data, i - 1, j - 1)
            i += 1
            j -= 1
        jcontinue3:
        Loop
        jbreak3:
        End Sub
    

        Public Overridable Overloads Sub swap(ByVal data As Object(), ByVal a As Integer, ByVal b As Integer)
        Dim temp As Object = data(a)
        data(a) = data(b)
        data(b) = temp
        End Sub
    

        Public Overridable Overloads Function factorial(ByVal dataLength As Integer) As Long
        Dim temp As Long = 1
        If dataLength > 1 Then
            If True Then
            Dim i As Integer = 1
            Do While i <= dataLength
                temp = temp * i
            jcontinue4:
                i += 1
            Loop
            End If
            jbreak4:
        End If
        Return temp
        End Function
    

        Public Overridable Overloads Sub generate(ByVal data As Object(), ByVal visitor_ As Visitor)
        Dim iterations As Long = Me.factorial(data.Length)
        JSystem.f_out.print(Me.f_TOTAL_ITERATIONS_TABLE)
        JSystem.f_out.println(iterations)
        If True Then
        Dim count As Long = 0
        Do While count < (iterations - 1)
            Me.getNext(data)
            visitor_.visit(Me)
        jcontinue5:
            count += 1L
        Loop
        End If
        jbreak5:
        JSystem.f_out.println(Me.f_FINISHED)
        End Sub
    

        Public Shared Overloads Sub main(ByVal args As String())
        Dim TOTAL As Integer = 7
        Dim data As Object() = New Object((TOTAL) - 1) {}
        If True Then
        Dim i As Integer = 0
        Do While i < TOTAL
            data(i) = New ComparableObject()
        jcontinue6:
            i += 1
        Loop
        End If
        jbreak6:
        Arrays.sort(data)
        Dim permutationVisitor As ObjectPermutationVisitor = New ObjectPermutationVisitor(data)
        Dim ORIGINAL_DATA_LABEL As String = "Original Data: "
        JSystem.f_out.print(ORIGINAL_DATA_LABEL)
        permutationVisitor.visit(data)
        OrderedObjectArrayPermutationUtil.getInstance().generate(data, permutationVisitor)
        End Sub
    End Class

End Namespace

