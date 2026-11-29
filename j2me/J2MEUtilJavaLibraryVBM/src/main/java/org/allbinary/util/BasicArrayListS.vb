' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class BasicArrayListS
        Inherits BasicArrayList
    

        Public Sub New(ByVal size As Integer)
            MyBase.New(NullUtil.getInstance().f_NULL_OBJECT_ARRAY)
        
        If size < 0 Then
            Throw JR.toThrow(New JIllegalArgumentException(JR.toString(New StringMaker().append("Init Size Exception: ").appendint(size))))
        End If
        Me.f_objectArray = New Object((size) - 1) {}
        End Sub
    End Class

End Namespace

