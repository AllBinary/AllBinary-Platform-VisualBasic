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

    Public Class AllBinaryEventObject
        Public f_source As Object
        Public Shared f_NULL_EVENT As AllBinaryEventObject

        Shared Sub New()
            AllBinaryEventObject.f_NULL_EVENT = New AllBinaryEventObject(NullUtil.getInstance().f_NULL_OBJECT)
        End Sub
    

        Public Sub New(ByVal anyType As Object)
        Me.f_source = anyType
        End Sub
    

        Public Overridable Overloads Function getSource() As Object
        Return Me.f_source
        End Function
    

        Public Overridable Overloads Sub setSource(ByVal source As Object)
        Me.f_source = source
        End Sub
    End Class

End Namespace

