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

    Public Class PlayerType
        Public f_id As Integer
        Public f_name As String

        Private Sub jfields_PlayerType()
            Me.f_name = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    

        Public Sub New(ByVal name As String, ByVal value As Integer)
            Me.jfields_PlayerType()
        Me.f_name = name
        Me.f_id = value
        End Sub
    

        Public Overridable Overloads Function getId() As Integer
        Return Me.f_id
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overrides Function ToString() As String
        Return Me.getName()
        End Function
    End Class

End Namespace

