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

    Public Class Input
        Public f_id As Integer
        Public f_name As String

        Private Sub jfields_Input()
            Me.f_name = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    

        Public Sub New(ByVal id_ As Integer, ByVal name As String)
            Me.jfields_Input()
        Me.setId(id_)
        Me.setName(name)
        End Sub
    

        Public Overridable Overloads Function getId() As Integer
        Return Me.f_id
        End Function
    

        Public Overloads Sub setId(ByVal key As Integer)
        Me.f_id = key
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overloads Sub setName(ByVal keyName As String)
        Me.f_name = keyName
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Name: ")
        stringBuffer.append(Me.getName())
        stringBuffer.append(" Id: ")
        stringBuffer.appendint(Me.getId())
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

