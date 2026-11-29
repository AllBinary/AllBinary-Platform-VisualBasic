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

    Public Class ImageCacheable
        Public f_name As String

        Private Sub jfields_ImageCacheable()
            Me.f_name = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    

        Public Sub New(ByVal name As String, ByVal anyType As Object)
            Me.jfields_ImageCacheable()
        End Sub
    

        Public Overridable Overloads Function getKey() As Object
        Return Me.f_name
        End Function
    

        Public Overrides Function ToString() As String
        Return Me.f_name
        End Function
    End Class

End Namespace

