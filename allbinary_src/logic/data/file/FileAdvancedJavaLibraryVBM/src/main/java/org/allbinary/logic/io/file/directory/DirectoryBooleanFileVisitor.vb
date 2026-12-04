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

    Public Class DirectoryBooleanFileVisitor
        Implements VisitorInterface
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function visit(ByVal anyType As Object) As Object
        Return CObj(Me.visit(CType(anyType, AbFile)))
        End Function
    

        Public Overridable Overloads Function visit(ByVal file_ As AbFile) As Object
        If file_.isDirectory() Then
            Return True
        End If
        Return False
        End Function

        Private Function jimpl_VisitorInterface_visit_1(ByVal jp0 As Object) As Object Implements VisitorInterface.visit
            Return Me.visit(jp0)
        End Function
    End Class

End Namespace

