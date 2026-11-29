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

    Public Class AcceptableResponseUtil
        Public f_candidateVector As BasicArrayList
        Public f_tagNameVector As BasicArrayList
        Public Shared f_instance As AcceptableResponseUtil

        Shared Sub New()
            AcceptableResponseUtil.f_instance = New AcceptableResponseUtil()
        TsUtil.getInstance().hashCode(AcceptableResponseFactory.getInstance().f_HTML)
        End Sub

        Public Sub New()
            Me.jfields_AcceptableResponseUtil()
        End Sub

        Private Sub jfields_AcceptableResponseUtil()
            Me.f_candidateVector = New BasicArrayListD()
            Me.f_tagNameVector = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As AcceptableResponseUtil
        Return AcceptableResponseUtil.f_instance
        End Function
    
    

        Public Overridable Overloads Function [get](ByVal index As Integer) As String
        Return CType(Me.f_candidateVector.[get](index), String)
        End Function
    

        Public Overridable Overloads Function getTagName(ByVal index As Integer) As String
        Return CType(Me.f_tagNameVector.[get](index), String)
        End Function
    

        Public Overridable Overloads Function size() As Integer
        Return Me.f_candidateVector.size()
        End Function
    End Class

End Namespace

