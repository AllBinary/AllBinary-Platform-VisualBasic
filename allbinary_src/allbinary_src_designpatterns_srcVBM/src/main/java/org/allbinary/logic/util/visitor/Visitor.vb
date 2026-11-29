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

    Public Class Visitor
        Implements VisitorInterface
        Public f_nullUtil As NullUtil
        Public Shared f_instance As Visitor

        Shared Sub New()
            Visitor.f_instance = New Visitor()
        End Sub

        Public Sub New()
            Me.jfields_Visitor()
        End Sub

        Private Sub jfields_Visitor()
            Me.f_nullUtil = NullUtil.getInstance()
        End Sub
    

        Public Overridable Overloads Function visit(ByVal anyType As Object) As Object
        Return Me.f_nullUtil.f_NULL_OBJECT
        End Function
    

        Public Shared Overloads Function getInstance() As Visitor
        Return Visitor.f_instance
        End Function

        Private Function jimpl_VisitorInterface_visit_1(ByVal jp0 As Object) As Object Implements VisitorInterface.visit
            Return Me.visit(jp0)
        End Function
    End Class

End Namespace

