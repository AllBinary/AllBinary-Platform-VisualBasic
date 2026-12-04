' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class IntPermutationVisitor
        Inherits Visitor
        Public f_data As Integer()
        Public f_stringBuilder As StringMaker

        Private Sub jfields_IntPermutationVisitor()
            Me.f_stringBuilder = New StringMaker()
        End Sub
    

        Public Sub New(ByVal data As Integer())
            Me.jfields_IntPermutationVisitor()
        Me.f_data = data
        End Sub
    

        Public Overloads Overrides Function visit(ByVal anyType As Object) As Object
        Me.f_stringBuilder.delete(0, Me.f_stringBuilder.length())
        Me.print(Me.f_data, Me.f_stringBuilder)
        Return NullUtil.getInstance().f_NULL_OBJECT
        End Function
    

        Public Overridable Overloads Sub print(ByVal data As Integer())
        Dim stringBuilder As StringMaker = New StringMaker()
        Me.print(data, stringBuilder)
        End Sub
    

        Public Overridable Overloads Sub print(ByVal data As Integer(), ByVal stringBuilder As StringMaker)
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim size As Integer = data.Length
        If True Then
        Dim i As Integer = 0
        Do While i < size
            stringBuilder.appendint(data(i))
            stringBuilder.append(commonSeps_.f_SPACE)
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        JSystem.f_out.println(JR.toString(stringBuilder))
        End Sub
    End Class

End Namespace

